using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChecklistApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovalFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovalToken",
                table: "ChecklistResults",
                type: "TEXT",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAtUtc",
                table: "ChecklistResults",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "ChecklistResults",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Backfill unique token for rows created before approval flow.
            migrationBuilder.Sql("""
                                 UPDATE "ChecklistResults"
                                 SET "ApprovalToken" = lower(hex(randomblob(16)))
                                 WHERE "ApprovalToken" IS NULL OR "ApprovalToken" = '';
                                 """);

            migrationBuilder.Sql("""
                                 CREATE UNIQUE INDEX IF NOT EXISTS "IX_ChecklistResults_ApprovalToken"
                                 ON "ChecklistResults" ("ApprovalToken");
                                 """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChecklistResults_ApprovalToken",
                table: "ChecklistResults");

            migrationBuilder.DropColumn(
                name: "ApprovalToken",
                table: "ChecklistResults");

            migrationBuilder.DropColumn(
                name: "ApprovedAtUtc",
                table: "ChecklistResults");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "ChecklistResults");
        }
    }
}
