(function () {
    var $export = {};
    const DateFunctions = (function () {

        const getCurrentDate = function (code) {
            return new Date();
        }

        return {
            getCurrentDate: getCurrentDate
        }
    }());

    $export.DateFunctions = DateFunctions;

    return $export;
})();
