using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kolokwium_Poprawa.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    client_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    date_of_birth = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.client_id);
                });

            migrationBuilder.CreateTable(
                name: "Mechanic",
                columns: table => new
                {
                    mechanic_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    licence_number = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mechanic", x => x.mechanic_id);
                });

            migrationBuilder.CreateTable(
                name: "Service",
                columns: table => new
                {
                    service_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    base_fee = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service", x => x.service_id);
                });

            migrationBuilder.CreateTable(
                name: "Visit",
                columns: table => new
                {
                    visit_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    client_id = table.Column<int>(type: "int", nullable: false),
                    mechanic_id = table.Column<int>(type: "int", nullable: false),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visit", x => x.visit_id);
                    table.ForeignKey(
                        name: "FK_Visit_Client_client_id",
                        column: x => x.client_id,
                        principalTable: "Client",
                        principalColumn: "client_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visit_Mechanic_mechanic_id",
                        column: x => x.mechanic_id,
                        principalTable: "Mechanic",
                        principalColumn: "mechanic_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Visit_Service",
                columns: table => new
                {
                    visit_id = table.Column<int>(type: "int", nullable: false),
                    service_id = table.Column<int>(type: "int", nullable: false),
                    service_fee = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visit_Service", x => new { x.visit_id, x.service_id });
                    table.ForeignKey(
                        name: "FK_Visit_Service_Service_service_id",
                        column: x => x.service_id,
                        principalTable: "Service",
                        principalColumn: "service_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visit_Service_Visit_visit_id",
                        column: x => x.visit_id,
                        principalTable: "Visit",
                        principalColumn: "visit_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Client",
                columns: new[] { "client_id", "date_of_birth", "first_name", "last_name" },
                values: new object[] { 1, new DateTime(1980, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adam", "Kowal" });

            migrationBuilder.InsertData(
                table: "Mechanic",
                columns: new[] { "mechanic_id", "first_name", "last_name", "licence_number" },
                values: new object[] { 1, "Jan", "Nowak", "MECH-20230001" });

            migrationBuilder.InsertData(
                table: "Service",
                columns: new[] { "service_id", "base_fee", "name" },
                values: new object[,]
                {
                    { 1, 120.0m, "Oil Change" },
                    { 2, 80.0m, "Battery Check" },
                    { 3, 300.0m, "Brake Repair" }
                });

            migrationBuilder.InsertData(
                table: "Visit",
                columns: new[] { "visit_id", "client_id", "date", "mechanic_id" },
                values: new object[] { 1, 1, new DateTime(2024, 4, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 1 });

            migrationBuilder.InsertData(
                table: "Visit_Service",
                columns: new[] { "service_id", "visit_id", "service_fee" },
                values: new object[,]
                {
                    { 1, 1, 120.0m },
                    { 2, 1, 80.0m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Visit_client_id",
                table: "Visit",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_Visit_mechanic_id",
                table: "Visit",
                column: "mechanic_id");

            migrationBuilder.CreateIndex(
                name: "IX_Visit_Service_service_id",
                table: "Visit_Service",
                column: "service_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Visit_Service");

            migrationBuilder.DropTable(
                name: "Service");

            migrationBuilder.DropTable(
                name: "Visit");

            migrationBuilder.DropTable(
                name: "Client");

            migrationBuilder.DropTable(
                name: "Mechanic");
        }
    }
}
