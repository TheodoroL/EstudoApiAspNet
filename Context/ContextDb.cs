using Microsoft.EntityFrameworkCore;
using EstudoApiAspNet.Models;

namespace EstudoApiAspNet.Context;

public class ContextDb : DbContext
{
    public ContextDb(DbContextOptions<ContextDb> options) : base(options)
    {

    }

    public DbSet<Contato> Contatos { get; set; }
}