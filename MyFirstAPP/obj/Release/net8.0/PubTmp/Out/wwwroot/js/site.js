'use strict';
// أي function محططوط قبله __Name بكون skoup تبعه Golabel يوصل لكل الويبسايت
function __showLoadingMask() {//عملت functon يزبط على كل الصفحات عشان Loading
    $('#loading').show();
}

function __hideLoadingMask() {
    setTimeout(function () {
        $('#loading').hide();
    }, 250  );
}

function __toCamelCase(text) {
    let firstChar = text.substring(0, 1);
    return `${firstChar.toLowerCase()}${text.substring(1)}`;
}

let mybutton = document.getElementById("myScrolBtn");
window.onscroll = function () {
    scrollFunction();
};

function scrollFunction() {
    if (document.body.scrollTop > 150 || document.documentElement.scrollTop > 150) {
        mybutton.style.display = "block"; // عرض الزر
    } else {
        mybutton.style.display = "none"; // إخفاء الزر
    }
}

mybutton.onclick = function () {
    window.scroll({
        left: 0,
        top: 0,
        behavior: 'smooth'
    });
};