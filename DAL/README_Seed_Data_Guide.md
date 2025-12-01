<!-- @format -->

# EF Core 建立假資料 (Seed Data) 完整指南

## 方法 1: 使用 `HasData` (推薦用於靜態資料)

### 優點

- ✅ 資料會包含在 Migration 中
- ✅ 適合初始設定資料
- ✅ 資料庫建立時自動插入
- ✅ 可版本控制

### 缺點

- ❌ 只能用於簡單的靜態資料
- ❌ 不支援複雜的導航屬性
- ❌ 更新種子資料需要新的 Migration

### 實作方式

在 `LoginDbContext.cs` 的 `OnModelCreating` 中:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // 配置實體...

    // 種子資料
    modelBuilder.Entity<User>().HasData(
        new User { Id = 1, UserId = "admin", UserName = "管理員", Password = "hash123" },
        new User { Id = 2, UserId = "user001", UserName = "測試用戶", Password = "hash456" }
    );

    modelBuilder.Entity<Authentication>().HasData(
        new Authentication { Id = 1, AuthenticationId = "auth001", Action = "Read" },
        new Authentication { Id = 2, AuthenticationId = "auth002", Action = "Write" }
    );

    // 多對多關係需要手動指定中間表資料
    modelBuilder.Entity("UserAuthentication").HasData(
        new { UserId = 1, AuthenticationId = 1 },
        new { UserId = 1, AuthenticationId = 2 }
    );
}
```

建立 Migration:

```bash
dotnet ef migrations add SeedInitialData --project DAL/DAL.csproj --startup-project Login/Login.csproj
dotnet ef database update --project DAL/DAL.csproj --startup-project Login/Login.csproj
```

---

## 方法 2: 在應用程式啟動時插入 (推薦用於開發環境)

### 優點

- ✅ 可使用完整的 C# 邏輯
- ✅ 支援導航屬性
- ✅ 可以依賴外部服務(如密碼雜湊)
- ✅ 易於維護和更新

### 缺點

- ❌ 每次啟動都需要檢查
- ❌ 不包含在 Migration 中

### 實作方式

1. **建立 Seeder 類別** (已在 `BLL/DatabaseSeeder.cs` 中)

2. **在 Program.cs 中註冊並執行**:

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// 註冊服務
builder.Services.AddDbContext<LoginDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<DatabaseSeeder>();

var app = builder.Build();

// 在開發環境中自動種子資料
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

app.Run();
```

---

## 方法 3: 使用 Bogus 套件產生大量假資料

### 安裝 Bogus

```bash
cd BLL
dotnet add package Bogus
dotnet add package BCrypt.Net-Next
```

### 使用方式

```csharp
using Bogus;

var userFaker = new Faker<User>()
    .RuleFor(u => u.UserId, f => f.Internet.UserName())
    .RuleFor(u => u.UserName, f => f.Name.FullName())
    .RuleFor(u => u.Password, f => BCrypt.Net.BCrypt.HashPassword("Password123"));

// 產生 100 筆假用戶
var fakeUsers = userFaker.Generate(100);

await context.Users.AddRangeAsync(fakeUsers);
await context.SaveChangesAsync();
```

### Bogus 常用方法

```csharp
var faker = new Faker();

// 個人資訊
faker.Name.FullName()          // 張三
faker.Name.FirstName()         // 三
faker.Name.LastName()          // 張
faker.Internet.Email()         // test@example.com
faker.Internet.UserName()      // john_doe123
faker.Phone.PhoneNumber()      // 0912-345-678

// 地址
faker.Address.City()           // 台北市
faker.Address.StreetAddress()  // 中山路123號

// 公司
faker.Company.CompanyName()    // ABC科技股份有限公司

// 隨機資料
faker.Random.Int(1, 100)       // 1-100 的隨機數字
faker.Random.Bool()            // true/false
faker.Random.Guid()            // GUID
faker.PickRandom(new[] { "A", "B", "C" })  // 隨機選一個

// 日期時間
faker.Date.Past()              // 過去的日期
faker.Date.Future()            // 未來的日期
faker.Date.Between(start, end) // 指定範圍
```

---

## 方法 4: 使用 SQL 腳本

適合一次性大量資料匯入或從其他系統遷移資料。

