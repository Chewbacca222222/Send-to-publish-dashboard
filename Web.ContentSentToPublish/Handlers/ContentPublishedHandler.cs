using Web.ContentSentToPublish.Constants;
using Web.ContentSentToPublish.Models;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Infrastructure.Scoping;

namespace Web.ContentSentToPublish.Handlers
{
    public class ContentPublishedHandler(
        ILogger<ContentSentToPublishHandler> logger,
        IScopeProvider scopeProvider) : INotificationHandler<ContentPublishedNotification>
    {
        private readonly ILogger<ContentSentToPublishHandler> _logger = logger;
        private readonly IScopeProvider _scopeProvider = scopeProvider;

        public void Handle(ContentPublishedNotification notification)
        {
            using var scope = _scopeProvider.CreateScope(autoComplete: true);
            var database = scope.Database;

            foreach (var entity in notification.PublishedEntities)
            {
                if (entity == null || !database.Exists<TableSchemaModel>(entity.Id))
                {
                    continue;
                }

                _logger.LogInformation("Attempting to delete page: {id}, from table: {tableName}", entity.Id, DatabaseConstants.TableName);
                database.Delete<TableSchemaModel>(entity.Id);
            }

            scope.Complete();
        }
    }
}