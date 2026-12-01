using Microsoft.EntityFrameworkCore;
using StudentApi.Models;

namespace StudentApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // See ddata (EF Core HasData) 
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "Samuel Amponsah", CollegeProgram = "Information Technology", YearInProgram = "Sophomore", FavoriteMajorCourse = "Information Security and Assurance", FavoriteElectiveCourse = "European History" },
            new Student { Id = 2, FullName = "Ama Boateng", CollegeProgram = "College of Engineering / Computer Science", YearInProgram = "Sophomore", FavoriteMajorCourse = "Data Structures", FavoriteElectiveCourse = "Intro to Photography" },
            new Student { Id = 3, FullName = "Esther Owusu", CollegeProgram = "College of Business / Information Systems", YearInProgram = "Junior", FavoriteMajorCourse = "Database Design", FavoriteElectiveCourse = "Public Speaking" },
            new Student { Id = 4, FullName = "Sandra Obeng", CollegeProgram = "College of Engineering / Software Engineering", YearInProgram = "Senior", FavoriteMajorCourse = "Web API Development", FavoriteElectiveCourse = "Psychology 101" },
            new Student { Id = 5, FullName = "Kofi Atta Mills", CollegeProgram = "College of Arts & Sciences / Mathematics", YearInProgram = "Freshman", FavoriteMajorCourse = "Calculus I", FavoriteElectiveCourse = "Music Appreciation" },
            new Student { Id = 6, FullName = "Essuman Ebo", CollegeProgram = "College of Engineering / Cybersecurity", YearInProgram = "Junior", FavoriteMajorCourse = "Network Security", FavoriteElectiveCourse = "Creative Writing" }
        );

        modelBuilder.Entity<Hobby>().HasData(
            new Hobby { Id = 1, Name = "Basketball", Category = "Sports", YearsPracticing = 8, HoursPerWeek = 5, Description = "Pickup games at the campus rec center." },
            new Hobby { Id = 2, Name = "Guitar", Category = "Music", YearsPracticing = 4, HoursPerWeek = 3, Description = "Acoustic guitar, mostly pop and rock covers." },
            new Hobby { Id = 3, Name = "Hiking", Category = "Outdoors", YearsPracticing = 3, HoursPerWeek = 4, Description = "Weekend trail hikes and day trips." },
            new Hobby { Id = 4, Name = "Video Games", Category = "Gaming", YearsPracticing = 10, HoursPerWeek = 6, Description = "Strategy and co-op games with friends." },
            new Hobby { Id = 5, Name = "Cooking", Category = "Creative", YearsPracticing = 2, HoursPerWeek = 3, Description = "Trying new recipes on weekends." },
            new Hobby { Id = 6, Name = "Photography", Category = "Creative", YearsPracticing = 1, HoursPerWeek = 2, Description = "Street and nature photography with a phone camera." }
        );
    }
}
