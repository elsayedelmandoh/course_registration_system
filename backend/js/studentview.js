$(document).ready(function () {
    $('#theTable').dataTable({
        "ajax": {
            url: 'welcome.php'
        },
        "columns": [
            { "data": "id" },
            { "data": "name" },
            { "data": "descr" },
            { "data": "term" },
            { "data": "status" }
        ],
    });
});