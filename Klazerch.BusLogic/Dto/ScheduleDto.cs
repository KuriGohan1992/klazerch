using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klazerch.BusLogic.Dto
{
    public class ScheduleDto
    {
        public int id { get; set; }
        public string section { get; set; }
        public string subject { get; set; }
        public string description { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string days { get; set; }
        public string room { get; set; }
        public string? instructor { get; set; }
    }
}
