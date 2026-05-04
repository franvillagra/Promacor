/**
 * Agente generador de mensajes WhatsApp.
 * Reutilizable: recibe un carrito genérico y devuelve URL lista para abrir.
 */

const PHONE = '543515488177'

export function useWhatsApp() {
  /**
   * Genera el texto del pedido a partir del carrito.
   * @param {Array<{nombre: string, cantidad: number, precio: number}>} items
   * @param {number} total
   * @returns {string}
   */
  function buildMessage(items, total) {
    const lines = items.map(
      item =>
        `• ${item.nombre} ×${item.cantidad}  →  $${formatPrice(item.precio * item.cantidad)}`
    )
    return [
      '🛒 *Pedido PROMACOR*',
      '─────────────────',
      ...lines,
      '─────────────────',
      `💰 *Total: $${formatPrice(total)}*`,
      '',
      '_Por favor confirmar disponibilidad y forma de pago._',
    ].join('\n')
  }

  /**
   * Abre WhatsApp con el resumen del pedido.
   */
  function sendOrder(items, total) {
    const text = buildMessage(items, total)
    const url = `https://wa.me/${PHONE}?text=${encodeURIComponent(text)}`
    window.open(url, '_blank', 'noopener,noreferrer')
  }

  /**
   * Retorna la URL de WhatsApp sin abrirla (útil para <a :href>).
   */
  function getWhatsAppUrl(items, total) {
    return `https://wa.me/${PHONE}?text=${encodeURIComponent(buildMessage(items, total))}`
  }

  function formatPrice(n) {
    return n.toLocaleString('es-AR', { minimumFractionDigits: 0 })
  }

  return { buildMessage, sendOrder, getWhatsAppUrl, formatPrice }
}
