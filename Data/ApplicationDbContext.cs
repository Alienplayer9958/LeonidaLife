
using LeonidaLife.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LeonidaLife.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<LeonidaActivity> LeonidaActivities { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Weapon> Weapons { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Relationships

            builder.Entity<Location>()
                .HasOne(l => l.Category)
                .WithMany(c => c.Locations)
                .HasForeignKey(l => l.CategoryID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<LeonidaActivity>()
                .HasOne(a => a.Location)
                .WithMany(l => l.Activities)
                .HasForeignKey(a => a.LocationID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Favorite>()
                .HasOne(f => f.Location)
                .WithMany(l => l.Favorites)
                .HasForeignKey(f => f.LocationID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Favorite>()
                .HasIndex(f => new { f.UserID, f.LocationID })
                .IsUnique();

            // CATEGORY SEED DATA

            builder.Entity<Category>().HasData(
                new Category { CategoryID = 1, Name = "Beaches", Description = "Coastal destinations, beaches, and waterfront areas." },
                new Category { CategoryID = 2, Name = "Neighborhoods", Description = "Residential areas and distinctive communities throughout Leonida." },
                new Category { CategoryID = 3, Name = "Landmarks", Description = "Recognizable landmarks and notable destinations." },
                new Category { CategoryID = 4, Name = "Nature", Description = "Parks, wetlands, lakes, and natural scenery." },
                new Category { CategoryID = 5, Name = "Transportation", Description = "Ports, roads, bridges, and transportation destinations." },
                new Category { CategoryID = 6, Name = "Shopping and Entertainment", Description = "Shopping districts, markets, and entertainment destinations." },
                new Category { CategoryID = 7, Name = "Regions", Description = "Major regions and destinations across the state of Leonida." }
            );

            // LOCATION SEED DATA

            builder.Entity<Location>().HasData(
                new Location
                {
                    LocationID = 1,
                    Name = "Vice City",
                    Region = "Vice-Dale County",
                    Description = "The major metropolitan destination at the heart of Leonida. Vice City is known for its beaches, neighborhoods, nightlife, and busy waterfront.",
                    CategoryID = 7,
                    ImageUrl = "/images/citySkylineFromWater.jpg"
                },
                new Location
                {
                    LocationID = 2,
                    Name = "Ocean Beach",
                    Region = "Vice City",
                    Description = "A coastal destination known for its bright white sands, pastel architecture, and beachfront atmosphere.",
                    CategoryID = 1,
                    ImageUrl = "/images/skyPicture.jpg"
                },
                new Location
                {
                    LocationID = 3,
                    Name = "Little Cuba",
                    Region = "Vice City",
                    Description = "A lively Vice City neighborhood known for its local businesses, bakeries, and distinctive community atmosphere.",
                    CategoryID = 2,
                    ImageUrl = null
                },
                new Location
                {
                    LocationID = 4,
                    Name = "Washington Beach",
                    Region = "Vice City",
                    Description = "A named Vice City destination associated with the city's coastal environment.",
                    CategoryID = 1,
                    ImageUrl = "/images/beachChairs.jpg"
                },
                new Location
                {
                    LocationID = 5,
                    Name = "VC Port",
                    Region = "Vice City",
                    Description = "Vice City's port area, associated with cruise ships and maritime activity.",
                    CategoryID = 5,
                    ImageUrl = "/images/citySkylineFromWater.jpg"
                },
                new Location
                {
                    LocationID = 6,
                    Name = "Leonida Keys",
                    Region = "Leonida",
                    Description = "A tropical island region known for its relaxed atmosphere, coastal communities, and surrounding waters.",
                    CategoryID = 7,
                    ImageUrl = "/images/carOnBridge.jpg"
                },
                new Location
                {
                    LocationID = 7,
                    Name = "Grassrivers",
                    Region = "Leonida",
                    Description = "A region of Leonida characterized by wetlands and natural waterways.",
                    CategoryID = 7,
                    ImageUrl = "/images/skyPicture.jpg"
                },
                new Location
                {
                    LocationID = 8,
                    Name = "Port Gellhorn",
                    Region = "Leonida",
                    Description = "A coastal destination in Leonida with its own local character and attractions.",
                    CategoryID = 7,
                    ImageUrl = null
                },
                new Location
                {
                    LocationID = 9,
                    Name = "Ambrosia",
                    Region = "Leonida",
                    Description = "An inland Leonida destination associated with industry and the surrounding countryside.",
                    CategoryID = 7,
                    ImageUrl = null
                },
                new Location
                {
                    LocationID = 10,
                    Name = "Mount Kalaga National Park",
                    Region = "Leonida",
                    Description = "A natural destination in northern Leonida featuring mountainous scenery and outdoor exploration.",
                    CategoryID = 4,
                    ImageUrl = "/images/skyPicture.jpg"
                },
                new Location
                {
                    LocationID = 11,
                    Name = "Lake Leonida",
                    Region = "Leonida",
                    Description = "A named Leonida destination associated with the state's inland waterways and surrounding scenery.",
                    CategoryID = 4,
                    ImageUrl = "/images/citySkylineFromWater.jpg"
                },
                new Location
                {
                    LocationID = 12,
                    Name = "Tisha-Wocka Flea Market",
                    Region = "Vice City",
                    Description = "A Vice City flea market known for its colorful stalls and bootleg merchandise.",
                    CategoryID = 6,
                    ImageUrl = "/images/publicRestroomNearShops.jpg"
                }
            );

            // ACTIVITY SEED DATA

            builder.Entity<LeonidaActivity>().HasData(
                new LeonidaActivity
                {
                    ActivityID = 1,
                    Name = "Visit the Vice Beach Sign",
                    Description = "Explore the beach area and take in one of its recognizable coastal landmarks.",
                    Difficulty = "Easy",
                    LocationID = 2,
                    ImageUrl = "/images/viceBeachSign.jpg"
                },
                new LeonidaActivity
                {
                    ActivityID = 2,
                    Name = "Relax at the Beach",
                    Description = "Spend some time enjoying the coastline and beachfront atmosphere.",
                    Difficulty = "Easy",
                    LocationID = 2,
                    ImageUrl = "/images/beachChairs.jpg"
                },
                new LeonidaActivity
                {
                    ActivityID = 3,
                    Name = "Explore the Shopping District",
                    Description = "Walk through the local shopping area and discover its businesses and surroundings.",
                    Difficulty = "Easy",
                    LocationID = 12,
                    ImageUrl = "/images/publicRestroomNearShops.jpg"
                },
                new LeonidaActivity
                {
                    ActivityID = 4,
                    Name = "Take a Night Drive",
                    Description = "Explore the city after dark and enjoy its nighttime atmosphere.",
                    Difficulty = "Moderate",
                    LocationID = 1,
                    ImageUrl = "/images/carAtNight.jpg"
                },
                new LeonidaActivity
                {
                    ActivityID = 5,
                    Name = "Take a Scenic Drive",
                    Description = "Enjoy a drive through Leonida's roads and surrounding scenery.",
                    Difficulty = "Easy",
                    LocationID = 6,
                    ImageUrl = "/images/twoCarsDriving.jpg"
                },
                new LeonidaActivity
                {
                    ActivityID = 6,
                    Name = "Capture the Sights",
                    Description = "Explore the area and photograph interesting scenery, landmarks, and city views.",
                    Difficulty = "Easy",
                    LocationID = 1,
                    ImageUrl = "/images/camera.jpg"
                },
                new LeonidaActivity
                {
                    ActivityID = 7,
                    Name = "Drive Across the Bridge",
                    Description = "Take a scenic trip across one of Leonida's bridges and enjoy the surrounding views.",
                    Difficulty = "Moderate",
                    LocationID = 6,
                    ImageUrl = "/images/carOnBridge.jpg"
                }
            );

            // WEAPON SEED DATA

            builder.Entity<Weapon>().HasData(
                new Weapon
                {
                    WeaponID = 1,
                    Name = "Pistol",
                    WeaponType = "Handgun",
                    Description = "A standard handgun entry in the Leonida weapon catalog.",
                    ImageUrl = "/images/pistolAndMag.jpg",
                    DamageRating = 45,
                    AccuracyRating = 70,
                    FireRateRating = 55
                },
                new Weapon
                {
                    WeaponID = 2,
                    Name = "Magazine-Fed Pistol",
                    WeaponType = "Handgun",
                    Description = "A handgun catalog entry featuring a magazine-fed design.",
                    ImageUrl = "/images/pistolWithBullets.jpg",
                    DamageRating = 50,
                    AccuracyRating = 65,
                    FireRateRating = 60
                }
            );
        }
    }
}