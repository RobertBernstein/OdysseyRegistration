using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdysseyMvc2024.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUnusedProblemColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            migrationBuilder.DropColumn(
                name: "CostLimit",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "Divisions",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCAddress",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCCity",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCEmail1",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCEmail2",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCFaxNumber",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCFirstName",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCHomePhone",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCLastName",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCMobilePhone",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCPostalCode",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCStateOrProvince",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "PCWorkPhone",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "ProblemCaptainID",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "ProblemDescription",
                table: "Problem");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            migrationBuilder.AddColumn<string>(
                name: "CostLimit",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Divisions",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCAddress",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCCity",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCEmail1",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCEmail2",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCFaxNumber",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCFirstName",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCHomePhone",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCLastName",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCMobilePhone",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCPostalCode",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCStateOrProvince",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PCWorkPhone",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProblemCaptainID",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProblemDescription",
                table: "Problem",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
