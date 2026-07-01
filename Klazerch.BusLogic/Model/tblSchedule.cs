using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Primitives;

namespace Klazerch.BusLogic.Model
{
    public class tblSchedule
    {
        [Key]
        public int id { get; set; }
        public string section { get; set; }
        public string subject { get; set; }
        public string description { get; set; }
        public TimeSpan startTime { get; set; }
        public TimeSpan endTime { get; set; }
        public string days { get; set; }
        public string room { get; set; }
        public string? instructor { get; set; }
    }
}
