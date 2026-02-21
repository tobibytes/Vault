using System.Data.Common;
using Microsoft.Data.Sqlite;

namespace KVSTORE
{
    enum Command
    {
        ADD, REMOVE, UPDATE, GET, LIST, INVALID
    }
    public class Store: IDisposable {
        private SqliteConnection connection;
        public Store(string? dbPath = null)
        {
            string resolvedPath = string.IsNullOrWhiteSpace(dbPath) ? GetDatabasePath() : dbPath;
            string? directory = Path.GetDirectoryName(resolvedPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            connection = new SqliteConnection($"Data Source={resolvedPath}");
            connection.Open();
            InitializeDatabase();
        }
        private void InitializeDatabase()
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
            CREATE TABLE IF NOT EXISTS store (
            id INT PRIMARY KEY,
            key TEXT UNIQUE,
            value TEXT
            )
            """;
            command.ExecuteNonQuery();
        }
        private string GetDatabasePath()
        {
            string homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string kvstoreDir = Path.Combine(homeDir, ".kvstore");
            if (!Directory.Exists(kvstoreDir))
            {
                Directory.CreateDirectory(kvstoreDir);
            }
            return Path.Combine(kvstoreDir, "store.db");
        }
        public int Add(string key, string value)
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
    INSERT INTO store (key, value)
    VALUES ($key, $value)
""";
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value);
            command.ExecuteNonQuery();

            Console.WriteLine($"Adding key: {key} with the value: {value} to the vault");
            return 0;
        }
        public int Remove(string key)
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
    DELETE FROM store
    WHERE key = $key
""";
            command.Parameters.AddWithValue("$key", key);
            command.ExecuteNonQuery();
            Console.WriteLine($"Removing key: key {key} from vault");
            return 0;
        }
        public int Update(string key, string value)
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
            UPDATE store
            SET value = $value
            WHERE key = $key
            """;
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value);
            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected == 0)
            {
                Console.WriteLine($"Key: {key} does not exist in db");
                return 0;
            }
            Console.WriteLine($"Updating key: {key} with the value: {value} in the vault");
            return 0;
        }
        public int Get(string key)
        {
using var command = connection.CreateCommand();
            command.CommandText = """
    SELECT value FROM store
    WHERE key = $key
""";
            command.Parameters.AddWithValue("$key", key);
            using var reader = command.ExecuteReader();
            string? value = null;
            while (reader.Read())
            {
                value = reader.GetString(0);
            }
            Console.WriteLine($"{value ?? "Key not found"}");
            return 0;
        }
        public int ListKeys()
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
            SELECT key FROM store
            ORDER BY key ASC
            """;
            using var reader = command.ExecuteReader();
            bool any = false;
            while (reader.Read())
            {
                any = true;
                Console.WriteLine(reader.GetString(0));
            }
            if (!any)
            {
                Console.WriteLine("(no keys)");
            }
            return 0;
        }
        public void Dispose()
        {
            connection?.Close();
            connection?.Dispose();
        }
        public int Run(string command, string[] args)
        {
            Command comm = Validate(command, args[1..]);
            if (comm == Command.INVALID)
            {
                Console.WriteLine($"Please enter a valid command, could not execute");
                return 0;
            }
            switch (comm)
            {
                case Command.ADD:
                    return Add(args[1], args[2]);
                case Command.REMOVE:
                    return Remove(args[1]);
                case Command.UPDATE:
                    return Update(args[1], args[2]);
                case Command.GET:
                    return Get(args[1]);
                case Command.LIST:
                    return ListKeys();
                default:
                    Console.WriteLine($"Please enter a valid command, could not execute");
                    return 0;

            }
        }
        private static Command Validate(string command, string[] args)
        {
            switch (command)
            {
                case "add":
                    if (args.Length == 2)
                    {
                        return Command.ADD;
                    }
                    break;
                case "remove":
                    if (args.Length == 1)
                    {
                        return Command.REMOVE;
                    }
                    break;
                case "update":
                    if (args.Length == 2)
                    {
                        return Command.UPDATE;
                    }
                    break;
                case "get":
                    if (args.Length == 1)
                    {
                        return Command.GET;
                    }
                    break;
                case "list":
                    if (args.Length == 0)
                    {
                        return Command.LIST;
                    }
                    break;
                default:
                    Console.WriteLine($"Please {command} is not a valid comand");
                    return Command.INVALID;
            }
            return Command.INVALID;
        }
    }
}