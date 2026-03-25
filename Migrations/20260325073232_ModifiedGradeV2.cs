using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolDbCodeFirstApp.Migrations
{
    /// <inheritdoc />
    public partial class ModifiedGradeV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "grade_name",
                schema: "School",
                table: "grades",
                type: "VarChar(25)",
                maxLength: 25,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "grade_name",
                schema: "School",
                table: "grades");
        }
    }
}
