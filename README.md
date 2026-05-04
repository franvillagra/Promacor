# PROMACOR – Sitio Web Mayorista

Sitio e-commerce para **PROMACOR**, mayorista de sistemas de riego, ferretería y productos para viveros en Córdoba, Argentina.

---

## Stack

| Capa | Tecnología |
|------|------------|
| Frontend | Vue 3 (Composition API + `<script setup>`) |
| Estado | Pinia |
| Estilos | Tailwind CSS v3 |
| Build | Vite 5 |
| Backend (opcional) | ASP.NET Core 8 Web API |

---

## Arrancar el proyecto (Frontend)

### Requisitos
- Node.js ≥ 18

```bash
# 1. Instalar dependencias
npm install

# 2. Servidor de desarrollo (http://localhost:5173)
npm run dev

# 3. Build de producción
npm run build

# 4. Preview del build
npm run preview
```

---

## Arrancar el Backend .NET (opcional)

El backend sirve los mismos datos del catálogo via REST. El frontend funciona **sin él** usando datos locales.

### Requisitos
- .NET 8 SDK

```bash
cd Promacor.API

# Correr en modo desarrollo (http://localhost:5000)
dotnet run

# Swagger UI disponible en: http://localhost:5000/swagger
```

### Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/products` | Todos los productos |
| GET | `/api/products?categoria=riego` | Filtrar por categoría |
| GET | `/api/products/{id}` | Producto por ID |
| GET | `/api/categories` | Lista de categorías |

### Conectar frontend al backend

En `src/composables/useCatalog.js`, pasá la URL de la API al inicializar:

```js
// En Catalog.vue
const catalog = useCatalog('http://localhost:5000/api')
```

---

## Estructura del proyecto

```
Promacor/
├── src/
│   ├── components/       # Componentes Vue (Navbar, Hero, Catalog, Cart, Contact…)
│   ├── composables/
│   │   ├── useCatalog.js     # Agente de catálogo (filtrado, búsqueda, API/local)
│   │   └── useWhatsApp.js    # Agente generador de mensajes WhatsApp
│   ├── stores/
│   │   └── cartStore.js      # Pinia store (carrito + localStorage)
│   ├── data/
│   │   └── products.js       # Datos de ejemplo (reemplazable por API)
│   └── assets/main.css       # Tailwind + clases globales
├── Promacor.API/             # ASP.NET Core Web API
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   └── Models/
├── index.html
├── vite.config.js
└── tailwind.config.js
```

---

## Agentes / Composables reutilizables

### `useWhatsApp` — Generador de mensajes

```js
import { useWhatsApp } from '@/composables/useWhatsApp'

const { sendOrder, buildMessage, getWhatsAppUrl, formatPrice } = useWhatsApp()

// Abrir WhatsApp con el pedido
sendOrder(cartItems, total)

// Solo construir el texto (reutilizable en cualquier proyecto)
const text = buildMessage(cartItems, total)
```

### `useCatalog` — Catálogo con filtros

```js
import { useCatalog } from '@/composables/useCatalog'

// Modo local (sin backend)
const { filtered, selectedCategory, searchQuery, loadProducts } = useCatalog()

// Modo API
const catalog = useCatalog('https://mi-api.com/api')
await catalog.loadProducts()
catalog.selectCategory('riego')
catalog.searchQuery.value = 'aspersor'
```

### `useCartStore` — Carrito (Pinia)

```js
import { useCartStore } from '@/stores/cartStore'

const cart = useCartStore()
cart.addItem(product)
cart.setQuantity(product.id, 3)
cart.removeItem(product.id)
cart.clearCart()
// cart.total, cart.count, cart.isEmpty, cart.items
```

---

## Branding

| Token | Valor |
|-------|-------|
| Color primario | `#16a34a` (green-600) |
| Color hover | `#15803d` (green-700) |
| Acento | `#4ade80` (green-400) |
| Fondo oscuro | `#111827` (gray-900) |
| Tipografía | Inter (Google Fonts) |
| Logo | SVG inline (hoja + gota de agua) |

---

## Agregar productos

Editá `src/data/products.js`. Cada producto sigue este modelo:

```js
{
  id: Number,           // único
  nombre: String,
  categoria: String,    // debe coincidir con un id en `categories`
  precio: Number,       // en ARS
  descripcion: String,
  imagen: String,       // URL
  stock: Boolean,
}
```
