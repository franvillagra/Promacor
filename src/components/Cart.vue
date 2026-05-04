<template>
  <!-- Drawer -->
  <aside class="fixed right-0 top-0 bottom-0 z-50 w-full max-w-sm bg-white shadow-2xl flex flex-col">
    <!-- Header -->
    <div class="flex items-center justify-between px-5 py-4 border-b border-gray-100">
      <div class="flex items-center gap-2">
        <svg class="w-5 h-5 text-primary-600" fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round"
            d="M2.25 3h1.386c.51 0 .955.343 1.087.836l.383 1.437M7.5 14.25a3 3 0 00-3 3h15.75m-12.75-3h11.218c1.121-2.3 2.1-4.684 2.924-7.138a60.114 60.114 0 00-16.536-1.84M7.5 14.25L5.106 5.272M6 20.25a.75.75 0 11-1.5 0 .75.75 0 011.5 0zm12.75 0a.75.75 0 11-1.5 0 .75.75 0 011.5 0z" />
        </svg>
        <h2 class="text-lg font-bold text-gray-900">Mi carrito</h2>
        <span v-if="cart.count > 0"
              class="bg-primary-100 text-primary-700 text-xs font-bold px-2 py-0.5 rounded-full">
          {{ cart.count }}
        </span>
      </div>
      <button
        @click="$emit('close')"
        class="p-2 hover:bg-gray-100 rounded-lg transition-colors text-gray-500"
        aria-label="Cerrar carrito"
      >
        <svg class="w-5 h-5" fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12"/>
        </svg>
      </button>
    </div>

    <!-- Items -->
    <div class="flex-1 overflow-y-auto">
      <!-- Empty state -->
      <div v-if="cart.isEmpty" class="flex flex-col items-center justify-center h-full gap-4 text-gray-400 px-6">
        <svg class="w-20 h-20 opacity-30" fill="none" stroke="currentColor" stroke-width="1.2" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round"
            d="M2.25 3h1.386c.51 0 .955.343 1.087.836l.383 1.437M7.5 14.25a3 3 0 00-3 3h15.75m-12.75-3h11.218c1.121-2.3 2.1-4.684 2.924-7.138a60.114 60.114 0 00-16.536-1.84M7.5 14.25L5.106 5.272M6 20.25a.75.75 0 11-1.5 0 .75.75 0 011.5 0zm12.75 0a.75.75 0 11-1.5 0 .75.75 0 011.5 0z" />
        </svg>
        <p class="text-center font-medium">Tu carrito está vacío.<br/>
          <span class="text-sm font-normal">Explorá el catálogo y agregá productos.</span>
        </p>
        <button @click="$emit('close')" class="btn-outline text-sm">Ver catálogo</button>
      </div>

      <!-- Items list -->
      <ul v-else class="divide-y divide-gray-100 px-4 py-2">
        <li
          v-for="item in cart.items"
          :key="item.id"
          class="py-4 flex gap-3 animate-fade-in"
        >
          <img
            :src="item.imagen"
            :alt="item.nombre"
            class="w-16 h-16 rounded-lg object-cover flex-shrink-0 bg-gray-100"
            @error="e => e.target.src = 'https://placehold.co/64x64/dcfce7/16a34a?text=P'"
          />
          <div class="flex-1 min-w-0">
            <p class="text-sm font-semibold text-gray-900 leading-snug line-clamp-2">{{ item.nombre }}</p>
            <p class="text-primary-700 font-bold text-sm mt-1">${{ formatPrice(item.precio) }}</p>

            <!-- Quantity controls -->
            <div class="flex items-center gap-2 mt-2">
              <button
                @click="cart.setQuantity(item.id, item.cantidad - 1)"
                class="w-7 h-7 rounded-lg border border-gray-200 hover:border-primary-400
                       flex items-center justify-center text-gray-600 hover:text-primary-600 transition-colors"
              >
                <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" stroke-width="2.5" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M5 12h14"/>
                </svg>
              </button>
              <span class="w-7 text-center text-sm font-semibold text-gray-900">{{ item.cantidad }}</span>
              <button
                @click="cart.setQuantity(item.id, item.cantidad + 1)"
                class="w-7 h-7 rounded-lg border border-gray-200 hover:border-primary-400
                       flex items-center justify-center text-gray-600 hover:text-primary-600 transition-colors"
              >
                <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" stroke-width="2.5" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15"/>
                </svg>
              </button>

              <span class="ml-auto text-sm font-bold text-gray-700">
                ${{ formatPrice(item.precio * item.cantidad) }}
              </span>
            </div>
          </div>

          <!-- Remove -->
          <button
            @click="cart.removeItem(item.id)"
            class="self-start p-1.5 text-gray-400 hover:text-red-500 hover:bg-red-50
                   rounded-lg transition-colors flex-shrink-0"
            aria-label="Eliminar"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round"
                d="M14.74 9l-.346 9m-4.788 0L9.26 9m9.968-3.21c.342.052.682.107 1.022.166m-1.022-.165L18.16 19.673a2.25 2.25 0 01-2.244 2.077H8.084a2.25 2.25 0 01-2.244-2.077L4.772 5.79m14.456 0a48.108 48.108 0 00-3.478-.397m-12 .562c.34-.059.68-.114 1.022-.165m0 0a48.11 48.11 0 013.478-.397m7.5 0v-.916c0-1.18-.91-2.164-2.09-2.201a51.964 51.964 0 00-3.32 0c-1.18.037-2.09 1.022-2.09 2.201v.916m7.5 0a48.667 48.667 0 00-7.5 0" />
            </svg>
          </button>
        </li>
      </ul>
    </div>

    <!-- Footer -->
    <div v-if="!cart.isEmpty" class="border-t border-gray-100 px-5 py-5 space-y-4 bg-gray-50">
      <!-- Total -->
      <div class="flex justify-between items-center">
        <span class="text-gray-500 font-medium">Total estimado</span>
        <span class="text-2xl font-extrabold text-gray-900">${{ formatPrice(cart.total) }}</span>
      </div>

      <!-- WhatsApp CTA -->
      <button
        @click="sendOrder"
        class="w-full flex items-center justify-center gap-2.5 bg-green-500 hover:bg-green-600
               text-white font-bold py-3.5 px-6 rounded-xl transition-colors shadow-md shadow-green-200"
      >
        <svg class="w-5 h-5" viewBox="0 0 24 24" fill="currentColor">
          <path d="M17.472 14.382c-.297-.149-1.758-.867-2.03-.967-.273-.099-.471-.148-.67.15-.197.297-.767.966-.94 1.164-.173.199-.347.223-.644.075-.297-.15-1.255-.463-2.39-1.475-.883-.788-1.48-1.761-1.653-2.059-.173-.297-.018-.458.13-.606.134-.133.298-.347.446-.52.149-.174.198-.298.298-.497.099-.198.05-.371-.025-.52-.075-.149-.669-1.612-.916-2.207-.242-.579-.487-.5-.669-.51-.173-.008-.371-.01-.57-.01-.198 0-.52.074-.792.372-.272.297-1.04 1.016-1.04 2.479 0 1.462 1.065 2.875 1.213 3.074.149.198 2.096 3.2 5.077 4.487.709.306 1.262.489 1.694.625.712.227 1.36.195 1.871.118.571-.085 1.758-.719 2.006-1.413.248-.694.248-1.289.173-1.413-.074-.124-.272-.198-.57-.347m-5.421 7.403h-.004a9.87 9.87 0 01-5.031-1.378l-.361-.214-3.741.982.998-3.648-.235-.374a9.86 9.86 0 01-1.51-5.26c.001-5.45 4.436-9.884 9.888-9.884 2.64 0 5.122 1.03 6.988 2.898a9.825 9.825 0 012.893 6.994c-.003 5.45-4.437 9.884-9.885 9.884m8.413-18.297A11.815 11.815 0 0012.05 0C5.495 0 .16 5.335.157 11.892c0 2.096.547 4.142 1.588 5.945L.057 24l6.305-1.654a11.882 11.882 0 005.683 1.448h.005c6.554 0 11.89-5.335 11.893-11.893a11.821 11.821 0 00-3.48-8.413Z"/>
        </svg>
        Enviar pedido por WhatsApp
      </button>

      <button
        @click="cart.clearCart()"
        class="w-full text-center text-sm text-gray-400 hover:text-red-500 transition-colors py-1"
      >
        Vaciar carrito
      </button>
    </div>
  </aside>
</template>

<script setup>
import { useCartStore } from '@/stores/cartStore'
import { useWhatsApp } from '@/composables/useWhatsApp'

defineEmits(['close'])

const cart = useCartStore()
const { sendOrder: _send, formatPrice } = useWhatsApp()

function sendOrder() {
  _send(cart.items, cart.total)
}
</script>
