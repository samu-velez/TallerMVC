using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TipCalculator.Web.Migrations
{
    /// <inheritdoc />
    public partial class firstsquema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BillAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    PeopleCount = table.Column<int>(type: "int", nullable: false),
                    RoundTotal = table.Column<bool>(type: "bit", nullable: false),
                    TipAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalWithTip = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PerPersonAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tips", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tips");
        }
    }
}
