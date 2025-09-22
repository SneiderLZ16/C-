using System;

namespace RiwiMusicApp.Models
{
    public class TicketSale
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ConcertId { get; set; }
        public int Quantity { get; set; }
        public DateTime SoldAt { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
    }
}