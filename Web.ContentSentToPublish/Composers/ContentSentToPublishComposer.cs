using Web.ContentSentToPublish.Components;
using Web.ContentSentToPublish.Handlers;
using Web.ContentSentToPublish.Services;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Notifications;

namespace Web.ContentSentToPublish.Composers
{
    public class ContentSentToPublishComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Components().Append<TableComponent>();

            builder.Services.AddSingleton<ContentSentToPublishService>();

            builder.AddNotificationHandler<ContentSentToPublishNotification, ContentSentToPublishHandler>();
            builder.AddNotificationHandler<ContentPublishedNotification, ContentPublishedHandler>();
        }
    }
}