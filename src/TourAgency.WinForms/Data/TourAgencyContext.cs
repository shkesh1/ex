using Microsoft.EntityFrameworkCore;
using TourAgency.WinForms.Models;

namespace TourAgency.WinForms.Data;

public sealed class TourAgencyContext : DbContext
{
    private readonly string? _connectionString;

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<BookingRequest> BookingRequests => Set<BookingRequest>();

    public TourAgencyContext(DbContextOptions<TourAgencyContext> options)
        : base(options)
    {
    }

    public TourAgencyContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Не задана строка подключения к базе данных.");
            }

            optionsBuilder.UseSqlServer(_connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Countries");
            entity.HasKey(x => x.CountryId);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Organizer>(entity =>
        {
            entity.ToTable("Organizers");
            entity.HasKey(x => x.OrganizerId);
            entity.Property(x => x.Name).HasMaxLength(180).IsRequired();
            entity.Property(x => x.ContactPhone).HasMaxLength(30);
            entity.Property(x => x.ContactEmail).HasMaxLength(120);
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.ToTable("Managers");
            entity.HasKey(x => x.ManagerId);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Email).HasMaxLength(120);
        });

        modelBuilder.Entity<Tour>(entity =>
        {
            entity.ToTable("Tours");
            entity.HasKey(x => x.TourId);
            entity.Property(x => x.TourName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Capacity).IsRequired();

            entity.HasOne(x => x.Country)
                .WithMany(x => x.Tours)
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Organizer)
                .WithMany(x => x.Tours)
                .HasForeignKey(x => x.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Manager)
                .WithMany(x => x.Tours)
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(x => x.ClientId);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Age).IsRequired();
            entity.Property(x => x.PassportNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.InternationalPassportNumber).HasMaxLength(30);
        });

        modelBuilder.Entity<BookingRequest>(entity =>
        {
            entity.ToTable("BookingRequests");
            entity.HasKey(x => x.BookingRequestId);
            entity.Property(x => x.Status).HasMaxLength(20).IsRequired();
            entity.Property(x => x.OrganizerComment).HasMaxLength(500);

            entity.HasOne(x => x.Tour)
                .WithMany(x => x.BookingRequests)
                .HasForeignKey(x => x.TourId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Client)
                .WithMany(x => x.BookingRequests)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public async Task SeedReferenceDataAsync(CancellationToken cancellationToken = default)
    {
        if (await Tours.AnyAsync(cancellationToken))
        {
            return;
        }

        var manager = new Manager
        {
            FullName = "Иванов Иван Сергеевич",
            Phone = "+7 (900) 100-10-10",
            Email = "ivanov@travel.local"
        };

        var organizer = new Organizer
        {
            Name = "МирПутешествий",
            ContactPhone = "+7 (901) 222-33-44",
            ContactEmail = "support@worldtravel.local"
        };

        var russia = new Country { Name = "Россия", IsForeign = false };
        var turkey = new Country { Name = "Турция", IsForeign = true };

        Managers.Add(manager);
        Organizers.Add(organizer);
        Countries.AddRange(russia, turkey);
        await SaveChangesAsync(cancellationToken);

        var tours = new[]
        {
            new Tour
            {
                TourName = "Золотое кольцо",
                CountryId = russia.CountryId,
                OrganizerId = organizer.OrganizerId,
                ManagerId = manager.ManagerId,
                StartDate = DateTime.Today.AddDays(20),
                Capacity = 25
            },
            new Tour
            {
                TourName = "Анталия Week",
                CountryId = turkey.CountryId,
                OrganizerId = organizer.OrganizerId,
                ManagerId = manager.ManagerId,
                StartDate = DateTime.Today.AddDays(30),
                Capacity = 15
            }
        };

        Tours.AddRange(tours);
        await SaveChangesAsync(cancellationToken);
    }
}
