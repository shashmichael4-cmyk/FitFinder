
namespace FitFinderWEB.FitFinderORM
{
    public class CityRepository : Repository, IRepository<CityModel>
    {
        public CityRepository()
        { 

        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
            string sql = $"DELETE FROM City WHERE Id = @Id", id;
            this.dbContext.openDb();
            return this.dbContext.Delete(sql) > 0;
        }

        public bool Insert(CityModel model)
        {
            throw new NotImplementedException();
            string sql = $"INSERT INTO City (Name, CountryId) VALUES (@Name, @CountryId)";


        }

        public CityModel Select(int id)
        {
            throw new NotImplementedException();
        }

        public List<CityModel> SelectAll<CityModel>()
        {
            throw new NotImplementedException();
        }

        public bool Update(CityModel model)
        {
            throw new NotImplementedException();
        }
    }
}
