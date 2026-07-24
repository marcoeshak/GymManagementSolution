using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModels.SessionViewModel
{
    public class SessionViewModel
    {
        public int Id { get; set; }

        public String Description { get; set; } = default!;

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }
        
        public DateTime EndDate { get; set; }

        public String TrainerName { get; set; } = default!;
        
        public String CategoryName { get; set; } = default!;

        public int AvailableSlits { get; set; }

        //Computed Properties

        public String DateDisplay => $"{StartDate:mmm dd  , yyyy}";
        public String   TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt} " ;

        public TimeSpan Duration => EndDate - StartDate;

        public String Status
        {
            get
            {
                if (StartDate > DateTime.Now)
                    return "Upcoming";
                else if (StartDate <= DateTime.Now && EndDate >= DateTime.Now) 
                return "Ongoing";
                else
                    return "Completed";
            }
        }

        public int AvailableSlots { get; internal set; }
    }
}
