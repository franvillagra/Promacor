<template>
  <section id="catalogo" class="py-20 bg-white">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <p class="badge text-center block mx-auto w-fit mb-3">Catálogo</p>
      <h2 class="section-title">Nuestros productos</h2>
      <p class="section-sub">{{ filtered.length }} productos disponibles</p>

      <!-- Search -->
      <div class="mt-8 max-w-md mx-auto relative">
        <svg class="absolute left-3.5 top-1/2 -translate-y-1/2 w-5 h-5 text-gray-400 pointer-events-none"
             fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round"
            d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z"/>
        </svg>
        <input
          v-model="searchQuery"
          type="search"
          placeholder="Buscar productos..."
          class="w-full pl-10 pr-4 py-3 border border-gray-200 rounded-xl text-sm
                 focus:outline-none focus:ring-2 focus:ring-primary-400 focus:border-transparent"
        />
      </div>

      <!-- Loading -->
      <div v-if="loading" class="flex justify-center mt-16">
        <div class="w-10 h-10 border-4 border-primary-200 border-t-primary-600 rounded-full animate-spin" />
      </div>

      <!-- Error -->
      <div v-else-if="error" class="text-center mt-16 text-red-500">{{ error }}</div>

      <!-- Empty state -->
      <div v-else-if="filtered.length === 0" class="text-center mt-16 text-gray-400">
        <svg class="w-16 h-16 mx-auto mb-4 opacity-40" fill="none" stroke="currentColor" stroke-width="1.5" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round"
            d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z"/>
        </svg>
        <p class="text-lg font-medium">No se encontraron productos</p>
        <button @click="searchQuery = ''" class="mt-3 text-primary-600 hover:underline text-sm">
          Limpiar búsqueda
        </button>
      </div>

      <!-- Grid -->
      <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6 mt-10">
        <ProductCard
          v-for="product in filtered"
          :key="product.id"
          :product="product"
          class="animate-fade-in"
          @added="$emit('open-cart')"
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import { watch, onMounted } from 'vue'
import ProductCard from '@/components/ProductCard.vue'
import { useCatalog } from '@/composables/useCatalog'

const props = defineProps({
  categoryFilter: { type: String, default: 'all' }
})

defineEmits(['open-cart'])

const { filtered, selectedCategory, searchQuery, loading, error, loadProducts } = useCatalog()

watch(() => props.categoryFilter, val => { selectedCategory.value = val }, { immediate: true })

onMounted(loadProducts)
</script>
