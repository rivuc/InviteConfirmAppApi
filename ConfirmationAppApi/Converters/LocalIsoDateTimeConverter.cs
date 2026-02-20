using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System.Globalization;

namespace ConfirmationAppApi.Converters
{
    public class LocalIsoDateTimeConverter : IPropertyConverter
    {
        public DynamoDBEntry? ToEntry(object value)
        {
            if (value == null)
                return null;

            var dateTime = (DateTime)value;
            return new Primitive(dateTime.ToString("o"));
        }

        public object? FromEntry(DynamoDBEntry entry)
        {
            if (entry == null || entry is DynamoDBNull)
                return null;

            if (entry is Primitive { Value: string s } && !string.IsNullOrWhiteSpace(s))
                {
                    return DateTime.Parse(
                    s,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind);
            }

            return null;
        }
    }
}
