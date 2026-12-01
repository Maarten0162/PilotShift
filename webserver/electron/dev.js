// Starts the Vite dev server and opens it in Electron, with hot reload for the React app.
import { spawn } from 'node:child_process'
import electron from 'electron'
import { createServer } from 'vite'

const server = await createServer()
await server.listen()
server.printUrls()

const child = spawn(electron, ['.'], {
  stdio: 'inherit',
  env: { ...process.env, VITE_DEV_SERVER_URL: server.resolvedUrls.local[0] }
})

child.on('close', async (code) => {
  await server.close()
  process.exit(code ?? 0)
})
