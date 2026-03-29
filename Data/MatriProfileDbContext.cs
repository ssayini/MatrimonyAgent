using MatriProfileService.Entities;
using Microsoft.EntityFrameworkCore;  

namespace MatriProfileService.Data
    {
    public class MatriProfileDbContext:DbContext
        {
        public MatriProfileDbContext(DbContextOptions<MatriProfileDbContext> options):base(options)
            {
            }
        public DbSet<MatriAppUser> MatriUsers => Set<MatriAppUser>();
        public DbSet<MatriProfile> Profiles => Set<MatriProfile>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
            var e = modelBuilder.Entity<MatriProfile>();

            e.HasKey(x => x.Id);
             
            e.Property(x => x.FirstName).IsRequired();
            e.Property(x => x.LastName).IsRequired();

            e.HasIndex(x => new { x.FirstName, x.LastName,x.Age, x.Gender, x.Location });

           

            //modelBuilder.Entity<MatriAppUser>()
            //    .HasIndex(u => u.Email)
            //    .IsUnique(); // no duplicate users

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MatriProfile>();
            modelBuilder.Entity<MatriAppUser>()
                .HasIndex(u => u.Email) .IsUnique();

            }

        }
    }
