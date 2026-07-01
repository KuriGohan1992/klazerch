using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Klazerch.BusLogic.Model;
using Klazerch.BusLogic.Repository;
using Klazerch.BusLogic.Dto;
using System.ComponentModel;

namespace Klazerch.BusLogic.Service
{
    public class ScheduleService
    {
        private readonly ScheduleRepository _scheduleRepository = new ScheduleRepository();

        public IEnumerable<tblSchedule> GetAll()
        {
            return _scheduleRepository.GetAll();
        }

        public bool Add(ScheduleDto dto)
        {
            var schedule = new tblSchedule
            {
                id = dto.id,
                section = dto.section,
                subject = dto.subject,
                description = dto.description,
                startTime = DateTime.Parse(dto.startTime).TimeOfDay,
                endTime = DateTime.Parse(dto.endTime).TimeOfDay,
                days = dto.days,
                room = dto.room,
                instructor = dto.instructor,
            };

            return _scheduleRepository.Add(schedule);
        }

        public bool Update(ScheduleDto dto)
        {
            var schedule = new tblSchedule
            {
                id = dto.id,
                section = dto.section,
                subject = dto.subject,
                description = dto.description,
                startTime = DateTime.Parse(dto.startTime).TimeOfDay,
                endTime = DateTime.Parse(dto.endTime).TimeOfDay,
                days = dto.days,
                room = dto.room,
                instructor = dto.instructor,
            };

            Console.WriteLine("Incoming startTime: " + dto.startTime);

            return _scheduleRepository.Update(schedule);
        }

        public tblSchedule GetById(int id)
        {
            return _scheduleRepository.GetById(id);
        }

        public bool Delete(int id)
        {
            return _scheduleRepository.Delete(id);
        }
    }
}
