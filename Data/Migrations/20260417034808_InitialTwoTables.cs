using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChecklistApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialTwoTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChecklistResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ChecklistKey = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    ChecklistTitle = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    SubmitterName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    SubmitterEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    CheckDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalErrors = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChecklistResults", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChecklistResultDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ChecklistResultId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ItemKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    GroupTitle = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Label = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                    Standard = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                    Passed = table.Column<bool>(type: "INTEGER", nullable: false),
                    Note = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChecklistResultDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChecklistResultDetails_ChecklistResults_ChecklistResultId",
                        column: x => x.ChecklistResultId,
                        principalTable: "ChecklistResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistResultDetails_ChecklistResultId",
                table: "ChecklistResultDetails",
                column: "ChecklistResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistResults_CheckDate",
                table: "ChecklistResults",
                column: "CheckDate");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistResults_ChecklistKey_SubmitterEmail_CheckDate",
                table: "ChecklistResults",
                columns: new[] { "ChecklistKey", "SubmitterEmail", "CheckDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistResults_CreatedAtUtc",
                table: "ChecklistResults",
                column: "CreatedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChecklistResultDetails");

            migrationBuilder.DropTable(
                name: "ChecklistResults");
        }
    }
}
