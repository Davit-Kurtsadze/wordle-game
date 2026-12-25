using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wordle.Domain.Entities;

namespace Wordle.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }

        public DbSet<Guess> Guesses { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Statistic> Statistics { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Game>()
                .Property(x => x.TargetWord)
                .HasMaxLength(5)
                .IsRequired();

            modelBuilder.Entity<Guess>()
                .Property(x => x.Word)
                .HasMaxLength(5)
                .IsRequired();
        }
    }
}