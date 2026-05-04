/**
 * Agente generador de catálogo.
 * Encapsula filtrado, búsqueda y ordenamiento sobre la lista de productos.
 * Puede conectarse a una API sustituyendo `loadProducts`.
 */

import { ref, computed } from 'vue'
import { products as localProducts, categories as localCategories } from '@/data/products'

export function useCatalog(apiUrl = null) {
  const products = ref([])
  const categories = ref([])
  const selectedCategory = ref('all')
  const searchQuery = ref('')
  const loading = ref(false)
  const error = ref(null)

  async function loadProducts() {
    loading.value = true
    error.value = null
    try {
      if (apiUrl) {
        const [prodRes, catRes] = await Promise.all([
          fetch(`${apiUrl}/products`),
          fetch(`${apiUrl}/categories`),
        ])
        products.value = await prodRes.json()
        categories.value = await catRes.json()
      } else {
        // Fuente local (datos de ejemplo)
        products.value = localProducts
        categories.value = localCategories
      }
    } catch (e) {
      error.value = 'No se pudieron cargar los productos.'
      console.error(e)
    } finally {
      loading.value = false
    }
  }

  const filtered = computed(() => {
    let list = products.value
    if (selectedCategory.value !== 'all') {
      list = list.filter(p => p.categoria === selectedCategory.value)
    }
    if (searchQuery.value.trim()) {
      const q = searchQuery.value.toLowerCase()
      list = list.filter(
        p =>
          p.nombre.toLowerCase().includes(q) ||
          p.descripcion.toLowerCase().includes(q)
      )
    }
    return list
  })

  function selectCategory(id) {
    selectedCategory.value = id
  }

  return {
    products,
    categories,
    filtered,
    selectedCategory,
    searchQuery,
    loading,
    error,
    loadProducts,
    selectCategory,
  }
}
