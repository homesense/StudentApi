using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hobbies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    YearsPracticing = table.Column<int>(type: "INTEGER", nullable: false),
                    HoursPerWeek = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hobbies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CollegeProgram = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    YearInProgram = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    FavoriteMajorCourse = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    FavoriteElectiveCourse = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "Id", "Name", "Category", "YearsPracticing", "HoursPerWeek", "Description" },
                values: new object[,]
                {
                    { 1, "Basketball", "Sports", 8, 5, "Pickup games at the campus rec center." },
                    { 2, "Guitar", "Music", 4, 3, "Acoustic guitar, mostly pop and rock covers." },
                    { 3, "Hiking", "Outdoors", 3, 4, "Weekend trail hikes and day trips." },
                    { 4, "Video Games", "Gaming", 10, 6, "Strategy and co-op games with friends." },
                    { 5, "Cooking", "Creative", 2, 3, "Trying new recipes on weekends." },
                    { 6, "Photography", "Creative", 1, 2, "Street and nature photography with a phone camera." }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FullName", "CollegeProgram", "YearInProgram", "FavoriteMajorCourse", "FavoriteElectiveCourse" },
                values: new object[,]
                {
                    { 1, "Samuel Amponsah", "Information Technology", "Sophomore", "Information Security and Assurance", "European History" },
                    { 2, "Ama Boateng", "College of Engineering / Computer Science", "Sophomore", "Data Structures", "Intro to Photography" },
                    { 3, "Esther Owusu", "College of Business / Information Systems", "Junior", "Database Design", "Public Speaking" },
                    { 4, "Sandra Obeng", "College of Engineering / Software Engineering", "Senior", "Web API Development", "Psychology 101" },
                    { 5, "Kofi Atta Mills", "College of Arts & Sciences / Mathematics", "Freshman", "Calculus I", "Music Appreciation" },
                    { 6, "Essuman Ebo", "College of Engineering / Cybersecurity", "Junior", "Network Security", "Creative Writing" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hobbies");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
