using System.Data;

namespace FitFinderWEB.FitFinderORM
{
    public interface IModelCreator<T>
    {
        T CreateModel(IDataReader reader);
    }
}
