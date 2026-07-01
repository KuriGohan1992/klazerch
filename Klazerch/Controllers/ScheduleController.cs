using Klazerch.BusLogic.Model;
using Klazerch.BusLogic.Service;
using Microsoft.AspNetCore.Mvc;
using Klazerch.BusLogic.Dto;

namespace Klazerch.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly ScheduleService _scheduleService = new ScheduleService();

        public IActionResult Index()
        {
            var schedule = _scheduleService.GetAll();
            return View(schedule);
        }

        public IActionResult AddNewSchedule()
        {
            return View();
        }

        public IActionResult EditSchedule(int id)
        {
            var schedule = _scheduleService.GetById(id);
            return View(schedule);
        }

        public IActionResult TestGetById()
        {
            var result = _scheduleService.GetById(1);  // replace 1 with the ID you want to test

            if (result == null)
            {
                return Content("Result is null");
            }

            return Json(result);  // This will show the JSON output in the browser
        }

        [HttpPost]
        public IActionResult AddSchedule([FromBody] ScheduleDto dto)
        {
            try
            {
                bool result = _scheduleService.Add(dto);
                return Json(new { success = result, message = result ? "Schedule added successfully" : "Failed to add student" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message});
            }
        }

        [HttpPost]
        public IActionResult UpdateSchedule([FromBody] ScheduleDto dto)
        {
            try
            {
                bool result = _scheduleService.Update(dto);
                return Json(new { success = result, message = result ? "Schedule updated successfully" : "Faield to update schedule" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult DeleteSchedule([FromBody] ScheduleDto dto)
        {
            try
            {
                bool result = _scheduleService.Delete(dto.id);
                return Json(new { success = result, message = result ? "Schedule deleted successfully" : "Failed to delete schedule" });
            } catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
