using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PasswordStorage.Migrations;

/// <inheritdoc />
public partial class _20261130215201_InitialCreate2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "PasswordsE",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Salt",
            table: "PasswordsE",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Salt",
            table: "PasswordItem",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "IsAdmin", "Name", "Password", "Salt" },
            values: new object[] { 1, true, "admin", "g0dhC4lFeL7+qJlFH/9Zg1997HQhGsLNmMDCt2YEf/c=", "QWRtaW5TZWVkU2FsdF9GaXhlZF8zMkJ5dGVzX0tleSE=" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Users",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DropColumn(
            name: "Description",
            table: "PasswordsE");

        migrationBuilder.DropColumn(
            name: "Salt",
            table: "PasswordsE");

        migrationBuilder.DropColumn(
            name: "Salt",
            table: "PasswordItem");
    }
}
