using Microsoft.Data.SqlClient;
using DatabaseHelper.Common;

namespace DatabaseHelper.SqlServer;

public sealed class Database : CommonDatabase<SqlConnection,SqlCommand,SqlDataReader,SqlParameter>
{
    public Database(string connectionString) : base (connectionString)
    {

    }
}