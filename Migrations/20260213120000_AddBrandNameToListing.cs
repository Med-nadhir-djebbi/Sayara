using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sayara.Migrations
{
    /// <inheritdoc />
    public partial class AddBrandNameToListing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BrandName",
                table: "Listings",
                type: "TEXT",
                nullable: true);

            // Backfill from legacy BrandId (1=Audi, 2=BMW, etc.)
            migrationBuilder.Sql(@"
                UPDATE Listings SET BrandName = CASE BrandId
                    WHEN 1 THEN 'Audi'
                    WHEN 2 THEN 'BMW'
                    WHEN 3 THEN 'Mercedes'
                    WHEN 4 THEN 'Porsche'
                    WHEN 5 THEN 'Volkswagen'
                    WHEN 6 THEN 'Toyota'
                    ELSE 'Unknown'
                END
                WHERE BrandName IS NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BrandName",
                table: "Listings");
        }
    }
}
