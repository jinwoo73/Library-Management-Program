using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySQLite.Models
{
    public class Rental
    {
        public int RecordId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } // Added for display
        public int BookId { get; set; }
        
        public string BookTitle { get; set; } // Added for display
        public string Author { get; set; } // Added for display
        public string Publisher { get; set; } // Added for display
        public string ISBN { get; set; } // Added for display
        public bool IsAvailable { get; set; }// Added for display 

        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }

    }
}
