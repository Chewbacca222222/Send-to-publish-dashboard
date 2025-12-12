namespace Web.ContentSentToPublish.Models
{
    public class ContentSentToPublishDisplayModel(TableSchemaModel row, string? nodeName, string? userName)
    {
        public int NodeId { get; set; } =  row.NodeId;
        public string? NodeName { get; set; } = nodeName;
        public int UserId { get; set; } = row.RequestedByUserId;
        public string? UserName { get; set; } = userName;
        public DateTime Date { get; set; } = row.RequestedDateUtc;
    }
}
