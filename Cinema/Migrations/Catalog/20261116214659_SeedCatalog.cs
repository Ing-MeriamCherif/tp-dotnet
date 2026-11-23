using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace Cinema.Migrations.Catalog
{
    public partial class SeedCatalog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies");
            migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");

            migrationBuilder.Sql("DELETE FROM [Movies];");
            migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
            migrationBuilder.DropTable(name: "Genres");

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.AddColumn<Guid>(
                name: "GenreId",
                table: "Movies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), "Science-fiction" },
                    { new Guid("79e6f638-d7e7-4f63-8365-f172cb925381"), "Drame" },
                    { new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), "Action" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "GenreId", "IsAvailable", "Name" },
                values: new object[,]
                {
                    { 1, new Guid("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), true, "Inception" },
                    { 2, new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), true, "Gladiator" },
                    { 3, new Guid("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), true, "Interstellar" }
                });

            migrationBuilder.Sql("DBCC CHECKIDENT ('[Movies]', RESEED, 3);");

            migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies");
            migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");

            migrationBuilder.Sql("DELETE FROM [Movies];");
            migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
            migrationBuilder.DropTable(name: "Genres");

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Action" },
                    { 2, "Drame" },
                    { 3, "Comédie" }
                });

            migrationBuilder.AddColumn<int>(
                name: "GenreId", table: "Movies", type: "int", nullable: false, defaultValue: 1);

            migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
