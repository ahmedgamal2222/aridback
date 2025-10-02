using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ARID_Foundation_API.Migrations
{
    /// <inheritdoc />
    public partial class AddLanguageAndRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsFooter",
                table: "Sections",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SectionContents",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SectionContents",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "IsActive", "IsDefault", "Name" },
                values: new object[] { 1, "en", true, true, "English" });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[] { 2, "ar", true, "Arabic" });

            migrationBuilder.CreateIndex(
                name: "IX_Sections_LanguageId",
                table: "Sections",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionContents_LanguageId",
                table: "SectionContents",
                column: "LanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_SectionContents_Languages_LanguageId",
                table: "SectionContents",
                column: "LanguageId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Sections_Languages_LanguageId",
                table: "Sections",
                column: "LanguageId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SectionContents_Languages_LanguageId",
                table: "SectionContents");

            migrationBuilder.DropForeignKey(
                name: "FK_Sections_Languages_LanguageId",
                table: "Sections");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropIndex(
                name: "IX_Sections_LanguageId",
                table: "Sections");

            migrationBuilder.DropIndex(
                name: "IX_SectionContents_LanguageId",
                table: "SectionContents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SectionContents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SectionContents");

            migrationBuilder.AlterColumn<bool>(
                name: "IsFooter",
                table: "Sections",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);
        }
    }
}
