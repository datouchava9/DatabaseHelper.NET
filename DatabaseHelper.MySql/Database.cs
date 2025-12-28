using MySql.Data.MySqlClient;
using DatabaseHelper.Common;

namespace DatabaseHelper.MySql;

public class Database : CommonDatabase<MySqlConnection, MySqlCommand,MySqlDataReader,MySqlParameter>
{
    public Database(string connectionString) : base (connectionString)
    {

    }
}