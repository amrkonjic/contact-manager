using ContactManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<PhoneNumber> PhoneNumbers => Set<PhoneNumber>();
    public DbSet<Email> Emails => Set<Email>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ContactTag> ContactTags => Set<ContactTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Contact 
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Street).HasMaxLength(200);
            entity.Property(c => c.City).HasMaxLength(100);
            entity.Property(c => c.PostalCode).HasMaxLength(20);
            entity.Property(c => c.Country).HasMaxLength(100);
            entity.Property(c => c.Description).HasMaxLength(1000);
        });

        // Contact -> PhoneNumber (1:N)
        modelBuilder.Entity<PhoneNumber>(entity =>
        {
            entity.Property(p => p.Type).IsRequired().HasMaxLength(30);
            entity.Property(p => p.Value).IsRequired().HasMaxLength(30);

            entity.HasOne(phone => phone.Contact)
                .WithMany(contact => contact.PhoneNumbers)
                .HasForeignKey(phone => phone.ContactId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Contact -> Email (1:N)
        modelBuilder.Entity<Email>(entity =>
        {
            entity.Property(e => e.Type).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(150);

            entity.HasOne(email => email.Contact)
                .WithMany(contact => contact.Emails)
                .HasForeignKey(email => email.ContactId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Tag
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(t => t.Name).IsUnique();
        });

        // Contact <-> Tag (N:M) through ContactTag
        modelBuilder.Entity<ContactTag>(entity =>
        {
            entity.HasKey(contactTag => new
            {
                contactTag.ContactId,
                contactTag.TagId
            });

            entity.HasOne(contactTag => contactTag.Contact)
                .WithMany(contact => contact.ContactTags)
                .HasForeignKey(contactTag => contactTag.ContactId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(contactTag => contactTag.Tag)
                .WithMany(tag => tag.ContactTags)
                .HasForeignKey(contactTag => contactTag.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}