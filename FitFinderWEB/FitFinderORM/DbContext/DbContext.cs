using System.Data.OleDb;
using System.Data;

namespace FitFinderWEB.FitFinderORM.DbContext
{
    public class DbContext : IDbContext
    {

        OleDbConnection dbConnection;    //יוצר קשר עם מסד נתונים Access
        OleDbCommand dbCommand;          //מבצע פעולות על מסד נתונים Access
        OleDbTransaction dbTransaction;

        public DbContext()
        {
            dbConnection = new OleDbConnection();
            dbConnection.ConnectionString = @"";
            dbCommand = new OleDbCommand();
            dbCommand.Connection = dbConnection;
        }


        public void BeginTransaction()
        {
            dbTransaction = dbConnection.BeginTransaction();
        }

        public void closeDb()
        {
            dbConnection.Close();
        }

        public void Commit()
        {
            if (dbTransaction == null)
                dbTransaction = dbConnection.BeginTransaction();
            dbTransaction.Commit();
        }

        public int Delete(string sql)
        {
            return ChangeDb(sql);
        }

        public int Insert(string sql)
        {
            return ChangeDb(sql);
        }

        public void openDb()
        {
            dbConnection.Open();
        }

        public IDataReader Read(string sql)
        {
            dbCommand.CommandText = sql;
            return dbCommand.ExecuteReader();
        }



        public void Rollback()
        {
            if (dbTransaction == null)
                dbTransaction = dbConnection.BeginTransaction();
            dbTransaction.Rollback();
        }

        public int Update(string sql)
        {
            return ChangeDb(sql);
        }

        private int ChangeDb(string sql)
        {
            dbCommand.CommandText = sql;
            return dbCommand.ExecuteNonQuery();

        }
        public void AddParameter(string parameterName, object value)
        {
            OleDbParameter parameter = new OleDbParameter(parameterName, value);
            this.dbCommand.Parameters.Add(parameter);

        }
    }
}