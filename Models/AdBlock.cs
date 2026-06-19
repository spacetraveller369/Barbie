using System.ComponentModel.DataAnnotations;

namespace BarbieShopApp.Models
{
    public class AdBlock
    {
        public int Id { get; set; }

        [Required]
        public string PageName { get; set; } = "Главная"; 

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        public string? TargetUrl { get; set; }
    }
}