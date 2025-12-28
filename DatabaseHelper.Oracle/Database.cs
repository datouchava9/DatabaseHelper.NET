using Oracle.ManagedDataAccess.Client;
using DatabaseHelper.Common;

namespace DatabaseHelper.Oracle;

public sealed class Database : CommonDatabase<OracleConnection,OracleCommand,OracleDataReader,OracleParameter>
{
    public Database(string connectionString) : base (connectionString)
    {
    
    }
}