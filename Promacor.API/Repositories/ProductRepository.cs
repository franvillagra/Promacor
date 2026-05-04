using Promacor.API.Models;

namespace Promacor.API.Repositories;

// In-memory seed data. Replace with EF Core / DbContext for production.
public class ProductRepository : IProductRepository
{
    private static readonly List<Category> _categories =
    [
        new() { Id = "riego",        Nombre = "Sistemas de Riego",  Descripcion = "Aspersores, goteros y accesorios",        Icono = "💧" },
        new() { Id = "ferreteria",   Nombre = "Ferretería",          Descripcion = "Herramientas y materiales",               Icono = "🔧" },
        new() { Id = "viveros",      Nombre = "Viveros",             Descripcion = "Sustratos, macetas y cultivo",            Icono = "🌱" },
        new() { Id = "media-sombra", Nombre = "Media Sombra",        Descripcion = "Mallas de sombreo para cultivos",         Icono = "🌿" },
        new() { Id = "mangueras",    Nombre = "Mangueras",           Descripcion = "Mangueras flexibles y reforzadas",        Icono = "🚿" },
        new() { Id = "jardineria",   Nombre = "Jardinería",          Descripcion = "Elementos para jardines y espacios verdes", Icono = "🌻" },
    ];

    private static readonly List<Product> _products =
    [
        new() { Id = 1,  Nombre = "Aspersor Rotativo 360°",         Categoria = "riego",        Precio = 2850,  Descripcion = "Cobertura 8m de diámetro. Conexión 1/2\".",               Imagen = "https://picsum.photos/seed/aspersor/400/300",   Stock = true  },
        new() { Id = 2,  Nombre = "Gotero Autocompensado",           Categoria = "riego",        Precio = 450,   Descripcion = "2L/h constante. Pack x10.",                               Imagen = "https://picsum.photos/seed/gotero/400/300",     Stock = true  },
        new() { Id = 3,  Nombre = "Temporizador de Riego Digital",   Categoria = "riego",        Precio = 8500,  Descripcion = "6 ciclos diarios. Pantalla LCD. Conexión 3/4\".",          Imagen = "https://picsum.photos/seed/temporizador/400/300", Stock = true  },
        new() { Id = 4,  Nombre = "Filtro de Malla 3/4\"",           Categoria = "riego",        Precio = 1200,  Descripcion = "Malla 120 mesh. Cuerpo ABS.",                             Imagen = "https://picsum.photos/seed/filtro/400/300",     Stock = true  },
        new() { Id = 5,  Nombre = "Pala de Punta Fibra de Vidrio",   Categoria = "ferreteria",   Precio = 4200,  Descripcion = "Mango 1.2m. Hoja de acero templado.",                     Imagen = "https://picsum.photos/seed/pala/400/300",       Stock = true  },
        new() { Id = 6,  Nombre = "Rastrillo 16 Dientes",            Categoria = "ferreteria",   Precio = 3100,  Descripcion = "Acero galvanizado. Mango madera 1.4m.",                   Imagen = "https://picsum.photos/seed/rastrillo/400/300",  Stock = true  },
        new() { Id = 7,  Nombre = "Guante de Trabajo Reforzado",     Categoria = "ferreteria",   Precio = 950,   Descripcion = "Palma cuero. Alta resistencia a la abrasión.",            Imagen = "https://picsum.photos/seed/guante/400/300",     Stock = true  },
        new() { Id = 8,  Nombre = "Cinta Métrica Profesional 5m",    Categoria = "ferreteria",   Precio = 1850,  Descripcion = "Acero con freno y gancho magnético.",                     Imagen = "https://picsum.photos/seed/cinta/400/300",      Stock = false },
        new() { Id = 9,  Nombre = "Sustrato Universal 20L",          Categoria = "viveros",      Precio = 2400,  Descripcion = "Perlita y turba. pH balanceado.",                         Imagen = "https://picsum.photos/seed/sustrato/400/300",   Stock = true  },
        new() { Id = 10, Nombre = "Maceta Plástica Negra 25cm",      Categoria = "viveros",      Precio = 380,   Descripcion = "Polietileno UV. Pack x10.",                               Imagen = "https://picsum.photos/seed/maceta/400/300",     Stock = true  },
        new() { Id = 11, Nombre = "Bandeja Almácigo 128 Celdas",     Categoria = "viveros",      Precio = 1650,  Descripcion = "Plástico rígido reutilizable. 54x28cm.",                  Imagen = "https://picsum.photos/seed/bandeja/400/300",    Stock = true  },
        new() { Id = 12, Nombre = "Media Sombra 35% – 2×10m",        Categoria = "media-sombra", Precio = 3800,  Descripcion = "Polietileno HDPE UV. Bordes con ojales.",                 Imagen = "https://picsum.photos/seed/sombra35/400/300",   Stock = true  },
        new() { Id = 13, Nombre = "Media Sombra 50% – 4×5m",         Categoria = "media-sombra", Precio = 5200,  Descripcion = "Reducción 50%. Color verde.",                             Imagen = "https://picsum.photos/seed/sombra50/400/300",   Stock = true  },
        new() { Id = 14, Nombre = "Media Sombra 70% – 2×10m",        Categoria = "media-sombra", Precio = 4100,  Descripcion = "Alta protección solar.",                                  Imagen = "https://picsum.photos/seed/sombra70/400/300",   Stock = true  },
        new() { Id = 15, Nombre = "Manguera Flexible 25m 3/4\"",     Categoria = "mangueras",    Precio = 4500,  Descripcion = "PVC alta presión. Con accesorios.",                       Imagen = "https://picsum.photos/seed/manguera25/400/300", Stock = true  },
        new() { Id = 16, Nombre = "Manguera Reforzada 50m 1\"",      Categoria = "mangueras",    Precio = 8900,  Descripcion = "Triple capa. Conectores de latón.",                       Imagen = "https://picsum.photos/seed/manguera50/400/300", Stock = true  },
        new() { Id = 17, Nombre = "Tijera de Poda Profesional",      Categoria = "jardineria",   Precio = 2200,  Descripcion = "Acero SK5. Mango ergonómico con funda.",                  Imagen = "https://picsum.photos/seed/tijera/400/300",     Stock = true  },
        new() { Id = 18, Nombre = "Fertilizante Granulado 5kg",      Categoria = "jardineria",   Precio = 3300,  Descripcion = "NPK 15-15-15. Liberación lenta.",                         Imagen = "https://picsum.photos/seed/fertilizante/400/300", Stock = true  },
    ];

    public Task<IEnumerable<Product>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Product>>(_products);

    public Task<Product?> GetByIdAsync(int id) =>
        Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task<IEnumerable<Product>> GetByCategoryAsync(string categoria) =>
        Task.FromResult(_products.Where(p => p.Categoria == categoria));

    public Task<IEnumerable<Category>> GetCategoriesAsync() =>
        Task.FromResult<IEnumerable<Category>>(_categories);
}
