using MongoDB.Bson;
using MongoDB.Driver;
using Quiz_Configurator.Models;
using System.Linq.Expressions;
using System.Runtime.Serialization;


namespace Quiz_Configurator.Services
{
    public class DataService
    {
        private readonly IMongoCollection<QuestionPack> _questionPacks;
        private readonly IMongoCollection<Category> _categories;

       public DataService(IMongoDatabase database)
        {
            _questionPacks = database.GetCollection<QuestionPack>("questionPacks");
            _categories = database.GetCollection<Category>("categories");
        }
            
        public async Task SavePackAsync(QuestionPack pack)
        {
            try
            {

                pack.Category = null;

                if (string.IsNullOrWhiteSpace(pack.Id))
                {
                    var existingByName = await _questionPacks
                        .Find(p => p.Name == pack.Name)
                        .FirstOrDefaultAsync();

                    if (existingByName != null)
                    {
                        throw new InvalidOperationException($"A pack with the name '{pack.Name}' already exists.");
                    }

                    pack.Id = ObjectId.GenerateNewId().ToString();
                    await _questionPacks.InsertOneAsync(pack);
                    return;

                }
                var filter = Builders<QuestionPack>.Filter.Eq(p => p.Id, pack.Id);
                var result = await _questionPacks.ReplaceOneAsync(filter, pack, new ReplaceOptions { IsUpsert = false });

                if (result.MatchedCount == 0)
                {
                    throw new InvalidOperationException("Question Pack not found");
                }


            }
            catch (MongoWriteException ex)
            {
                throw new InvalidOperationException($"Failed to save the Pack: {ex.Message}", ex);
            }
        }

        public async Task AddQuestionToPackAsync(string packId, Question question)
        {
            try
            {
                var filter = Builders<QuestionPack>.Filter.Eq(p => p.Id, packId);
                var update = Builders<QuestionPack>.Update.Push(p => p.Questions, question).Set(p => p.Category, null);
                var result = await _questionPacks.UpdateOneAsync(filter, update);
                if (result.MatchedCount == 0)
                {
                    throw new InvalidOperationException("Question Pack not found.");
                }

            }

            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to add question to pack: {ex.Message}", ex);
            }
        }

        public async Task UpdateQuestionInPackAsync(string packId, Question oldQuestion, Question newQuestion)
        {
            try
            {
              var pack=await _questionPacks.Find(p => p.Id == packId).FirstOrDefaultAsync();
                if (pack == null)
                {
                    throw new InvalidOperationException("Question pack not found.");
                }
                var questionIndex = pack.Questions.FindIndex(q =>
                    q.Query == oldQuestion.Query &&
                    q.CorrectAnswer == oldQuestion.CorrectAnswer);
                if (questionIndex >=0)
                {
                    pack.Questions[questionIndex] = newQuestion;
                }
                else
                {
                    pack.Questions.Add(newQuestion);
                }
               
                pack.Category = null;
                var filter = Builders<QuestionPack>.Filter.Eq(p => p.Id, packId);
                await _questionPacks.ReplaceOneAsync(filter, pack);
               


            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to update question in pack: {ex.Message}", ex);
            }
        }

        public async Task RemoveQuestionFromPackAsync(string packId, Question question)
        {
            try
            {
                var pack = await _questionPacks.Find(p => p.Id == packId).FirstOrDefaultAsync();
                if (pack == null)
                {
                    throw new InvalidOperationException("Question pack not found.");
                }

                var questionToRemove = pack.Questions.FirstOrDefault(q =>
                    q.Query == question.Query &&
                    q.CorrectAnswer == question.CorrectAnswer);

                if (questionToRemove != null)
                {
                    pack.Questions.Remove(questionToRemove);
                }

                pack.Category = null;

                var filter = Builders<QuestionPack>.Filter.Eq(p => p.Id, packId);
                await _questionPacks.ReplaceOneAsync(filter, pack);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to remove question from pack: {ex.Message}", ex);
            }
        }

        private async Task AddOrUpdatePackAsync(QuestionPack pack)
        {


            pack.Category = null;

            if (string.IsNullOrWhiteSpace(pack.Id))
            {
                pack.Id = ObjectId.GenerateNewId().ToString();
                await _questionPacks.InsertOneAsync(pack);
                return;
            }
            var filter = Builders<QuestionPack>.Filter.Eq(p => p.Id, pack.Id);
            await _questionPacks.ReplaceOneAsync(filter, pack, new ReplaceOptions { IsUpsert = true });
        
        }
             

        public async Task<List<QuestionPack>> LoadPacksAsync()
        {
           return await _questionPacks.Find(_ => true).ToListAsync();
        }

        public async Task DeletePackAsync(string packName)
        {
           await _questionPacks.DeleteOneAsync(p => p.Name == packName);
        }

       
        public void SavePack(QuestionPack pack)
        {
            AddOrUpdatePackAsync(pack).GetAwaiter().GetResult();    
        }

        public async Task<List<Category>> LoadCategoriesAsync()
        {
            return await _categories.Find(Builders<Category>.Filter.Empty).ToListAsync();
        }

        public async Task SaveCategoryAsync(Category category)
        {
            try
            {
               
                if (string.IsNullOrWhiteSpace(category.Id))
                {
                    var existingCategory = await _categories
                        .Find(c => c.Name == category.Name)
                        .FirstOrDefaultAsync();

                    if (existingCategory != null)
                    {
                        throw new InvalidOperationException($"A category with the name '{category.Name}' already exists.");
                    }

                   category.Id = ObjectId.GenerateNewId().ToString();
                    await _categories.InsertOneAsync(category);
                    return;
                }
                var filter = Builders<Category>.Filter.Eq(c => c.Id, category.Id);
                var result = await _categories.ReplaceOneAsync(filter, category, new ReplaceOptions { IsUpsert = false });

               if(result.MatchedCount == 0)
               {
                   throw new InvalidOperationException("The category was not found.");
               }
            }
            catch (MongoWriteException ex)
            {
                
                throw new InvalidOperationException($"Failed to save the category: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
        }
    }
}