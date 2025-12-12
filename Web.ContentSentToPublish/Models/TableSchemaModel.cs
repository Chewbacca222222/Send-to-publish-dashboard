using Web.ContentSentToPublish.Constants;
using NPoco;
using Umbraco.Cms.Infrastructure.Persistence.DatabaseAnnotations;

namespace Web.ContentSentToPublish.Models
{
    [TableName(DatabaseConstants.TableName)]
    [PrimaryKey(DatabaseConstants.NodeId, AutoIncrement = false)]
    [ExplicitColumns]
    public class TableSchemaModel
    {
        [PrimaryKeyColumn(AutoIncrement = false)]
        [Column(DatabaseConstants.NodeId)]
        public int NodeId { get; set; }

        [Column(DatabaseConstants.RequestedByUserId)]
        public int RequestedByUserId { get; set; }

        [Column(DatabaseConstants.RequestedDateUtc)]
        public DateTime RequestedDateUtc { get; set; }
    }
}
