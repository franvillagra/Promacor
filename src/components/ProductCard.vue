<template>
  <div class="card flex flex-col group">
    <!-- Image -->
    <div class="relative overflow-hidden aspect-[4/3] bg-gray-100">
      <img
        :src="product.imagen"
        :alt="product.nombre"
        class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-500"
        loading="lazy"
        @error="onImgError"
      />
      <!-- Out of stock overlay -->
      <div v-if="!product.stock" class="absolute inset-0 bg-black/50 flex items-center justify-center">
        <span class="bg-white text-gray-800 text-sm font-semibold px-3 py-1 rounded-full">Sin stock</span>
      </div>
      <!-- Category badge -->
      <span class="absolute top-3 left-3 badge text-xs">{{ categoryLabel }}</span>
    </div>

    <!-- Content -->
    <div class="flex flex-col flex-1 p-4 gap-2">
      <h3 class="font-semibold text-gray-900 leading-snug">{{ product.nombre }}</h3>
      <p class="text-sm text-gray-500 flex-1 leading-relaxed line-clamp-2">{{ product.descripcion }}</p>

      <div class="flex items-center justify-between mt-3">
        <span class="text-xl font-extrabold text-primary-700">
          ${{ formatPrice(product.precio) }}
        </span>

        <button
          :disabled="!product.stock || added"
          @click="handleAdd"
          class="flex items-center gap-1.5 text-sm font-semibold px-4 py-2 rounded-lg transition-all duration-200"
          :class="added
            ? 'bg-primary-100 text-primary-700 cursor-default'
            : product.stock
              ? 'bg-primary-600 hover:bg-primary-700 text-white shadow-sm hover:shadow'
              : 'bg-gray-200 text-gray-400 cursor-not-allowed'"
        >
          <svg v-if="!added" class="w-4 h-4" fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round"
              d="M2.25 3h1.386c.51 0 .955.343 1.087.836l.383 1.437M7.5 14.25a3 3 0 00-3 3h15.75m-12.75-3h11.218c1.121-2.3 2.1-4.684 2.924-7.138a60.114 60.114 0 00-16.536-1.84M7.5 14.25L5.106 5.272M6 20.25a.75.75 0 11-1.5 0 .75.75 0 011.5 0zm12.75 0a.75.75 0 11-1.5 0 .75.75 0 011.5 0z" />
          </svg>
          <svg v-else class="w-4 h-4" fill="none" stroke="currentColor" stroke-width="2.5" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5"/>
          </svg>
          {{ added ? 'Agregado' : 'Agregar' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useCartStore } from '@/stores/cartStore'
import { categories } from '@/data/products'

const props = defineProps({
  product: { type: Object, required: true }
})

const emit = defineEmits(['added'])
const cart = useCartStore()
const added = ref(false)

const categoryLabel = computed(() => {
  const cat = categories.find(c => c.id === props.product.categoria)
  return cat ? cat.nombre : props.product.categoria
})

function formatPrice(n) {
  return n.toLocaleString('es-AR')
}

function handleAdd() {
  cart.addItem(props.product)
  added.value = true
  emit('added')
  setTimeout(() => { added.value = false }, 2000)
}

function onImgError(e) {
  e.target.src = `https://placehold.co/400x300/dcfce7/16a34a?text=${encodeURIComponent(props.product.nombre)}`
}
</script>
