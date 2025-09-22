using System;

namespace RiwiMusicApp.Models
{
    public class Concert
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
    }
}