### 建立 SQL 種子檔案

```sql
-- DAL/Migrations/Seeds/InitialData.sql
SET IDENTITY_INSERT [Users] ON;

INSERT INTO [Users] ([Id], [UserId], [UserName], [Password])
VALUES
    (1, 'admin', N'系統管理員', 'hash123'),
    (2, 'user001', N'測試用戶1', 'hash456'),
    (3, 'user002', N'測試用戶2', 'hash789');

SET IDENTITY_INSERT [Users] OFF;

SET IDENTITY_INSERT [Authentications] ON;

INSERT INTO [Authentications] ([Id], [AuthenticationId], [Action])
VALUES
    (1, 'auth001', 'Read'),
    (2, 'auth002', 'Write'),
    (3, 'auth003', 'Delete');

SET IDENTITY_INSERT [Authentications] OFF;

INSERT INTO [UserAuthentication] ([UserId], [AuthenticationId])
VALUES
    (1, 1), (1, 2), (1, 3),
    (2, 1), (2, 2),
    (3, 1);
```

### 執行 SQL 腳本

```bash
# 使用 sqlcmd
sqlcmd -S ServerName -d LoginDemo -i InitialData.sql

# 或在 Migration 中執行
protected override void Up(MigrationBuilder migrationBuilder)
{
    var sqlFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Seeds", "InitialData.sql");
    var sql = File.ReadAllText(sqlFile);
    migrationBuilder.Sql(sql);
}
```

---

## 最佳實踐建議

### 開發環境

```csharp
if (app.Environment.IsDevelopment())
{
    // 使用 DatabaseSeeder 或 Bogus 產生測試資料
    await seeder.SeedWithBogusAsync(100);
}
```

### 測試環境

```csharp
// 使用固定的種子資料確保測試可重複性
modelBuilder.Entity<User>().HasData(/* 固定資料 */);
```

### 生產環境

```csharp
// 只使用 HasData 插入必要的初始設定資料
// 或使用專門的資料遷移腳本
// 永遠不要自動產生假資料
```

---

## 完整範例: Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LoginDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<DatabaseSeeder>();

var app = builder.Build();

// 根據環境決定種子策略
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<LoginDbContext>();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

    // 確保資料庫已建立
    context.Database.EnsureCreated();

    // 種子測試資料
    await seeder.SeedAsync();

    // 或使用 Bogus 產生大量測試資料
    // await seeder.SeedWithBogusAsync(100);
}

app.Run();
```

---

## 常見問題

### Q: HasData 和 動態插入 該選哪個?

**HasData 適用於:**

- 系統必需的初始資料(角色、權限、設定)
- 不會頻繁變動的資料
- 需要版本控制的資料

**動態插入適用於:**

- 開發測試資料
- 需要密碼雜湊等複雜邏輯
- 經常變動的資料

### Q: 如何避免重複插入?

```csharp
public async Task SeedAsync()
{
    // 檢查是否已有資料
    if (await _context.Users.AnyAsync())
    {
        return; // 已有資料,跳過
    }

    // 或檢查特定資料
    if (!await _context.Users.AnyAsync(u => u.UserId == "admin"))
    {
        // 插入管理員帳號
    }
}
```

### Q: 多對多關係如何種子?

**使用 HasData (需手動指定中間表):**

```csharp
modelBuilder.Entity("UserAuthentication").HasData(
    new { UserId = 1, AuthenticationId = 1 }
);
```

**使用動態插入 (可使用導航屬性):**

```csharp
var user = new User { /* ... */ };
var auth = new Authentication { /* ... */ };
user.Authentications = new List<Authentication> { auth };
await context.SaveChangesAsync();
```

---

## 總結

| 方法     | 適用場景     | 複雜度 | 靈活性 |
| -------- | ------------ | ------ | ------ |
| HasData  | 初始設定資料 | 低     | 低     |
| 動態插入 | 開發測試     | 中     | 高     |
| Bogus    | 大量測試資料 | 中     | 高     |
| SQL 腳本 | 資料遷移     | 高     | 中     |

**建議組合使用:**

- HasData: 角色、權限等系統必需資料
- DatabaseSeeder: 開發環境的測試帳號
- Bogus: 需要大量測試資料時
