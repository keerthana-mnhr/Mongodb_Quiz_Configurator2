using MongoDB.Bson;
using MongoDB.Driver;
using Quiz_Configurator.Models;

namespace Quiz_Configurator.Services;

public sealed class DataService
{
    private readonly IMongoCollection<QuestionPack> _questionPacks;
    private readonly IMongoCollection<Category> _categories;

    public DataService(IMongoDatabase database)
    {
        _questionPacks = database.GetCollection<QuestionPack>("questionPacks");
        _categories = database.GetCollection<Category>("categories");
    }

    public async Task InitializeAsync()
    {
        await _categories.Indexes.CreateOneAsync(new CreateIndexModel<Category>(
            Builders<Category>.IndexKeys.Ascending(category => category.Name),
            new CreateIndexOptions { Unique = true, Collation = new Collation("en", strength: CollationStrength.Primary) }));
        await _questionPacks.Indexes.CreateOneAsync(new CreateIndexModel<QuestionPack>(
            Builders<QuestionPack>.IndexKeys.Ascending(pack => pack.Name),
            new CreateIndexOptions { Unique = true, Collation = new Collation("en", strength: CollationStrength.Primary) }));
    }

    public Task<List<QuestionPack>> LoadPacksAsync() => _questionPacks.Find(Builders<QuestionPack>.Filter.Empty).ToListAsync();
    public Task<List<Category>> LoadCategoriesAsync() => _categories.Find(Builders<Category>.Filter.Empty).SortBy(category => category.Name).ToListAsync();

    public async Task SavePackAsync(QuestionPack pack)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pack.Name);
        pack.Category = null;

        if (!string.IsNullOrWhiteSpace(pack.Id))
        {
            var byId = await _questionPacks.Find(stored => stored.Id == pack.Id).FirstOrDefaultAsync();
            if (byId is not null)
            {
                await _questionPacks.ReplaceOneAsync(stored => stored.Id == pack.Id, pack);
                return;
            }
        }

        var byName = await _questionPacks.Find(stored => stored.Name == pack.Name).FirstOrDefaultAsync();
        if (byName is not null)
        {
            pack.Id = byName.Id;
            await _questionPacks.ReplaceOneAsync(stored => stored.Id == pack.Id, pack);
            return;
        }

        pack.Id = ObjectId.GenerateNewId().ToString();
        await _questionPacks.InsertOneAsync(pack);
    }

    public async Task DeletePackAsync(string packId) => await _questionPacks.DeleteOneAsync(pack => pack.Id == packId);

    public async Task SaveCategoryAsync(Category category)
    {
        category.Name = category.Name.Trim();
        ArgumentException.ThrowIfNullOrWhiteSpace(category.Name);
        if (string.IsNullOrWhiteSpace(category.Id))
            category.Id = ObjectId.GenerateNewId().ToString();
        await _categories.ReplaceOneAsync(stored => stored.Id == category.Id, category, new ReplaceOptions { IsUpsert = true });
    }

    public async Task DeleteCategoryAsync(string categoryName)
    {
        await _categories.DeleteOneAsync(category => category.Name == categoryName);
        await _questionPacks.UpdateManyAsync(pack => pack.CategoryName == categoryName,
            Builders<QuestionPack>.Update.Set(pack => pack.CategoryName, string.Empty));
    }
}
