using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TerminationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.CheckConstraint("CK_Employee_Salary", "Salary >= 0");
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 10, 18, 21, 5, 70, DateTimeKind.Utc).AddTicks(3354), "Manages employee relations and policies", true, "Human Resources" },
                    { 2, new DateTime(2025, 9, 10, 18, 21, 5, 70, DateTimeKind.Utc).AddTicks(3359), "Manages technology infrastructure and software development", true, "Information Technology" },
                    { 3, new DateTime(2025, 9, 10, 18, 21, 5, 70, DateTimeKind.Utc).AddTicks(3362), "Handles financial operations and accounting", true, "Finance" },
                    { 4, new DateTime(2025, 9, 10, 18, 21, 5, 70, DateTimeKind.Utc).AddTicks(3365), "Manages marketing campaigns and brand strategy", true, "Marketing" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastLoginAt", "LastName", "PasswordHash", "Username" },
                values: new object[] { 1, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(3862), "admin@company.com", "System", true, null, "Administrator", "$2a$11$B2ZWcEQ.h4BkLM7LmdqDv.fFKE1H47aPGE9B2NuHWJfoCj1e4sTt2", "admin" });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "DocumentNumber", "Email", "FirstName", "HireDate", "IsActive", "LastName", "Notes", "Phone", "Salary", "TerminationDate", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4125), 1, "12345678", "juan.perez@company.com", "Juan", new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Pérez", null, "555-0101", 50000m, null, null },
                    { 2, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4135), 2, "87654321", "maria.gonzalez@company.com", "María", new DateTime(2021, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "González", null, "555-0102", 75000m, null, null },
                    { 3, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4139), 3, "11223344", "carlos.rodriguez@company.com", "Carlos", new DateTime(2023, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Rodríguez", null, "555-0103", 60000m, null, null },
                    { 4, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4144), 4, "44332211", "ana.lopez@company.com", "Ana", new DateTime(2022, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "López", null, "555-0104", 55000m, null, null },
                    { 5, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4151), 2, "55667788", "luis.martinez@company.com", "Luis", new DateTime(2020, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Martínez", null, "555-0105", 80000m, null, null },
                    { 6, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4156), 1, "88776655", "carmen.sanchez@company.com", "Carmen", new DateTime(2023, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Sánchez", null, "555-0106", 45000m, null, null },
                    { 7, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4164), 3, "99887766", "roberto.jimenez@company.com", "Roberto", new DateTime(2021, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Jiménez", null, "555-0107", 70000m, null, null },
                    { 8, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4169), 4, "66554433", "elena.torres@company.com", "Elena", new DateTime(2022, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Torres", null, "555-0108", 52000m, null, null },
                    { 9, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4174), 2, "33221100", "diego.ramirez@company.com", "Diego", new DateTime(2019, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Ramírez", null, "555-0109", 85000m, null, null },
                    { 10, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4178), 1, "00112233", "patricia.morales@company.com", "Patricia", new DateTime(2023, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Morales", null, "555-0110", 48000m, null, null },
                    { 11, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4182), 3, "77889900", "fernando.castro@company.com", "Fernando", new DateTime(2021, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Castro", null, "555-0111", 65000m, null, null },
                    { 12, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4187), 4, "22334455", "sofia.herrera@company.com", "Sofía", new DateTime(2022, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Herrera", null, "555-0112", 58000m, null, null },
                    { 13, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4192), 2, "55443322", "andres.vargas@company.com", "Andrés", new DateTime(2020, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Vargas", null, "555-0113", 72000m, new DateTime(2023, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 14, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4204), 1, "11009988", "gabriela.mendoza@company.com", "Gabriela", new DateTime(2023, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Mendoza", null, "555-0114", 53000m, null, null },
                    { 15, new DateTime(2025, 9, 10, 18, 21, 5, 376, DateTimeKind.Utc).AddTicks(4235), 3, "99001122", "javier.ortega@company.com", "123", new DateTime(2021, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Ortega", null, "555-0115", 67000m, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Name",
                table: "Departments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DocumentNumber",
                table: "Employees",
                column: "DocumentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
