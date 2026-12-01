using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

public class Hobby
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // e.g. Sports, Music, Gaming, Outdoors, Creative
    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    public int YearsPracticing { get; set; }

    public int HoursPerWeek { get; set; }

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;
}
