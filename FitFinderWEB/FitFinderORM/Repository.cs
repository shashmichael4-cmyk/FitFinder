using FitFinderWEB.FitFinderORM.Creators;

namespace FitFinderWEB.FitFinderORM.DbContext

{
    public class Repository
    {
        protected DbContext dbContext;
        protected UOWModelCreators uOWModelCreators;
        public Repository(DbContext dbContext, UOWModelCreators uOWModelCreators) 
        { 
            this.dbContext = dbContext;
            this.uOWModelCreators = uOWModelCreators;
        }
    }
}
