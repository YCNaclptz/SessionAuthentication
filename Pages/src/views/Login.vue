<template lang="">
  <div>
    <el-input v-model="account" style="width: 240px" placeholder="Please input" />
    <el-input
      v-model="password"
      style="width: 240px"
      type="password"
      placeholder="Please input password"
      show-password
    />
  </div>
</template>
<script lang="ts" setup>
import { ref } from 'vue'
const account = ref('')
const password = ref('')
</script>
<style lang=""></style>
