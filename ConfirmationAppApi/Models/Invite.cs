using Amazon.DynamoDBv2.DataModel;
using ConfirmationAppApi.Converters;

namespace ConfirmationAppApi.Models
{
    [DynamoDBTable("Invites")]
    public class Invite
    {
        [DynamoDBHashKey]
        public required string Id { get; init; }
        [DynamoDBProperty]
        public string Family { get; init; }
        [DynamoDBProperty]
        public int AllowedAdults { get; init; }
        [DynamoDBProperty]
        public int AllowedChildren { get; init; }
        [DynamoDBProperty]
        public int Adults { get; init; }
        [DynamoDBProperty]
        public int Children { get; init; }
        [DynamoDBProperty]
        public bool IsConfirmed { get; init; }

        [DynamoDBProperty(Converter = typeof(LocalIsoDateTimeConverter))]
        public DateTime? UpdatedAt { get; init; }

    }
}
