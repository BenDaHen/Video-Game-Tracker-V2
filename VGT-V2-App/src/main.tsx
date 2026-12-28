import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.tsx'
import SupabaseTest from './SupabaseTest.tsx'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
    <SupabaseTest />
  </StrictMode>,
)

