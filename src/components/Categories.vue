<template>
  <section id="categorias" class="py-20 bg-gray-50">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <p class="badge text-center block mx-auto w-fit mb-3">Nuestros rubros</p>
      <h2 class="section-title">¿Qué necesitás hoy?</h2>
      <p class="section-sub">Seleccioná una categoría para explorar el catálogo completo.</p>

      <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-4 mt-12">
        <!-- All categories button -->
        <button
          @click="$emit('filter', 'all')"
          class="card flex flex-col items-center gap-3 p-5 cursor-pointer border-2 transition-all duration-200"
          :class="activeCategory === 'all'
            ? 'border-primary-500 bg-primary-50 shadow-md'
            : 'border-transparent hover:border-primary-200'"
        >
          <span class="text-3xl">🏪</span>
          <span class="text-sm font-semibold text-gray-700 text-center leading-tight">Todos</span>
        </button>

        <button
          v-for="cat in categories"
          :key="cat.id"
          @click="$emit('filter', cat.id)"
          class="card flex flex-col items-center gap-3 p-5 cursor-pointer border-2 transition-all duration-200"
          :class="activeCategory === cat.id
            ? 'border-primary-500 bg-primary-50 shadow-md'
            : 'border-transparent hover:border-primary-200'"
        >
          <span class="text-3xl">{{ cat.icono }}</span>
          <span class="text-sm font-semibold text-gray-700 text-center leading-tight">{{ cat.nombre }}</span>
        </button>
      </div>
    </div>
  </section>
</template>

<script setup>
import { ref } from 'vue'
import { categories } from '@/data/products'

const props = defineProps({
  activeCategory: { type: String, default: 'all' }
})

defineEmits(['filter'])
</script>
