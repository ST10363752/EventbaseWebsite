using Microsoft.EntityFrameworkCore;
using EventbaseWebsite.Models;

namespace EventbaseWebsite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===========================================
            // CONFIGURATIONS
            // ===========================================

            // Configure Venue
            modelBuilder.Entity<Venue>(entity =>
            {
                entity.HasKey(e => e.VenueId);
                entity.Property(e => e.VenueName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Location).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Capacity).IsRequired();
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                entity.HasIndex(e => e.VenueName).HasDatabaseName("IX_Venue_Name");
            });

            // Configure Event
            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.EventId);
                entity.Property(e => e.EventName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EventDate).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasIndex(e => e.EventDate).HasDatabaseName("IX_Event_Date");

                entity.HasOne(e => e.Venue)
                    .WithMany(v => v.Events)
                    .HasForeignKey(e => e.VenueId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Booking
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(e => e.BookingId);
                entity.Property(e => e.BookingDate).IsRequired();

                // Prevent double booking
                entity.HasIndex(e => new { e.VenueId, e.BookingDate })
                    .IsUnique()
                    .HasDatabaseName("IX_Unique_Venue_Booking");

                entity.HasOne(b => b.Event)
                    .WithMany(e => e.Bookings)
                    .HasForeignKey(b => b.EventId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Venue)
                    .WithMany(v => v.Bookings)
                    .HasForeignKey(b => b.VenueId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===========================================
            // SEED DATA - CAPE TOWN VENUES (100% WORKING IMAGES)
            // ===========================================

            // Seed Venues - All from Cape Town with GUARANTEED working images
            modelBuilder.Entity<Venue>().HasData(
                new Venue
                {
                    VenueId = 1,
                    VenueName = "The Table Bay Hotel",
                    Location = "V&A Waterfront, Cape Town, 8001",
                    Capacity = 350,
                    ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 2,
                    VenueName = "Cape Grace Hotel",
                    Location = "West Quay Road, V&A Waterfront, Cape Town, 8001",
                    Capacity = 200,
                    ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 3,
                    VenueName = "One&Only Cape Town",
                    Location = "Dock Road, V&A Waterfront, Cape Town, 8001",
                    Capacity = 400,
                    ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 4,
                    VenueName = "The Twelve Apostles Hotel",
                    Location = "Victoria Road, Camps Bay, Cape Town, 8005",
                    Capacity = 180,
                    ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 5,
                    VenueName = "Mount Nelson Hotel",
                    Location = "76 Orange Street, Gardens, Cape Town, 8001",
                    Capacity = 300,
                    ImageUrl = "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 6,
                    VenueName = "The Silo Hotel",
                    Location = "Silo Square, V&A Waterfront, Cape Town, 8001",
                    Capacity = 220,
                    ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 7,
                    VenueName = "Ellerman House",
                    Location = "180 Kloof Road, Bantry Bay, Cape Town, 8005",
                    Capacity = 120,
                    ImageUrl = "https://images.unsplash.com/photo-1519449556851-5720b33024e7?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                },
                new Venue
                {
                    VenueId = 8,
                    VenueName = "The Bay Hotel",
                    Location = "69 Victoria Road, Camps Bay, Cape Town, 8005",
                    Capacity = 280,
                    ImageUrl = "https://images.unsplash.com/photo-1505843513577-22bb7d21e455?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80"
                }
            );

            // Seed Events - Using Cape Town venues
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    EventName = "Cape Town Wedding Expo",
                    EventDate = new DateTime(2024, 9, 15, 10, 0, 0),
                    Description = "Premier wedding exhibition at the V&A Waterfront",
                    VenueId = 1
                },
                new Event
                {
                    EventId = 2,
                    EventName = "Business Leadership Summit",
                    EventDate = new DateTime(2024, 7, 20, 9, 0, 0),
                    Description = "Annual business conference with industry leaders",
                    VenueId = 3
                },
                new Event
                {
                    EventId = 3,
                    EventName = "Camps Bay Summer Gala",
                    EventDate = new DateTime(2024, 8, 5, 19, 0, 0),
                    Description = "Elegant evening fundraiser overlooking the ocean",
                    VenueId = 8
                },
                new Event
                {
                    EventId = 4,
                    EventName = "Wine Tasting Evening",
                    EventDate = new DateTime(2024, 10, 10, 18, 0, 0),
                    Description = "Premium wine tasting experience",
                    VenueId = 5
                },
                new Event
                {
                    EventId = 5,
                    EventName = "Cape Chamber Awards",
                    EventDate = new DateTime(2024, 11, 15, 18, 30, 0),
                    Description = "Annual business excellence awards ceremony",
                    VenueId = 1
                },
                new Event
                {
                    EventId = 6,
                    EventName = "New Year's Eve Gala",
                    EventDate = new DateTime(2024, 12, 31, 20, 0, 0),
                    Description = "Spectacular NYE celebration at the Silo",
                    VenueId = 6
                }
            );

            // Seed Bookings
            modelBuilder.Entity<Booking>().HasData(
                new Booking { BookingId = 1, EventId = 1, VenueId = 1, BookingDate = new DateTime(2024, 9, 15) },
                new Booking { BookingId = 2, EventId = 2, VenueId = 3, BookingDate = new DateTime(2024, 7, 20) },
                new Booking { BookingId = 3, EventId = 3, VenueId = 8, BookingDate = new DateTime(2024, 8, 5) },
                new Booking { BookingId = 4, EventId = 4, VenueId = 5, BookingDate = new DateTime(2024, 10, 10) },
                new Booking { BookingId = 5, EventId = 5, VenueId = 1, BookingDate = new DateTime(2024, 11, 15) },
                new Booking { BookingId = 6, EventId = 6, VenueId = 6, BookingDate = new DateTime(2024, 12, 31) }
            );
        }
    }
}