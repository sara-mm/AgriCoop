using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriCoop.Migrations
{
    /// <inheritdoc />
    public partial class AddFarmDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Farms_AspNetUsers_ApplicationUserId",
                table: "Farms");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserId",
                table: "Farms",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Farms_ApplicationUserId",
                table: "Farms",
                newName: "IX_Farms_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Farms",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<string>(
                name: "GoogleMapsLink",
                table: "Farms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IrrigationMethod",
                table: "Farms",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MainCrops",
                table: "Farms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                table: "Farms",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Farms_AspNetUsers_UserId",
                table: "Farms",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Farms_AspNetUsers_UserId",
                table: "Farms");

            migrationBuilder.DropColumn(
                name: "GoogleMapsLink",
                table: "Farms");

            migrationBuilder.DropColumn(
                name: "IrrigationMethod",
                table: "Farms");

            migrationBuilder.DropColumn(
                name: "MainCrops",
                table: "Farms");

            migrationBuilder.DropColumn(
                name: "Region",
                table: "Farms");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Farms",
                newName: "ApplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Farms_UserId",
                table: "Farms",
                newName: "IX_Farms_ApplicationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Farms",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_Farms_AspNetUsers_ApplicationUserId",
                table: "Farms",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
