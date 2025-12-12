using Web.ContentSentToPublish.Constants;
using Web.ContentSentToPublish.Models;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Web.ContentSentToPublish.Migrations
{
    public class AddCommentsTable(IMigrationContext context) : MigrationBase(context)
    {
        protected override void Migrate()
        {
            if (TableExists(DatabaseConstants.TableName) == false)
            {
                Create.Table<TableSchemaModel>().Do();
            }
        }
    }
}