namespace FitFinderWEB.FitFinderORM
{
    public interface IRepository<T>
    {
        bool Insert(T model);
        bool Update(T model);
        bool Delete(int id);

        T Select(int id);

        List<T> SelectAll<T>();

    }
}
