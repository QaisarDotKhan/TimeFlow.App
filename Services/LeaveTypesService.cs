using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TimeFlow.Web.Data;
using TimeFlow.Web.Models.LeaveTypes;

namespace TimeFlow.Web.Services
{
    public class LeaveTypesService : ILeaveTypesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public LeaveTypesService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<LeaveTypeReadOnly_VM>> GetAllLeaveTypesAsync()
        {
            var leaveTypes = await _context.LeaveType.ToListAsync();
            return _mapper.Map<List<LeaveTypeReadOnly_VM>>(leaveTypes);
        }
        public async Task<T?> GetLeaveTypeByIdAsync<T>(int id) where T : class
        {
            var leaveType = await _context.LeaveType.FirstOrDefaultAsync(m => m.Id == id);
            if (leaveType == null)
            {
                return null;
            }
            return _mapper.Map<T>(leaveType);
        }
        public async Task CreateLeaveTypeAsync(LeaveTypeCreate_VM leaveTypeCreate_VM)
        {
            var leaveType = _mapper.Map<LeaveType>(leaveTypeCreate_VM);
            _context.LeaveType.Add(leaveType);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateLeaveTypeAsync(LeaveTypeEdit_VM leaveTypeEdit_VM)
        {
            var existingLeaveType = await _context.LeaveType.FindAsync(leaveTypeEdit_VM.Id);
            if (existingLeaveType == null)
            {
                return false;
            }
            _mapper.Map(leaveTypeEdit_VM, existingLeaveType);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteLeaveTypeAsync(int id)
        {
            var leaveType = await _context.LeaveType.FindAsync(id);
            if (leaveType != null)
            {
                _context.LeaveType.Remove(leaveType);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> LeaveTypeExists(int id)
        {
            return await _context.LeaveType.AnyAsync(e => e.Id == id);
        }
        public async Task<bool> CheckLeaveTypeExist(string name)
        {
            var lowerName = name.ToLower();
            return await _context.LeaveType.AnyAsync(lt => lt.LeaveTypeName.ToLower().Equals(lowerName));
        }
        public async Task<bool> CheckLeaveTypeEditExist(LeaveTypeEdit_VM vm)
        {
            var lowerName = vm.LeaveTypeName.ToLower();
            return await _context.LeaveType.AnyAsync(lt => lt.LeaveTypeName.ToLower().Equals(lowerName) &&
            lt.Id != vm.Id);
        }
    }
}
