using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Aprendiendo.Models
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        public string? username { get; set; }
        public string? nombre { get; set; }
        public string? Apellido { get; set; }
        public string? password { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
