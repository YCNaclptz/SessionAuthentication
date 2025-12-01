<template>
  <div class="login-container">
    <div class="login-card">
      <div class="login-header">
        <div class="logo">
          <svg viewBox="0 0 24 24" width="48" height="48" fill="currentColor">
            <path d="M12 2L2 7v10c0 5.55 3.84 10.74 9 12 5.16-1.26 9-6.45 9-12V7l-10-5z" />
          </svg>
        </div>
        <h1 class="title">歡迎回來</h1>
        <p class="subtitle">請登入您的帳號以繼續</p>
      </div>

      <form class="login-form" @submit.prevent="handleLogin">
        <div class="form-group">
          <label for="account">帳號</label>
          <el-input
            id="account"
            v-model="account"
            placeholder="請輸入您的帳號"
            size="large"
            :prefix-icon="UserIcon"
            clearable
          />
        </div>

        <div class="form-group">
          <label for="password">密碼</label>
          <el-input
            id="password"
            v-model="password"
            type="password"
            placeholder="請輸入您的密碼"
            size="large"
            :prefix-icon="LockIcon"
            show-password
          />
        </div>

        <div class="form-options">
          <el-checkbox v-model="rememberMe">記住我</el-checkbox>
          <a href="#" class="forgot-link">忘記密碼？</a>
        </div>

        <el-button
          type="primary"
          size="large"
          class="login-button"
          :loading="loading"
          native-type="submit"
        >
          登入
        </el-button>

        <div class="register-prompt">
          還沒有帳號？ <a href="#" class="register-link">立即註冊</a>
        </div>
      </form>

      <div class="divider">
        <span>或使用以下方式登入</span>
      </div>

      <div class="social-login">
        <button type="button" class="social-button google">
          <svg viewBox="0 0 24 24" width="20" height="20">
            <path
              fill="#EA4335"
              d="M5.27 9.76A7.5 7.5 0 0 1 12 4.5c1.98 0 3.73.73 5.1 1.93l3.8-3.8C18.47.89 15.47 0 12 0 7.31 0 3.25 2.69 1.28 6.58l3.99 3.18z"
            />
            <path
              fill="#34A853"
              d="M16.04 18.01A7.5 7.5 0 0 1 5.27 14.24l-3.99 3.18C3.25 21.31 7.31 24 12 24c3.24 0 6.17-.85 8.49-2.34l-4.45-3.65z"
            />
            <path
              fill="#4A90E2"
              d="M21.83 10.09h-9.77v4.82h5.58c-.53 1.65-1.86 3.03-3.64 3.79l4.45 3.65C21.3 20.85 24 17.34 24 12c0-.69-.07-1.35-.17-2.09h-.01z"
            />
            <path
              fill="#FBBC05"
              d="M5.27 14.24a7.43 7.43 0 0 1 0-4.48L1.28 6.58A11.99 11.99 0 0 0 0 12c0 1.93.46 3.76 1.28 5.42l3.99-3.18z"
            />
          </svg>
          Google
        </button>
        <button type="button" class="social-button github">
          <svg viewBox="0 0 24 24" width="20" height="20" fill="currentColor">
            <path
              d="M12 0C5.37 0 0 5.37 0 12c0 5.31 3.435 9.795 8.205 11.385.6.105.825-.255.825-.57 0-.285-.015-1.23-.015-2.235-3.015.555-3.795-.735-4.035-1.41-.135-.345-.72-1.41-1.23-1.695-.42-.225-1.02-.78-.015-.795.945-.015 1.62.87 1.845 1.23 1.08 1.815 2.805 1.305 3.495.99.105-.78.42-1.305.765-1.605-2.67-.3-5.46-1.335-5.46-5.925 0-1.305.465-2.385 1.23-3.225-.12-.3-.54-1.53.12-3.18 0 0 1.005-.315 3.3 1.23.96-.27 1.98-.405 3-.405s2.04.135 3 .405c2.295-1.56 3.3-1.23 3.3-1.23.66 1.65.24 2.88.12 3.18.765.84 1.23 1.905 1.23 3.225 0 4.605-2.805 5.625-5.475 5.925.435.375.81 1.095.81 2.22 0 1.605-.015 2.895-.015 3.3 0 .315.225.69.825.57A12.02 12.02 0 0 0 24 12c0-6.63-5.37-12-12-12z"
            />
          </svg>
          GitHub
        </button>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { User as UserIcon, Lock as LockIcon } from '@element-plus/icons-vue'

const account = ref('')
const password = ref('')
const rememberMe = ref(false)
const loading = ref(false)

