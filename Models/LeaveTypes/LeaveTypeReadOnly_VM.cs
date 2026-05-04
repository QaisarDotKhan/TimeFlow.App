using System.ComponentModel.DataAnnotations;

namespace TimeFlow.Web.Models.LeaveTypes
{
    public class LeaveTypeReadOnly_VM : BaseLeaveType_VM
    {
        [Display(Name = "Leave Type Name")]
        public string? LeaveTypeName { get; set; }
        [Display(Name = "Maximum Allocation of Days")]
        public decimal NumberOfDays { get; set; }
    }
}
