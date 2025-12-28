using System.Data.Common;
using System.Data;

namespace DatabaseHelper.Common;

public interface IDatabase<out TConnection, TCommand,TDataReader, Tparameter> : IDisposable
{
    TConnection GetConnection();
    void OpenConnection();
    void CloseConnection();
    TCommand GetCommand(string commandText, CommandType commandType, params Tparameter[] parameters);
    TCommand GetCommand(string commandText, params Tparameter[] parameters);
    int ExecuteNonQuery(string commandText, CommandType commandType, params Tparameter[] parameters);
    int ExecuteNonQuery(string commandText, params Tparameter[] parameters);
    object? ExecuteScalar(string commandText, CommandType commandType, params Tparameter[] parameters);
    object? ExecuteScalar(string commandText, params Tparameter[] parameters);
    TDataReader ExecuteReader(string commandText, CommandType commandType, CommandBehavior behavior, params Tparameter[] parameters);
    TDataReader ExecuteReader(string commandText,CommandBehavior behavior, params Tparameter[] parameters);
    TDataReader ExecuteReader(string commandText, params Tparameter[] parameters);
    void BeginTransaction();
    void CommitTransaction();
    public void RollbackTransaction();
    DataTable GetTable(string commandText, CommandType commandType, params Tparameter[] parameters);
    DataTable GetTable(string commandText, params Tparameter[] parameters);
}