const handleLogin = async () => {
  if (!account.value || !password.value) {
    return
  }

  loading.value = true

  // 模擬登入請求
  setTimeout(() => {
    loading.value = false
    console.log('登入:', {
      account: account.value,
      password: password.value,
      rememberMe: rememberMe.value,
    })
  }, 1500)
}
</script>

<style scoped>
.login-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 20px;
  position: relative;
  overflow: hidden;
}

.login-container::before {
  content: '';
  position: absolute;
  width: 200%;
  height: 200%;
  background:
    radial-gradient(circle at 20% 50%, rgba(255, 255, 255, 0.1) 0%, transparent 50%),
    radial-gradient(circle at 80% 80%, rgba(255, 255, 255, 0.1) 0%, transparent 50%);
  animation: float 20s ease-in-out infinite;
}

@keyframes float {
  0%,
  100% {
    transform: translate(0, 0) rotate(0deg);
  }
  50% {
    transform: translate(-30px, -30px) rotate(5deg);
  }
}

.login-card {
  background: rgba(255, 255, 255, 0.98);
  border-radius: 24px;
  padding: 48px 40px;
  width: 100%;
  max-width: 440px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
  backdrop-filter: blur(10px);
  position: relative;
  z-index: 1;
  animation: slideUp 0.6s ease-out;
}

@keyframes slideUp {
  from {
    opacity: 0;
    transform: translateY(30px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.login-header {
  text-align: center;
  margin-bottom: 32px;
}

.logo {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 80px;
  height: 80px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 20px;
  margin-bottom: 24px;
  color: white;
  box-shadow: 0 8px 24px rgba(102, 126, 234, 0.4);
  transition: transform 0.3s ease;
}

.logo:hover {
  transform: scale(1.05) rotate(5deg);
}

.title {
  font-size: 28px;
  font-weight: 700;
  color: #1a202c;
  margin: 0 0 8px 0;
  letter-spacing: -0.5px;
}

.subtitle {
  font-size: 14px;
  color: #718096;
  margin: 0;
}

.login-form {
  margin-bottom: 24px;
}

.form-group {
  margin-bottom: 20px;
}

.form-group label {
  display: block;
  font-size: 14px;
  font-weight: 600;
  color: #2d3748;
  margin-bottom: 8px;
}

.form-group :deep(.el-input__wrapper) {
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
  transition: all 0.3s ease;
}

.form-group :deep(.el-input__wrapper:hover) {
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.15);
}

.form-group :deep(.el-input__wrapper.is-focus) {
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.form-options {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
  font-size: 14px;
}

.forgot-link {
  color: #667eea;
  text-decoration: none;
  font-weight: 500;
  transition: color 0.3s ease;
}

.forgot-link:hover {
  color: #764ba2;
}

.login-button {
  width: 100%;
  height: 48px;
  font-size: 16px;
  font-weight: 600;
  border-radius: 12px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  box-shadow: 0 4px 15px rgba(102, 126, 234, 0.4);
  transition: all 0.3s ease;
}

.login-button:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(102, 126, 234, 0.5);
}

.login-button:active {
  transform: translateY(0);
}

.register-prompt {
  text-align: center;
  margin-top: 20px;
  font-size: 14px;
  color: #718096;
}

.register-link {
  color: #667eea;
  text-decoration: none;
  font-weight: 600;
  transition: color 0.3s ease;
}

.register-link:hover {
  color: #764ba2;
  text-decoration: underline;
}

.divider {
  position: relative;
  text-align: center;
  margin: 32px 0;
}

.divider::before {
  content: '';
  position: absolute;
  left: 0;
  top: 50%;
  width: 100%;
  height: 1px;
  background: #e2e8f0;
}

.divider span {
  position: relative;
  display: inline-block;
  padding: 0 16px;
  background: white;
  color: #a0aec0;
  font-size: 13px;
}

.social-login {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}

.social-button {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 12px;
  border: 1.5px solid #e2e8f0;
  border-radius: 12px;
  background: white;
  font-size: 14px;
  font-weight: 500;
  color: #2d3748;
  cursor: pointer;
  transition: all 0.3s ease;
}

.social-button:hover {
  background: #f7fafc;
  border-color: #cbd5e0;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
}

.social-button.google svg {
  width: 20px;
  height: 20px;
}

.social-button.github svg {
  width: 20px;
  height: 20px;
}

@media (max-width: 480px) {
  .login-card {
    padding: 32px 24px;
  }

  .title {
    font-size: 24px;
  }

  .social-login {
    grid-template-columns: 1fr;
  }
}
</style>
