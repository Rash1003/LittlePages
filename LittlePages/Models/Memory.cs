
using System;
using System.ComponentModel.DataAnnotations;

namespace LittlePages.Models
{
    public class Memory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a memory title.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write something about this memory.")]
        public string Description { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public string Mood { get; set; } = "Happy";

        public string? ImageUrl { get; set; }

        public bool IsFavourite { get; set; }
    }
}
