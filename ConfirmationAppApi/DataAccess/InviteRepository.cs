using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using ConfirmationAppApi.DTOs;
using ConfirmationAppApi.Models;

namespace ConfirmationAppApi.DataAccess
{
    public class InviteRepository : IInviteRepository
    {
        private readonly IDynamoDBContext _context;
        private readonly IAmazonDynamoDB _dynamoDb;

        public InviteRepository(IDynamoDBContext context, IAmazonDynamoDB dynamoDb)
        {
            _context = context;
            _dynamoDb = dynamoDb;
        }

        public async Task<IEnumerable<Invite>> GetAllAsync()
        {
            return await _context
                .ScanAsync<Invite>(new List<ScanCondition>())
                .GetRemainingAsync();
        }

        public async Task<Invite> GetByIdAsync(string id)
        {
            return await _context
               .LoadAsync<Invite>(id);
        }

        public async Task<Invite> SaveAsync()
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(string id, UpdateInviteRequest request)
        {
            var updateRequest = new UpdateItemRequest
            {
                TableName = "Invites",
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { S = id }
                },
                UpdateExpression = "SET Adults = :adults, Children = :children, IsConfirmed = :confirmed, UpdatedAt = :updatedAt",
                ConditionExpression = "attribute_exists(Id)",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":adults"] = new AttributeValue { N = request.Adults.ToString() },
                    [":children"] = new AttributeValue { N = request.Children.ToString() },
                    [":confirmed"] = new AttributeValue { BOOL = true },
                    [":updatedAt"] = new AttributeValue { S = DateTime.Now.ToString("o") }
                }
            };

            await _dynamoDb.UpdateItemAsync(updateRequest);
        }
    }
}
