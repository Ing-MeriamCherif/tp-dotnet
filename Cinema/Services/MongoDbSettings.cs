namespace Cinema.Services;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string ReviewsCollection { get; set; } = "reviews";
}
