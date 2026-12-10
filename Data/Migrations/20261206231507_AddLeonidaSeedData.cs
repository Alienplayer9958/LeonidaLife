using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LeonidaLife.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeonidaSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "LeonidaActivities",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryID", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Coastal destinations, beaches, and waterfront areas.", "Beaches" },
                    { 2, "Residential areas and distinctive communities throughout Leonida.", "Neighborhoods" },
                    { 3, "Recognizable landmarks and notable destinations.", "Landmarks" },
                    { 4, "Parks, wetlands, lakes, and natural scenery.", "Nature" },
                    { 5, "Ports, roads, bridges, and transportation destinations.", "Transportation" },
                    { 6, "Shopping districts, markets, and entertainment destinations.", "Shopping and Entertainment" },
                    { 7, "Major regions and destinations across the state of Leonida.", "Regions" }
                });

            migrationBuilder.InsertData(
                table: "Weapons",
                columns: new[] { "WeaponID", "AccuracyRating", "DamageRating", "Description", "FireRateRating", "ImageUrl", "Name", "WeaponType" },
                values: new object[,]
                {
                    { 1, 70, 45, "A standard handgun entry in the Leonida weapon catalog.", 55, "/images/pistolAndMag.jpg", "Pistol", "Handgun" },
                    { 2, 65, 50, "A handgun catalog entry featuring a magazine-fed design.", 60, "/images/pistolWithBullets.jpg", "Magazine-Fed Pistol", "Handgun" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "LocationID", "CategoryID", "Description", "ImageUrl", "Name", "Region" },
                values: new object[,]
                {
                    { 1, 7, "The major metropolitan destination at the heart of Leonida. Vice City is known for its beaches, neighborhoods, nightlife, and busy waterfront.", "/images/citySkylineFromWater.jpg", "Vice City", "Vice-Dale County" },
                    { 2, 1, "A coastal destination known for its bright white sands, pastel architecture, and beachfront atmosphere.", "/images/skyPicture.jpg", "Ocean Beach", "Vice City" },
                    { 3, 2, "A lively Vice City neighborhood known for its local businesses, bakeries, and distinctive community atmosphere.", null, "Little Cuba", "Vice City" },
                    { 4, 1, "A named Vice City destination associated with the city's coastal environment.", "/images/beachChairs.jpg", "Washington Beach", "Vice City" },
                    { 5, 5, "Vice City's port area, associated with cruise ships and maritime activity.", "/images/citySkylineFromWater.jpg", "VC Port", "Vice City" },
                    { 6, 7, "A tropical island region known for its relaxed atmosphere, coastal communities, and surrounding waters.", "/images/carOnBridge.jpg", "Leonida Keys", "Leonida" },
                    { 7, 7, "A region of Leonida characterized by wetlands and natural waterways.", "/images/skyPicture.jpg", "Grassrivers", "Leonida" },
                    { 8, 7, "A coastal destination in Leonida with its own local character and attractions.", null, "Port Gellhorn", "Leonida" },
                    { 9, 7, "An inland Leonida destination associated with industry and the surrounding countryside.", null, "Ambrosia", "Leonida" },
                    { 10, 4, "A natural destination in northern Leonida featuring mountainous scenery and outdoor exploration.", "/images/skyPicture.jpg", "Mount Kalaga National Park", "Leonida" },
                    { 11, 4, "A named Leonida destination associated with the state's inland waterways and surrounding scenery.", "/images/citySkylineFromWater.jpg", "Lake Leonida", "Leonida" },
                    { 12, 6, "A Vice City flea market known for its colorful stalls and bootleg merchandise.", "/images/publicRestroomNearShops.jpg", "Tisha-Wocka Flea Market", "Vice City" }
                });

            migrationBuilder.InsertData(
                table: "LeonidaActivities",
                columns: new[] { "ActivityID", "Description", "Difficulty", "ImageUrl", "LocationID", "Name" },
                values: new object[,]
                {
                    { 1, "Explore the beach area and take in one of its recognizable coastal landmarks.", "Easy", "/images/viceBeachSign.jpg", 2, "Visit the Vice Beach Sign" },
                    { 2, "Spend some time enjoying the coastline and beachfront atmosphere.", "Easy", "/images/beachChairs.jpg", 2, "Relax at the Beach" },
                    { 3, "Walk through the local shopping area and discover its businesses and surroundings.", "Easy", "/images/publicRestroomNearShops.jpg", 12, "Explore the Shopping District" },
                    { 4, "Explore the city after dark and enjoy its nighttime atmosphere.", "Moderate", "/images/carAtNight.jpg", 1, "Take a Night Drive" },
                    { 5, "Enjoy a drive through Leonida's roads and surrounding scenery.", "Easy", "/images/twoCarsDriving.jpg", 6, "Take a Scenic Drive" },
                    { 6, "Explore the area and photograph interesting scenery, landmarks, and city views.", "Easy", "/images/camera.jpg", 1, "Capture the Sights" },
                    { 7, "Take a scenic trip across one of Leonida's bridges and enjoy the surrounding views.", "Moderate", "/images/carOnBridge.jpg", 6, "Drive Across the Bridge" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LeonidaActivities",
                keyColumn: "ActivityID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "WeaponID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "WeaponID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "LeonidaActivities");
        }
    }
}
