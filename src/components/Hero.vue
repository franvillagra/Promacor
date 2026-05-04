<template>
  <section id="inicio" class="relative min-h-screen flex items-center justify-center overflow-hidden">
    <!-- Background gradient -->
    <div class="absolute inset-0 bg-gradient-to-br from-primary-900 via-primary-800 to-gray-900" />

    <!-- Decorative blobs -->
    <div class="absolute -top-32 -right-32 w-96 h-96 bg-primary-600/30 rounded-full blur-3xl pointer-events-none" />
    <div class="absolute -bottom-20 -left-20 w-80 h-80 bg-primary-500/20 rounded-full blur-3xl pointer-events-none" />

    <!-- Content -->
    <div class="relative z-10 max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 text-center">
      <!-- Badge -->
      <div class="inline-flex items-center gap-2 bg-white/10 backdrop-blur-sm border border-white/20
                  text-white text-sm font-medium px-4 py-1.5 rounded-full mb-8">
        <span class="w-2 h-2 bg-green-400 rounded-full animate-pulse" />
        Mayorista en Córdoba, Argentina
      </div>

      <!-- Headline -->
      <h1 class="text-4xl sm:text-5xl lg:text-7xl font-extrabold text-white leading-tight mb-6">
        Todo para tu
        <span class="text-transparent bg-clip-text bg-gradient-to-r from-green-300 to-emerald-400">
          jardín y cultivo
        </span>
      </h1>

      <p class="text-lg sm:text-xl text-white/75 max-w-2xl mx-auto mb-10 leading-relaxed">
        Sistemas de riego, ferretería, media sombra y productos para viveros.
        <strong class="text-white/90">Precios mayoristas</strong>, atención personalizada.
      </p>

      <!-- CTAs -->
      <div class="flex flex-col sm:flex-row items-center justify-center gap-4 mb-16">
        <a href="#catalogo" class="btn-primary text-base px-8 py-4 rounded-xl shadow-lg shadow-primary-900/40">
          Ver catálogo
        </a>
        <a
          href="https://wa.me/543515588177"
          target="_blank"
          rel="noopener noreferrer"
          class="flex items-center gap-2.5 bg-white/10 hover:bg-white/20 border border-white/30
                 text-white font-semibold px-8 py-4 rounded-xl transition-all backdrop-blur-sm"
        >
          <svg class="w-5 h-5" viewBox="0 0 24 24" fill="currentColor">
            <path d="M17.472 14.382c-.297-.149-1.758-.867-2.03-.967-.273-.099-.471-.148-.67.15-.197.297-.767.966-.94 1.164-.173.199-.347.223-.644.075-.297-.15-1.255-.463-2.39-1.475-.883-.788-1.48-1.761-1.653-2.059-.173-.297-.018-.458.13-.606.134-.133.298-.347.446-.52.149-.174.198-.298.298-.497.099-.198.05-.371-.025-.52-.075-.149-.669-1.612-.916-2.207-.242-.579-.487-.5-.669-.51-.173-.008-.371-.01-.57-.01-.198 0-.52.074-.792.372-.272.297-1.04 1.016-1.04 2.479 0 1.462 1.065 2.875 1.213 3.074.149.198 2.096 3.2 5.077 4.487.709.306 1.262.489 1.694.625.712.227 1.36.195 1.871.118.571-.085 1.758-.719 2.006-1.413.248-.694.248-1.289.173-1.413-.074-.124-.272-.198-.57-.347m-5.421 7.403h-.004a9.87 9.87 0 01-5.031-1.378l-.361-.214-3.741.982.998-3.648-.235-.374a9.86 9.86 0 01-1.51-5.26c.001-5.45 4.436-9.884 9.888-9.884 2.64 0 5.122 1.03 6.988 2.898a9.825 9.825 0 012.893 6.994c-.003 5.45-4.437 9.884-9.885 9.884m8.413-18.297A11.815 11.815 0 0012.05 0C5.495 0 .16 5.335.157 11.892c0 2.096.547 4.142 1.588 5.945L.057 24l6.305-1.654a11.882 11.882 0 005.683 1.448h.005c6.554 0 11.89-5.335 11.893-11.893a11.821 11.821 0 00-3.48-8.413Z"/>
          </svg>
          Consultar por WhatsApp
        </a>
      </div>

      <!-- Stats -->
      <div class="grid grid-cols-3 gap-4 max-w-sm mx-auto sm:max-w-md">
        <div v-for="stat in stats" :key="stat.label" class="text-center">
          <p class="text-2xl sm:text-3xl font-extrabold text-white">{{ stat.value }}</p>
          <p class="text-white/60 text-xs sm:text-sm mt-0.5">{{ stat.label }}</p>
        </div>
      </div>
    </div>

    <!-- Scroll indicator -->
    <div class="absolute bottom-8 left-1/2 -translate-x-1/2 flex flex-col items-center gap-1 text-white/40">
      <span class="text-xs uppercase tracking-widest">Explorar</span>
      <svg class="w-5 h-5 animate-bounce" fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 8.25l-7.5 7.5-7.5-7.5"/>
      </svg>
    </div>
  </section>
</template>

<script setup>
const stats = [
  { value: '+200', label: 'Productos' },
  { value: '15+', label: 'Años de exp.' },
  { value: 'CBA', label: 'Córdoba' },
]
</script>
