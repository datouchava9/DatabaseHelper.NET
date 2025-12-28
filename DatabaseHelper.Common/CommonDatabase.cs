using System.Data;
using System.Data.Common;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace DatabaseHelper.Common;


public abstract class CommonDatabase<TConnection, TCommand, TDataReader,TParameter> : IDatabase<TConnection, TCommand, TDataReader, TParameter>
    where TConnection : class, IDbConnection, new()
    where TCommand : class, IDbCommand  
    where TDataReader : class, IDataReader
    where TParameter : class, IDbDataParameter, new()
{
    private readonly string? _connectionString;
    private bool _disposed;
    private TConnection? _connection;
    private IDbTransaction? _transaction;

    protected CommonDatabase(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString, nameof(connectionString));
        _connectionString = connectionString;
    }

    public TConnection GetConnection()
    {
        ThrowIfDisposed();
        return _connection ??= CreateNewConnection();
    }

    public void OpenConnection()
    {
        ThrowIfDisposed();
        var connection = GetConnection();
        if (connection.State != ConnectionState.Open) 
            connection.Open();
    }

    public void CloseConnection()
    {
        ThrowIfDisposed();
        if (_connection?.State != ConnectionState.Closed) 
            _connection!.Close();
    }

    public TCommand GetCommand(string commandText, CommandType commandType, params TParameter[] parameters)
    {
        ThrowIfDisposed();
        TCommand command = (TCommand)GetConnection().CreateCommand();
        command.CommandText = commandText;
        command.CommandType = commandType;
        command.Transaction = _transaction;
        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }

        return command;
    }

    public TCommand GetCommand(string commandText, params TParameter[] parameters)
        => GetCommand(commandText, CommandType.Text, parameters);

    public int ExecuteNonQuery(string commandText, CommandType commandType, params TParameter[] parameters)
    {
        ThrowIfDisposed();
        var command = GetCommand(commandText, commandType, parameters);
        OpenConnection();
        return command.ExecuteNonQuery();
    }

    public int ExecuteNonQuery(string commandText, params TParameter[] parameters)
        => ExecuteNonQuery(commandText, CommandType.Text, parameters);

    public object? ExecuteScalar(string commandText, CommandType commandType, params TParameter[] parameters)
    {
        ThrowIfDisposed();
        var command = GetCommand(commandText, commandType, parameters);
        OpenConnection();
        return command.ExecuteScalar();
    }

    public object? ExecuteScalar(string commandText, params TParameter[] parameters)
        => ExecuteScalar(commandText, CommandType.Text, parameters);

    public TDataReader ExecuteReader(string commandText, CommandType commandType, CommandBehavior behavior, params TParameter[] parameters)
    {
        ThrowIfDisposed();
        TCommand command = GetCommand(commandText, commandType, parameters);
        OpenConnection();
        TDataReader reader = (TDataReader)command.ExecuteReader();
        return reader;
    }

    public TDataReader ExecuteReader(string commandText, params TParameter[] parameters)
        => (TDataReader)ExecuteReader(commandText, CommandType.Text,CommandBehavior.Default ,parameters);

    public TDataReader ExecuteReader(string commandText, CommandBehavior behavior, params TParameter[] parameters)
        => (TDataReader)ExecuteReader(commandText, CommandType.Text, behavior,parameters);
    public void BeginTransaction()
    {
        ThrowIfDisposed();
        if (_transaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }
        OpenConnection();
        _transaction = _connection?.BeginTransaction();
    }

    public void CommitTransaction()
    {
        TransactionHandler(() => _transaction!.Commit());
    }

    public void RollbackTransaction()
    {
        TransactionHandler(() => _transaction!.Rollback());
    }

    public DataTable GetTable(string commandText, CommandType commandType, params TParameter[] parameters)
    {
        ThrowIfDisposed();
        DataTable dataTable = new();
        var reader = ExecuteReader(commandText, commandType, CommandBehavior.Default, parameters);
        dataTable.Load(reader);

        return dataTable;
    }

    public DataTable GetTable(string commandText, params TParameter[] parameters)
        => GetTable(commandText, CommandType.Text, parameters);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void TransactionHandler(Action action)
    {
        ThrowIfDisposed();
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction in progress.");
        }
        action();
        _transaction.Dispose();
        _transaction = null;
    }

    private TConnection CreateNewConnection()
    {
        TConnection connection = new TConnection();
        connection.ConnectionString = _connectionString;
        return connection;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CommonDatabase<TConnection,TCommand,TDataReader,TParameter>));
    }

    private void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            _transaction?.Dispose();
            _connection?.Dispose();
            _transaction = null;
            _connection = null;
        }

        _disposed = true;
    }

    ~CommonDatabase()
    {
        Dispose(false);
    }
}