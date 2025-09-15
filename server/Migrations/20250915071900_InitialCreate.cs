using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FingerprintEntities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FingerprintEntities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SongEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Artist = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SongEntities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoupleEntities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AnchorTime = table.Column<int>(type: "integer", nullable: false),
                    SongId = table.Column<Guid>(type: "uuid", nullable: false),
                    FingerprintId = table.Column<long>(type: "bigint", nullable: false),
                    FingerprintEntityId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoupleEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoupleEntities_FingerprintEntities_FingerprintEntityId",
                        column: x => x.FingerprintEntityId,
                        principalTable: "FingerprintEntities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoupleEntities_FingerprintEntityId",
                table: "CoupleEntities",
                column: "FingerprintEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_SongEntities_Title_Artist",
                table: "SongEntities",
                columns: new[] { "Title", "Artist" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoupleEntities");

            migrationBuilder.DropTable(
                name: "SongEntities");

            migrationBuilder.DropTable(
                name: "FingerprintEntities");
        }
    }
}
