# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

E-commerce frontend for **PROMACOR**, a wholesale distributor of irrigation systems, hardware, and nursery products in Córdoba, Argentina. Orders are placed via WhatsApp (no payment processing).

## Commands

```bash
npm install          # install dependencies
npm run dev          # dev server at http://localhost:5173
npm run build        # production build → dist/
npm run preview      # preview production build
```

Backend (.NET 8, optional):
```bash
cd Promacor.API && dotnet run   # API at http://localhost:5000, Swagger at /swagger
```

## Architecture

### Frontend (`src/`)

```
components/     UI components (one per section)
composables/    Reusable agents (useCatalog, useWhatsApp)
stores/         Pinia stores (cartStore)
data/           Local product/category seed data
assets/         Tailwind CSS + global component classes
```

**Data flow:** `App.vue` owns `cartOpen` and `activeCategory` state. `Categories` emits `filter` → `App` updates `activeCategory` → passed as prop to `Catalog`. Cart is a slide-in drawer (z-50) controlled by `App`.

**Catalog:** `useCatalog` composable handles filtering/search. Pass `apiUrl` to switch from local data to the .NET backend. `Catalog.vue` calls `loadProducts()` on mount.

**Cart:** Pinia store (`cartStore`) persists to `localStorage` under key `promacor_cart`. `Cart.vue` is a fixed right-side drawer with quantity controls.

**WhatsApp:** `useWhatsApp` composable formats and opens `https://wa.me/543515488177?text=...`. The message includes product list + total.

### Backend (`Promacor.API/`)

Clean architecture: `Controllers → Services → Repositories`. Currently uses in-memory seed data in `ProductRepository.cs`. Replace with EF Core + DbContext for production. CORS is pre-configured for `http://localhost:5173`.

## Key conventions

- All components use `<script setup>` (Composition API).
- Tailwind utility classes only; component classes defined in `src/assets/main.css` under `@layer components` (`.btn-primary`, `.card`, `.badge`, `.section-title`).
- Product model fields: `id`, `nombre`, `categoria`, `precio`, `descripcion`, `imagen`, `stock`.
- Category `id` values must match product `categoria` strings (e.g. `'riego'`, `'ferreteria'`, `'viveros'`, `'media-sombra'`, `'mangueras'`, `'jardineria'`).
- Prices are in ARS, formatted with `toLocaleString('es-AR')`.
