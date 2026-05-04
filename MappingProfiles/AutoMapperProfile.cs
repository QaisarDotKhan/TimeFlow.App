using AutoMapper;
using TimeFlow.Web.Data;
using TimeFlow.Web.Models.LeaveTypes;

namespace TimeFlow.Web.MappingProfiles
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<LeaveType, LeaveTypeReadOnly_VM>()
                // This code is used when you have different property names in your source and destination classes.
                .ForMember(d => d.NumberOfDays, o => o.MapFrom(s => s.NumberOfDays));
            CreateMap<LeaveTypeCreate_VM, LeaveType>();
            CreateMap<LeaveType, LeaveTypeEdit_VM>().ReverseMap();
        }
    }
}
