using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodolistApp.Models
{
    public class TodoTask
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)] 
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)] 
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now; 
        public DateTime? DueDate { get; set; } 
        public bool IsCompleted { get; set; }
    }
}
