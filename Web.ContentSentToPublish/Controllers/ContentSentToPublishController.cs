using Web.ContentSentToPublish.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Umbraco.Cms.Web.Common.Authorization;
using Umbraco.Cms.Web.Common.Controllers;

namespace Web.ContentSentToPublish.Controllers
{
    public class ContentSentToPublishController(ContentSentToPublishService contentSentToPublishService) : UmbracoApiController
    {
        private readonly ContentSentToPublishService _contentSentToPublishService = contentSentToPublishService;

        private static readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        [Authorize(Policy = AuthorizationPolicies.BackOfficeAccess)]
        [Route("umbraco/backoffice/ContentSentToPublish/GetContent")]
        public string GetContent()
        {
            return JsonSerializer.Serialize(_contentSentToPublishService.GetContent(), jsonSerializerOptions);
        }
    }
}
