using System;
using MySqlConnector;

namespace baseApp.src.shared.helpers;

public class MysqlVersionResolver
{
 public static Version DetectVersion(string connectionString)
    {
        using var conn = new MySqlConnection(connectionString);
        conn.Open();
        var raw = conn.ServerVersion;
        var clean = raw.Split('-')[0];
        return Version.Parse(clean);
    }
}