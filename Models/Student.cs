using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

public class Student
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string CollegeProgram { get; set; } = string.Empty;

    // Freshman, Sophomore, Junior, Senior
    [Required, MaxLength(20)]
    public string YearInProgram { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FavoriteMajorCourse { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FavoriteElectiveCourse { get; set; } = string.Empty;
}
