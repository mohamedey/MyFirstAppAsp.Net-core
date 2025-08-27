'use strict';
'use strict';

let _page = 1;
let _isLoading = false;
let _totalPages = 0; // لحفظ عدد الصفحات الإجمالي
const _pageSize = 20; // حجم الصفحة

function getData(options) {
    __showLoadingMask();

    $.ajax({
        url: `${options.url}?page=${_page}&pageSize=${_pageSize}&customerId=${options.customerId || ''}`,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            __hideLoadingMask();
            if (data.records.length > 0) {
                buildTable(options, data.records, data.totalPages);
            } else {
                $('.badwiTable').html('<h4>لا توجد بيانات لعرضها :(</h4>');
            }
        },
        error: function (xhr, status, error) {
            __hideLoadingMask();
            _isLoading = false;
            alert("حدث خطأ: " + error);
        }
    });
}

function buildTable(options, dataList, totalPages) {
    let html = '';
    let thead = '';

    options.headers.forEach(function (item) {
        thead += `<th data-col="${item.name}">${item.label}</th>`;
    });

    $.each(dataList, function (index, record) {
        let tds = '';

        options.headers.forEach(function (item) {
            if (item.isHeadOnly) {
                if (item.customHtml) {
                    tds += `<td>${item.customHtml(record)}</td>`;
                }
            } else {
                tds += `<td>${record[__toCamelCase(item.name)]}</td>`;
            }
        });

        html += `<tr id="customer-${record['id']}">${tds}</tr>`;
    });

    _totalPages = totalPages;

    let tableHtml = `
        <table>
            <thead>
                <tr>${thead}</tr>
            </thead>
            <tbody>${html}</tbody>
        </table>
    `;
    $(`#${options.id}`).html(tableHtml);

    updatePagination(options);
}

function updatePagination(options) {
    let paginationContainer = $('#pagination');
    paginationContainer.empty(); // امسح المحتوى الحالي

    for (let i = 1; i <= _totalPages; i++) {
        let pageButton = $('<button style="border:2px solid indigo;color:indigo" class="btn">')
            .text('P ' + i)
            .click(function () {
                _page = i;
                getData({
                    id: options.id,
                    url: options.url,
                    customerId: options.customerId // تمرير customerId
                });
            });

        paginationContainer.append(pageButton);
    }
}

function deleteCustomer(id, options) {
    if (confirm("هل أنت متأكد أنك تريد الحذف؟")) {
        $.ajax({
            url: `/${options.ControllerName}/Delete`,
            type: 'POST',
            data: { id: id },
            success: function (result) {
                $(`#customer-${id}`).remove();
                alert("تم الحذف بنجاح!");

                // استدعاء getData لتحديث الجدول بعد الحذف
                getData({
                    id: options.id,
                    url: options.url,
                    customerId: options.customerId // تمرير customerId لتحديث البيانات حسب الحاجة
                });
            },
            error: function (xhr, status, error) {
                alert("حدث خطأ: " + error);
            }
        });
    }
}
/*
let _page = 1;
let _isLoading = false;
let _totalPages = 0; // لحفظ عدد الصفحات الإجمالي
const _pageSize = 20; // _ in _pageSize يعني هذه Gloabel  في هذه الصفحة فقط
function getData(options) {
    __showLoadingMask();

    $.ajax({
        url: `${options.url}?page=${_page}&pageSize=${_pageSize}&customerId=${options.customerId}`,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.records.length > 0) {
                buildTable(options, data.records, data.totalPages);
                __hideLoadingMask();
            } else {
                $('.badwiTable').append('<h4>لا توجد بيانات لعرضها :(</h4>');
            }
        },    
        error: function (xhr, status, error) {
            __hideLoadingMask();
            _isLoading = false;
            alert("حدث خطأ: " + error);
        }
    });
}

function buildTable(options, dataList, totalPages) {
    let html = '';

    // options.headers

    let thead = '';

    options.headers.forEach(function (item) {
        thead += `<th data-col="${item.name}">${item.label}</th>`;
    });

    $.each(dataList, function (index, record) {
        let tds = '';

        // هذا عشان اذا في عامود مش موجود في صفحة معينة ما يعرضلي ايه
        options.headers.forEach(function (item) {
            if (typeof item.isHeadOnly !== undefined && item.isHeadOnly !== null && item.isHeadOnly === true) {
                if (typeof item.customHtml !== undefined && item.customHtml !== null) {
                    tds += `<td>${item.customHtml(record)}</td>`;
                }
            }
            else {
                tds += `<td>${record[__toCamelCase(item.name)]}</td>`;
            }
        });

        html += `<tr id="customer-${record['id']}">${tds}</tr>`;
    });

    // تحديث عدد pages
    _totalPages = totalPages;

    let tableHtml = `
        <table>
            <thead>
                <tr>
                    ${thead}             
                </tr>
            </thead>
            <tbody>
                ${html}
            </tbody>
        </table>
    `;
    $(`#${options.id}`).html(tableHtml);

    updatePagination(options);
}

function updatePagination(options) {
    let paginationContainer = $('#pagination');
    paginationContainer.empty(); // امسح المحتوى الحالي

    for (let i = 1; i <= _totalPages; i++) {
        let pageButton = $('<button style="border:2px solid indigo;color:indigo" class="btn">')
            .text('P ' + i)
            .click(function () {
                _page = i;
                getData({
                    id: options.id,
                    url: options.url, 
                });
            });

        paginationContainer.append(pageButton);
    }
}
 
function deleteCustomer(id, options) {
    if (confirm("هل أنت متأكد أنك تريد الحذف؟")) {
        $.ajax({
            url: `/${options.ControllerName}/Delete`, 
            type: 'POST',
            data: { id: id }, 
            success: function (result) {
                $(`#customer-${id}`).remove();
                alert("تم الحذف بنجاح!");
              
               // استدعاء getData لتحديث الجدول بعد الحذف
            },
            error: function (xhr, status, error) {
                alert("حدث خطأ: " + error);
            }
        });
    }
}
*/