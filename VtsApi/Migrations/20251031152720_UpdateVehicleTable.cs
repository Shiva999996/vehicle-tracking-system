using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VtsApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVehicleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Make",
                table: "Vehicles");

            migrationBuilder.AddColumn<string>(
                name: "MakeOfVehicle",
                table: "Vehicles",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MakeOfVehicle",
                table: "Vehicles");

            migrationBuilder.AddColumn<string>(
                name: "Make",
                table: "Vehicles",
                type: "TEXT",
                nullable: true);
        }
    }
}
