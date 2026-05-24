using Microsoft.EntityFrameworkCore;
using proyectoef.Models;

namespace proyectoef;

public class TareasContext: DbContext{
    public DbSet<Categoria> Categorias{get;set;}
    public DbSet<Tarea> Tareas{get;set;}
    public TareasContext(DbContextOptions<TareasContext> options): base(options){}
    protected override void OnModelCreating(ModelBuilder modelbuilder)
    {
        List<Categoria> categoriasInit = new List<Categoria>();
        categoriasInit.Add(new Categoria(){CategoriaId = Guid.Parse("56d26813-7175-476b-b885-5a821c513d4f"), Nombre = "Actividades Pendientes", Peso = 20});
        categoriasInit.Add(new Categoria(){CategoriaId = Guid.Parse("56d26813-7175-476b-b885-5a821c513d42"), Nombre = "Actividades Personales", Peso = 50});
        ;
        modelbuilder.Entity<Categoria>(categoria =>
        {
            categoria.ToTable( "Categoria");
            categoria.HasKey( p=> p.CategoriaId);
            categoria.Property(p=> p.Nombre).IsRequired().HasMaxLength(150);
            categoria.Property(p=> p.Descripcion).IsRequired(false);
            categoria.Property(p=> p.Peso);
            categoria.HasData(categoriasInit);
        });
        List<Tarea> tareasInit= new List<Tarea>();
        tareasInit.Add(new Tarea(){TareaId = Guid.Parse("56d26813-7175-476b-b885-5a821c513d40"), CategoriaId = Guid.Parse("56d26813-7175-476b-b885-5a821c513d4f"), Titulo = "Revisar pago de servicios publicos", PrioridadTarea = Prioridad.Media, FechaCreacion = DateTime.Now});
        tareasInit.Add(new Tarea(){TareaId = Guid.Parse("56d26813-7175-476b-b885-5a821c513d11"), CategoriaId = Guid.Parse("56d26813-7175-476b-b885-5a821c513d42"), Titulo = "Comprar víveres", PrioridadTarea = Prioridad.Baja, FechaCreacion = DateTime.Now});
        modelbuilder.Entity<Tarea>(tarea =>
        {
            tarea.ToTable( "Tarea");
            tarea.HasKey( p=> p.TareaId);
            tarea.Property(p=> p.Titulo).IsRequired().HasMaxLength(200);
            tarea.Property(p=> p.Descripcion).HasMaxLength(500).IsRequired(false);
            tarea.Property(p=> p.PrioridadTarea).IsRequired();
            tarea.HasOne(p=> p.Categoria).WithMany(p=> p.Tareas).HasForeignKey(p=> p.CategoriaId);
            tarea.Property(p=> p.FechaCreacion);
            tarea.Ignore(p=> p.Resumen);
            tarea.HasData(tareasInit);
        });
    }
}   
           