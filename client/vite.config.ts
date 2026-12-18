import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  devtools: {
    // Remove this `apply` property to enable devtools for build as well
    apply: 'serve',
  },
  plugins: [react()],
  server: {
    //In Development, forward /api request to the ASP.net Core backend
    //The browser only talks to Vite, so the backend need no CORS Setup
    proxy: {
      '/api' : 'http://localhost:5282'
    }
  }
})
