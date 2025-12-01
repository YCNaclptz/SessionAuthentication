<!-- @format -->

# EF Core Migration 最佳實踐 - 避免資料遺失

## 問題場景

當需要更改欄位類型(如從 `string` 改為 `int`)時,直接刪除資料庫會導致所有資料遺失。

## 解決方案

### 1. 使用自訂 Migration 腳本保留資料

當需要更改關鍵欄位類型時,手動編輯 Migration 檔案:

```csharp
public partial class ChangeIdTypeToInt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // 步驟 1: 新增臨時欄位
        migrationBuilder.AddColumn<int>(
            name: "Id_New",
            table: "Users",
            nullable: false,
            defaultValue: 0)
            .Annotation("SqlServer:Identity", "1, 1");

        // 步驟 2: 複製資料 (如果有現有資料)
        migrationBuilder.Sql(@"
            UPDATE Users
            SET Id_New = CAST(Id AS INT)
            WHERE ISNUMERIC(Id) = 1
        ");

        // 步驟 3: 刪除外鍵約束
        migrationBuilder.DropForeignKey(
            name: "FK_UserAuthentication_User",
            table: "UserAuthentication");

        // 步驟 4: 刪除主鍵
        migrationBuilder.DropPrimaryKey(
            name: "PK_Users",
            table: "Users");

        // 步驟 5: 刪除舊欄位
        migrationBuilder.DropColumn(
            name: "Id",
            table: "Users");

        // 步驟 6: 重新命名新欄位
        migrationBuilder.RenameColumn(
            name: "Id_New",
            table: "Users",
            newName: "Id");

        // 步驟 7: 重新建立主鍵
        migrationBuilder.AddPrimaryKey(
            name: "PK_Users",
            table: "Users",
            column: "Id");

        // 步驟 8: 重新建立外鍵
        migrationBuilder.AddForeignKey(
            name: "FK_UserAuthentication_User",
            table: "UserAuthentication",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // 回滾邏輯
    }
}
```

### 2. 分階段進行 Migration

將大型變更分解為多個小步驟:

```bash
# 步驟 1: 新增新欄位
dotnet ef migrations add AddNewIdColumn

# 步驟 2: 部署並執行資料遷移
dotnet ef database update

# 步驟 3: 移除舊欄位
dotnet ef migrations add RemoveOldIdColumn
```

### 3. 使用備份策略

#### 3.1 在執行 Migration 前備份

```bash
# 備份資料庫
sqlcmd -S ServerName -Q "BACKUP DATABASE LoginDemo TO DISK='C:\Backup\LoginDemo_Backup.bak'"

# 或使用 EF Core 指令配合腳本
dotnet ef migrations script > migration_script.sql
# 手動檢查 SQL 腳本後再執行
```

#### 3.2 在程式碼中實作自動備份

在 `Program.cs` 中:

```csharp
public static void Main(string[] args)
{
    var host = CreateHostBuilder(args).Build();

    using (var scope = host.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<LoginDbContext>();

        // 在開發環境才自動 migrate
        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
        {
            context.Database.Migrate();
        }
        else
        {
            // 生產環境需要手動執行或使用 CI/CD
            // 不自動 migrate 以防意外
        }
    }

    host.Run();
}
```

### 4. 使用 Migration 腳本而非自動更新

生產環境中使用 SQL 腳本:

```bash
# 產生 SQL 腳本
dotnet ef migrations script --idempotent --output migration.sql

# 手動檢查腳本
# 在測試環境先測試
# 最後才在生產環境執行
```

### 5. 資料庫版本控制流程

```
開發環境 → 測試環境 → 預備環境 → 生產環境
   ↓          ↓           ↓          ↓
自動      SQL腳本     SQL腳本    SQL腳本
Migrate   + 測試      + 審核     + 備份
```

### 6. 重要欄位變更的替代方案

#### 6.1 不改變現有欄位,新增欄位

```csharp
public class BaseModel
{
    [Obsolete("Use IdInt instead")]
    public string Id { get; set; }  // 保留舊欄位

    public int IdInt { get; set; }  // 新欄位
}
```

#### 6.2 使用 View 或 Stored Procedure 進行漸進式遷移

### 7. 環境設定檔

在 `appsettings.json` 中區分環境:

```json
{
	"DatabaseSettings": {
		"AutoMigrate": false, // 生產環境設為 false
		"BackupBeforeMigrate": true
	}
}
```

## 預防措施清單

✅ **開發階段**

- 使用種子資料(Seed Data)而非真實資料
- 頻繁測試 Migration 的 Up 和 Down 方法
- 使用 Git 版本控制所有 Migration 檔案

✅ **測試階段**

- 在測試環境使用生產環境的資料副本測試
- 測試 Migration 的回滾功能
- 驗證資料完整性

✅ **生產階段**

- 永遠先備份
- 使用 SQL 腳本而非自動 Migrate
- 在維護窗口執行
- 準備回滾計畫

## 結論

在開發初期頻繁刪除資料庫是可以接受的,但當專案進入測試或生產階段時:

1. **永遠不要** 在生產環境使用 `dotnet ef database drop`
2. **永遠先** 備份資料庫
3. **優先使用** SQL 腳本而非自動 Migration
4. **分階段** 進行重大變更
5. **充分測試** 在非生產環境
