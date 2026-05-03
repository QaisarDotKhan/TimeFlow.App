using System.ComponentModel.DataAnnotations.Schema;

namespace TimeFlow.Web.Data
{
    public class LeaveType
    {
        public int Id { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string LeaveTypeName { get; set; }
        public decimal NumberOfDays { get; set; }
    }
}
