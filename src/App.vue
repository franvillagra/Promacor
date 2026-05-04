<template>
  <div class="min-h-screen">
    <Navbar @open-cart="cartOpen = true" />

    <main>
      <Hero />
      <Categories @filter="onCategoryFilter" />
      <Catalog :category-filter="activeCategory" @open-cart="cartOpen = true" />
      <Contact />
    </main>

    <!-- Cart drawer -->
    <Transition name="overlay">
      <div v-if="cartOpen" class="cart-overlay" @click="cartOpen = false" />
    </Transition>
    <Transition name="cart">
      <Cart v-if="cartOpen" @close="cartOpen = false" />
    </Transition>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import Navbar from '@/components/Navbar.vue'
import Hero from '@/components/Hero.vue'
import Categories from '@/components/Categories.vue'
import Catalog from '@/components/Catalog.vue'
import Cart from '@/components/Cart.vue'
import Contact from '@/components/Contact.vue'

const cartOpen = ref(false)
const activeCategory = ref('all')

function onCategoryFilter(categoryId) {
  activeCategory.value = categoryId
  document.getElementById('catalogo')?.scrollIntoView({ behavior: 'smooth' })
}
</script>

<style>
/* Cart slide-in/out */
.cart-enter-active,
.cart-leave-active {
  transition: transform 0.3s ease;
}
.cart-enter-from,
.cart-leave-to {
  transform: translateX(100%);
}

/* Overlay fade */
.overlay-enter-active,
.overlay-leave-active {
  transition: opacity 0.3s ease;
}
.overlay-enter-from,
.overlay-leave-to {
  opacity: 0;
}
</style>
