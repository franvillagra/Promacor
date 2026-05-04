<template>
  <section id="contacto" class="py-20 bg-gray-900">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="grid lg:grid-cols-2 gap-12 items-center">

        <!-- Info -->
        <div>
          <!-- Logo mini -->
          <div class="flex items-center gap-3 mb-8">
            <div class="w-12 h-12">
              <svg viewBox="0 0 44 44" fill="none">
                <circle cx="22" cy="22" r="22" fill="#16a34a"/>
                <path d="M22 7C13 13 10 22 15 31C17.5 26.5 20 22 22 18C24 22 26.5 26.5 29 31C34 22 31 13 22 7Z"
                      fill="white" fill-opacity="0.95"/>
                <ellipse cx="22" cy="31" rx="4" ry="5" fill="#4ade80"/>
              </svg>
            </div>
            <span class="text-2xl font-extrabold text-white tracking-tight">PROMACOR</span>
          </div>

          <p class="text-gray-400 text-lg leading-relaxed mb-8">
            Mayorista y distribuidora de sistemas de riego, ferretería, media sombra y productos para viveros.
            Más de 15 años abasteciendo a Córdoba y la región.
          </p>

          <!-- Contact details -->
          <ul class="space-y-5">
            <li v-for="item in contactItems" :key="item.label" class="flex items-start gap-4">
              <div class="w-10 h-10 bg-primary-600/20 rounded-xl flex items-center justify-center flex-shrink-0 mt-0.5">
                <component :is="'span'" class="text-lg" v-html="item.icon" />
              </div>
              <div>
                <p class="text-gray-400 text-xs uppercase tracking-wide font-medium mb-0.5">{{ item.label }}</p>
                <component
                  :is="item.href ? 'a' : 'p'"
                  :href="item.href"
                  :target="item.external ? '_blank' : undefined"
                  :rel="item.external ? 'noopener noreferrer' : undefined"
                  class="text-white font-medium"
                  :class="item.href ? 'hover:text-primary-400 transition-colors' : ''"
                >
                  {{ item.value }}
                </component>
              </div>
            </li>
          </ul>

          <!-- WhatsApp CTA -->
          <a
            href="https://wa.me/543515488177"
            target="_blank"
            rel="noopener noreferrer"
            class="inline-flex items-center gap-2.5 mt-10 bg-green-500 hover:bg-green-600
                   text-white font-bold px-6 py-3.5 rounded-xl transition-colors shadow-lg"
          >
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="currentColor">
              <path d="M17.472 14.382c-.297-.149-1.758-.867-2.03-.967-.273-.099-.471-.148-.67.15-.197.297-.767.966-.94 1.164-.173.199-.347.223-.644.075-.297-.15-1.255-.463-2.39-1.475-.883-.788-1.48-1.761-1.653-2.059-.173-.297-.018-.458.13-.606.134-.133.298-.347.446-.52.149-.174.198-.298.298-.497.099-.198.05-.371-.025-.52-.075-.149-.669-1.612-.916-2.207-.242-.579-.487-.5-.669-.51-.173-.008-.371-.01-.57-.01-.198 0-.52.074-.792.372-.272.297-1.04 1.016-1.04 2.479 0 1.462 1.065 2.875 1.213 3.074.149.198 2.096 3.2 5.077 4.487.709.306 1.262.489 1.694.625.712.227 1.36.195 1.871.118.571-.085 1.758-.719 2.006-1.413.248-.694.248-1.289.173-1.413-.074-.124-.272-.198-.57-.347m-5.421 7.403h-.004a9.87 9.87 0 01-5.031-1.378l-.361-.214-3.741.982.998-3.648-.235-.374a9.86 9.86 0 01-1.51-5.26c.001-5.45 4.436-9.884 9.888-9.884 2.64 0 5.122 1.03 6.988 2.898a9.825 9.825 0 012.893 6.994c-.003 5.45-4.437 9.884-9.885 9.884m8.413-18.297A11.815 11.815 0 0012.05 0C5.495 0 .16 5.335.157 11.892c0 2.096.547 4.142 1.588 5.945L.057 24l6.305-1.654a11.882 11.882 0 005.683 1.448h.005c6.554 0 11.89-5.335 11.893-11.893a11.821 11.821 0 00-3.48-8.413Z"/>
            </svg>
            Iniciar chat de WhatsApp
          </a>
        </div>

        <!-- Map placeholder -->
        <div class="rounded-2xl overflow-hidden border border-white/10 bg-gray-800 h-80 lg:h-auto flex flex-col items-center justify-center gap-4 text-gray-500">
          <svg class="w-12 h-12 opacity-40" fill="none" stroke="currentColor" stroke-width="1.5" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round"
              d="M15 10.5a3 3 0 11-6 0 3 3 0 016 0z"/>
            <path stroke-linecap="round" stroke-linejoin="round"
              d="M19.5 10.5c0 7.142-7.5 11.25-7.5 11.25S4.5 17.642 4.5 10.5a7.5 7.5 0 1115 0z"/>
          </svg>
          <p class="text-sm text-center px-6">
            Alonso de la Cámara 777<br/>
            Córdoba, Argentina
          </p>
          <a
            href="https://maps.google.com/?q=Alonso+de+Camara+777+Cordoba+Argentina"
            target="_blank"
            rel="noopener noreferrer"
            class="text-primary-400 hover:text-primary-300 text-sm font-medium transition-colors"
          >
            Ver en Google Maps →
          </a>
        </div>
      </div>

      <!-- Footer bar -->
      <div class="mt-16 pt-8 border-t border-white/10 flex flex-col sm:flex-row justify-between items-center gap-4 text-gray-500 text-sm">
        <p>© {{ new Date().getFullYear() }} PROMACOR. Todos los derechos reservados.</p>
        <p>Córdoba, Argentina</p>
      </div>
    </div>
  </section>
</template>

<script setup>
const contactItems = [
  {
    label: 'Dirección',
    value: 'Alonso de la Cámara 777, Córdoba, Argentina',
    icon: '📍',
    href: 'https://maps.google.com/?q=Alonso+de+la+Cámara+777+Cordoba+Argentina',
    external: true,
  },
  {
    label: 'WhatsApp / Teléfono',
    value: '+54 351 5488177',
    icon: '📱',
    href: 'https://wa.me/543515488177',
    external: true,
  },
  {
    label: 'Email',
    value: 'promacor2002@yahoo.com.ar',
    icon: '✉️',
    href: 'mailto:promacor2002@yahoo.com.ar',
    external: false,
  },
  {
    label: 'Horario',
    value: 'Lun–Vie 8:00 a 18:00',
    icon: '🕐',
    href: null,
  },
]
</script>
