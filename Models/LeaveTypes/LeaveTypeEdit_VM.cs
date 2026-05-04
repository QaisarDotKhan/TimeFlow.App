using System.ComponentModel.DataAnnotations;

namespace TimeFlow.Web.Models.LeaveTypes
{
    public class LeaveTypeEdit_VM : BaseLeaveType_VM
    {
        [Required]
        [Length(4, 120, ErrorMessage = "Leave type name must be between 4 and 120 characters.")]
        [Display(Name = "Leave Type Name")]
        public string? LeaveTypeName { get; set; }
        [Required]
        [Range(1, 90)]
        [Display(Name = "Maximum Allocation of Days")]
        public decimal NumberOfDays { get; set; }
    }
}
