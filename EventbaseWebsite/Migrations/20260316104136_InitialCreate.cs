using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventbaseWebsite.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    VenueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.VenueId);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    EventId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VenueId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.EventId);
                    table.ForeignKey(
                        name: "FK_Events_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "VenueId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    VenueId = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "VenueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Venues",
                columns: new[] { "VenueId", "Capacity", "ImageUrl", "Location", "VenueName" },
                values: new object[,]
                {
                    { 1, 350, "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "V&A Waterfront, Cape Town, 8001", "The Table Bay Hotel" },
                    { 2, 200, "https://images.unsplash.com/photo-1566073771259-6a8506099945?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "West Quay Road, V&A Waterfront, Cape Town, 8001", "Cape Grace Hotel" },
                    { 3, 400, "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "Dock Road, V&A Waterfront, Cape Town, 8001", "One&Only Cape Town" },
                    { 4, 180, "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "Victoria Road, Camps Bay, Cape Town, 8005", "The Twelve Apostles Hotel" },
                    { 5, 300, "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "76 Orange Street, Gardens, Cape Town, 8001", "Mount Nelson Hotel" },
                    { 6, 220, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "Silo Square, V&A Waterfront, Cape Town, 8001", "The Silo Hotel" },
                    { 7, 120, "https://images.unsplash.com/photo-1519449556851-5720b33024e7?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "180 Kloof Road, Bantry Bay, Cape Town, 8005", "Ellerman House" },
                    { 8, 280, "https://images.unsplash.com/photo-1505843513577-22bb7d21e455?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80", "69 Victoria Road, Camps Bay, Cape Town, 8005", "The Bay Hotel" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Description", "EventDate", "EventName", "VenueId" },
                values: new object[,]
                {
                    { 1, "Premier wedding exhibition at the V&A Waterfront", new DateTime(2024, 9, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Cape Town Wedding Expo", 1 },
                    { 2, "Annual business conference with industry leaders", new DateTime(2024, 7, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), "Business Leadership Summit", 3 },
                    { 3, "Elegant evening fundraiser overlooking the ocean", new DateTime(2024, 8, 5, 19, 0, 0, 0, DateTimeKind.Unspecified), "Camps Bay Summer Gala", 8 },
                    { 4, "Premium wine tasting experience", new DateTime(2024, 10, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), "Wine Tasting Evening", 5 },
                    { 5, "Annual business excellence awards ceremony", new DateTime(2024, 11, 15, 18, 30, 0, 0, DateTimeKind.Unspecified), "Cape Chamber Awards", 1 },
                    { 6, "Spectacular NYE celebration at the Silo", new DateTime(2024, 12, 31, 20, 0, 0, 0, DateTimeKind.Unspecified), "New Year's Eve Gala", 6 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "BookingDate", "EventId", "VenueId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3 },
                    { 3, new DateTime(2024, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 8 },
                    { 4, new DateTime(2024, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 5 },
                    { 5, new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1 },
                    { 6, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EventId",
                table: "Bookings",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Unique_Venue_Booking",
                table: "Bookings",
                columns: new[] { "VenueId", "BookingDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Event_Date",
                table: "Events",
                column: "EventDate");

            migrationBuilder.CreateIndex(
                name: "IX_Events_VenueId",
                table: "Events",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_Venue_Name",
                table: "Venues",
                column: "VenueName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Venues");
        }
    }
}
