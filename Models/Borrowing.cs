using System.ComponentModel.DataAnnotations;

namespace Cighi_Ana_Lab2.Models
{
    public class Borrowing
    {
        public int Id { get; set; }
        public int? MemberId { get; set; }
        public Member? Member { get; set; }
        public int? BookId { get; set; }
        public Book? Book { get; set; }
        [DataType(DataType.Date)]
        public DateTime? ReturnedDate { get; set; }
    }
}
