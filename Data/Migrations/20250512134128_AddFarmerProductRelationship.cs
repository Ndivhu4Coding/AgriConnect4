using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnect4.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFarmerProductRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FarmerId",
                table: "AgriConnect4",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Farmer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Farmer", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgriConnect4_FarmerId",
                table: "AgriConnect4",
                column: "FarmerId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgriConnect4_Farmer_FarmerId",
                table: "AgriConnect4",
                column: "FarmerId",
                principalTable: "Farmer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgriConnect4_Farmer_FarmerId",
                table: "AgriConnect4");

            migrationBuilder.DropTable(
                name: "Farmer");

            migrationBuilder.DropIndex(
                name: "IX_AgriConnect4_FarmerId",
                table: "AgriConnect4");

            migrationBuilder.DropColumn(
                name: "FarmerId",
                table: "AgriConnect4");
        }
    }
}
