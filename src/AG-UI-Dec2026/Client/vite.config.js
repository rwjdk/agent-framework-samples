import { defineConfig } from "vite";

const backend = process.env.AG_UI_BACKEND_URL;

export default defineConfig({
  server: {
    host: "127.0.0.1",
    port: Number(process.env.PORT ?? 5173),
    strictPort: true,
    proxy: backend ? { "/api": backend } : undefined,
  },
});
