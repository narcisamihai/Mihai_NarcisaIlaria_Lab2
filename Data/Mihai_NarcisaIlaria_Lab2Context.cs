using Microsoft.EntityFrameworkCore;
using Mihai_NarcisaIlaria_Lab2.Models;

namespace Mihai_NarcisaIlaria_Lab2.Data
{
    public class Mihai_NarcisaIlaria_Lab2Context : DbContext
    {
        public Mihai_NarcisaIlaria_Lab2Context(DbContextOptions<Mihai_NarcisaIlaria_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; } = default!;
        public DbSet<Publisher> Publishers { get; set; } = default!;
        public DbSet<Author> Authors { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<Publisher>().ToTable("Publishers");
            modelBuilder.Entity<Author>().ToTable("Authors");

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany()
                .HasForeignKey(b => b.AuthorID);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Publisher)
                .WithMany()
                .HasForeignKey(b => b.PublisherID);
        }
    }
}
