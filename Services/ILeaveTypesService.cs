using TimeFlow.Web.Models.LeaveTypes;

namespace TimeFlow.Web.Services
{
    public interface ILeaveTypesService
    {
        Task<bool> CheckLeaveTypeEditExist(LeaveTypeEdit_VM vm);
        Task<bool> CheckLeaveTypeExist(string name);
        Task CreateLeaveTypeAsync(LeaveTypeCreate_VM leaveTypeCreate_VM);
        Task DeleteLeaveTypeAsync(int id);
        Task<List<LeaveTypeReadOnly_VM>> GetAllLeaveTypesAsync();
        Task<T?> GetLeaveTypeByIdAsync<T>(int id) where T : class;
        Task<bool> LeaveTypeExists(int id);
        Task<bool> UpdateLeaveTypeAsync(LeaveTypeEdit_VM leaveTypeEdit_VM);
    }
}