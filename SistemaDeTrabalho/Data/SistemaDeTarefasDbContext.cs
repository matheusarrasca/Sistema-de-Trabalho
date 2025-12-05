using Microsoft.EntityFrameworkCore;
using SistemaDeTarefas.Data.Map;
using SistemaDeTrabalho.Models;

namespace SistemaDeTrabalho.Data
{
    public class SistemaDeTarefasDbContext : DbContext
    {   //1- É um construtor da classe SistemaDeTarefasDbContext.

        //2- Ele recebe como parâmetro um objeto do tipo: DbContextOptions<...>, não é uma lista,
        //Isso é um objeto de configuração para o Entity Framework Core — ele contém informações sobre como configurar o DbContext(exemplo: string de conexão, provedor de banco de dados etc.).
        //3- A parte : base(options) significa que este parâmetro está sendo passado para o construtor da classe base, que é a classe DbContext.
        public SistemaDeTarefasDbContext(DbContextOptions<SistemaDeTarefasDbContext> options
            ) : base(options)
        {
        }
        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<TarefaModel> Tarefas { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new TarefaMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
