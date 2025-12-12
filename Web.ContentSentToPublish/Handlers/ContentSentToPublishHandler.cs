using Web.ContentSentToPublish.Constants;
using Web.ContentSentToPublish.Models;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Scoping;

namespace Web.ContentSentToPublish.Handlers
{
    public class ContentSentToPublishHandler(
        ILogger<ContentSentToPublishHandler> logger,
        IScopeProvider scopeProvider) : INotificationHandler<ContentSentToPublishNotification>
    {
        private readonly ILogger<ContentSentToPublishHandler> _logger = logger;
        private readonly IScopeProvider _scopeProvider = scopeProvider;

        public void Handle(ContentSentToPublishNotification notification)
        {
            using var scope = _scopeProvider.CreateScope(autoComplete: true);
            var database = scope.Database;

            var log = new TableSchemaModel
            {
                NodeId = notification.Entity.Id,
                RequestedByUserId = notification.Entity.WriterId,
                RequestedDateUtc = notification.Entity.UpdateDate
            };

            if (database.Exists<TableSchemaModel>(notification.Entity.Id))
            {
                _logger.LogInformation("Attempting to update page: {id}, from table: {tableName}", notification.Entity.Id, DatabaseConstants.TableName);
                database.Update(log);
            } else
            {
                _logger.LogInformation("Attempting to add page: {id}, to table: {tableName}", notification.Entity.Id, DatabaseConstants.TableName);
                database.Insert(log);
            }

            scope.Complete();
        }
    }
}