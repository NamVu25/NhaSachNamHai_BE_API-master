using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaSachNamHai_BE_API.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDelToCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDel",
                table: "Categories",
                type: "bit",
                nullable: true,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDel",
                table: "Categories");
        }
    }
}
