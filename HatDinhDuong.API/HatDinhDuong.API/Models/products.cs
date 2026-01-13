using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HatDinhDuong.API.Models
{
    public class products
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? id { get; set; }

        [Required]
        [MaxLength(200)]
        public string product_name { get; set; } = string.Empty;

        public string? description { get; set; } = string.Empty;
        public decimal? price { get; set; }
        public int? quantity { get; set; }
        public decimal? minus_number { get; set; }
        public string? promotion_type { get; set; }
        public int? seq { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public string? status_cate_pro { get; set; } = string.Empty;

        public DateTime? created_at { get; set; } = DateTime.UtcNow;
        public string? created_by { get; set; } = string.Empty;
        public bool? is_deleted { get; set; } = false;
        public DateTime? updated_at { get; set; }
        public string? updated_by { get; set; }
        public int? account_id { get; set; }
        public products? Product { get; set; }

    }
}           