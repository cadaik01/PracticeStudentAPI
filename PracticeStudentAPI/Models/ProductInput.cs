using System.ComponentModel.DataAnnotations;

namespace PracticeStudentAPI.Models
{
    public class ProductInput
    {
        [Required(ErrorMessage = "Name is required"))]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters")]
        public string Name { get; set; } = string.Empty;
        [Range(1000, 1000000000, ErrorMessage = "Price must be between 1000 and 1000000000")]
        public decimal Price { get; set; }
        [Range(0,9999, ErrorMessage = "Stock must be between 0 and 9999")]
        public int Stock { get; set; }
        //vì sao cần tách product input và product ra 2 class riêng biệt=> tach validation của dữ liệu nhập ra khỏi entity lưu trong database. 
    }
}
