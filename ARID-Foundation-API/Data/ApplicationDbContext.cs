// ARID_Foundation_API.Data/ApplicationDbContext.cs
using ARID.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ARID_Foundation_API.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Section> Sections { get; set; }
        public DbSet<SectionContent> SectionContents { get; set; }
        public DbSet<Language> Languages { get; set; } // تمت الإضافة

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تكوين Section
            modelBuilder.Entity<Section>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Indx)
                    .HasDefaultValue(0);

                entity.Property(e => e.IsMenu)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsHomePage)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsFooter) // تمت الإضافة
                    .HasDefaultValue(false);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.LanguageId)
                    .IsRequired(false);
                // العلاقة مع Language
                entity.HasOne(s => s.Language)
                      .WithMany(l => l.Sections)
                      .HasForeignKey(s => s.LanguageId)
                      .OnDelete(DeleteBehavior.SetNull); // أو Restrict حسب احتياجاتك
            });

            // تكوين SectionContent
            modelBuilder.Entity<SectionContent>(entity =>
            {
                entity.Property(e => e.Subject)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Order)
                    .HasDefaultValue(0);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt) // تمت الإضافة
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt) // تمت الإضافة
                    .HasDefaultValueSql("GETUTCDATE()");

                // العلاقة مع Section
                entity.HasOne(sc => sc.Section)
                      .WithMany(s => s.Contents)
                      .HasForeignKey(sc => sc.SectionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // العلاقة مع Language
                entity.HasOne(sc => sc.Language)
                      .WithMany(l => l.SectionContents)
                      .HasForeignKey(sc => sc.LanguageId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // تكوين Language
            modelBuilder.Entity<Language>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.IsDefault)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);
            });

            // بيانات أولية للغات
            modelBuilder.Entity<Language>().HasData(
                new Language { Id = 1, Name = "English", Code = "en", IsDefault = true, IsActive = true },
                new Language { Id = 2, Name = "Arabic", Code = "ar", IsDefault = false, IsActive = true }
            );
        }
    }
}