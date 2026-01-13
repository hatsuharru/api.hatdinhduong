using System.ComponentModel.DataAnnotations;

namespace HatDinhDuong.API.Models
{
    public class categories
    {
        [Key]
        public int id { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public string created_by { get; set; } = string.Empty;
        public Boolean is_deleted { get; set; } = false;
        public DateTime? updated_at { get; set; }
        public string? updated_by { get; set; }
        public int account_id { get; set; }
        public string category_name { get; set; } = string.Empty;
    }
}
