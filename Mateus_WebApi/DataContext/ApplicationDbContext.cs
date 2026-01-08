using Mateus_WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Mateus_WebApi.DataContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<AlunoModel> Alunos { get; set; }   
    }
}
