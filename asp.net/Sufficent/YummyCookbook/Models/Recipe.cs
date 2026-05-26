using System.ComponentModel.DataAnnotations;

namespace YummyCookbook.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Recipe name is required")]
    public string? Name { get; set; }

    public string? Time { get; set; }
    
    public string? Difficulty { get; set; }
    
    [Display(Name = "Number of Likes")]
    public int NumberOfLikes { get; set; }

    public string? Ingredients { get; set; }
    
    public string? Process { get; set; }
    
    [Display(Name = "Tips and Tricks")]
    public string? TipsAndTricks { get; set; }
}