import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useCartStore = defineStore('cart', () => {
  const items = ref(JSON.parse(localStorage.getItem('promacor_cart') || '[]'))

  const total = computed(() =>
    items.value.reduce((sum, item) => sum + item.precio * item.cantidad, 0)
  )

  const count = computed(() =>
    items.value.reduce((sum, item) => sum + item.cantidad, 0)
  )

  const isEmpty = computed(() => items.value.length === 0)

  function addItem(product) {
    const existing = items.value.find(i => i.id === product.id)
    if (existing) {
      existing.cantidad++
    } else {
      items.value.push({ ...product, cantidad: 1 })
    }
    _persist()
  }

  function removeItem(id) {
    items.value = items.value.filter(i => i.id !== id)
    _persist()
  }

  function setQuantity(id, cantidad) {
    const item = items.value.find(i => i.id === id)
    if (!item) return
    if (cantidad <= 0) {
      removeItem(id)
    } else {
      item.cantidad = cantidad
      _persist()
    }
  }

  function clearCart() {
    items.value = []
    _persist()
  }

  function _persist() {
    localStorage.setItem('promacor_cart', JSON.stringify(items.value))
  }

  return { items, total, count, isEmpty, addItem, removeItem, setQuantity, clearCart }
})
