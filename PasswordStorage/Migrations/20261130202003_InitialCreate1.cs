using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PasswordStorage.Migrations;

/// <inheritdoc />
public partial class _20261130202003_InitialCreate1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Iv",
            table: "PasswordItem",
            type: "text",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Iv",
            table: "PasswordItem");
    }
}
