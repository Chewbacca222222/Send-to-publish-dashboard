angular.module("umbraco").controller("SendToPublishDashboardController", function ($scope, $http) {
    $scope.contentNodes = [];

    $http.get("/umbraco/backoffice/ContentSentToPublish/GetContent").then(function (response) {
        $scope.contentNodes = response.data;
    });
});
