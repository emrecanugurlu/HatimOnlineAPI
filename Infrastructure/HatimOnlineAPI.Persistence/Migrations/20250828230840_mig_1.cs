using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HatimOnlineAPI.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hatims",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hatims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Juzs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JuzNumber = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HatimId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Juzs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Juzs_Hatims_HatimId",
                        column: x => x.HatimId,
                        principalTable: "Hatims",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Juzs_HatimId",
                table: "Juzs",
                column: "HatimId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Juzs");

            migrationBuilder.DropTable(
                name: "Hatims");
        }
    }
}
