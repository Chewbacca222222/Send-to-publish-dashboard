using Web.ContentSentToPublish.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Scoping;

namespace Web.ContentSentToPublish.Services
{
    public class ContentSentToPublishService(
        IScopeProvider scopeProvider,
        IUserService userService,
        IContentService contentService)
    {
        private readonly IScopeProvider _scopeProvider = scopeProvider;
        private readonly IUserService _userService = userService;
        private readonly IContentService _contentService = contentService;

        public List<ContentSentToPublishDisplayModel> GetContent()
        {
            using var scope = _scopeProvider.CreateScope(autoComplete: true);
            var database = scope.Database;
            var resultsList = new List<ContentSentToPublishDisplayModel>();

            var tableContents = database.Fetch<TableSchemaModel>();
            if (tableContents != null)
            {
                foreach (var row in tableContents)
                {
                    if (row == null)
                    {
                        continue;
                    }

                    var node = _contentService.GetById(row.NodeId);
                    var user = _userService.GetUserById(row.RequestedByUserId);
                    resultsList.Add(new ContentSentToPublishDisplayModel(row, node?.Name, user?.Name));
                }
            }

            scope.Complete();
            return resultsList;
        }
    }
}
