using System;
using System.ComponentModel.DataAnnotations;

namespace Web_Music.Models
{
    public class MusicEvent
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sự kiện")]
        public string Name { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime Date { get; set; }

        public string? Location { get; set; }

        public decimal Price { get; set; }

        public string? Category { get; set; }
    }
}