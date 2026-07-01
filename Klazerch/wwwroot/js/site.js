const addSchedule = async (schedule) => {
    try {
        const result = await AjaxPOST('/Schedule/AddSchedule', schedule);
        if (result.success) {
            alert('Schedule added successfully!');
            window.location.href = '/Schedule/Index';
        } else {
            alert('Failed to add schedule: ' + result.message);
        }
    } catch (error) {
        console.error('Error adding schedule: ', error);
        alert('An error occurred while adding the schedule.');
    }
};

const updateSchedule = async (schedule) => {
    try {
        const result = await AjaxPOST('/Schedule/UpdateSchedule', schedule);
        if (result.success) {
            alert('Schedule updated successfully!');
            window.location.href = '/Schedule/Index';
        } else { 
            alert('Failed to update schedule: ' + result.message);
        }
    } catch (error) {
        console.error('Error updating schedule: ', error);
        alert('An error occurred while updating the schedule.');
    }
};

const deleteSchedule = async (id) => {
    if (confirm('Are you sure you want to delete this schedule?')) {
        try {
            const result = await AjaxPOST('/Schedule/DeleteSchedule', {id : id});
            if (result.success) {
                alert('Schedule deleted successfully');
                window.location.reload();
            } else {
                alert('Failed to delete schedule!');
                window.location.reload();
            }
        } catch (error) {
            console.error('Error deleting schedule: ', error);
            alert('An error occurred while deleting the schedule.');
        }
    }
};

function filterTable() {
    const input = document.getElementById("srchSchedule");
    const filter = input.value.toLowerCase();
    const table = document.getElementById("tblSchedule");
    const trs = table.getElementsByTagName("tr");

    for (let i = 1; i < trs.length; i++) {
        const tds = trs[i].getElementsByTagName("td");
        let rowText = "";
        for (let j = 0; j < tds.length - 1; j++) {
            rowText += tds[j].textContent.toLowerCase();
        }
        trs[i].style.display = rowText.includes(filter) ? "" : "none";
    }
}

$(document).ready(function () {
    $('#addScheduleForm').on('submit', function (e) {
        e.preventDefault();
        const schedule = {
            section: $('#section').val(),
            subject: $('#subject').val(),
            description: $('#description').val(),
            startTime: $('#startTime').val(),
            endTime: $('#endTime').val(),
            days: $('#days').val(),
            room: $('#room').val(),
            instructor: $('#instructor').val(),
        };
        addSchedule(schedule)
    });

    $('#editScheduleForm').on('submit', function (e) {
        e.preventDefault();
        const schedule = {
            id: parseInt($('#id').val()),
            section: $('#section').val(),
            subject: $('#subject').val(),
            description: $('#description').val(),
            startTime: $('#startTime').val(),
            endTime: $('#endTime').val(),
            days: $('#days').val(),
            room: $('#room').val(),
            instructor: $('#instructor').val(),
        };

        updateSchedule(schedule)
    });
});