using System;
using System.Data.SQLite;
using System.IO;

namespace EmployeeManagement.Data
{
    /// <summary>
    /// Контекст базы данных для работы с SQLite
    /// Обеспечивает подключение к базе данных и инициализацию схемы
    /// </summary>
    public class DatabaseContext
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        /// <summary>
        /// Конструктор контекста базы данных
        /// </summary>
        public DatabaseContext()
        {
            // Создаем базу данных в папке приложения
            _databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees.db");
            _connectionString = $"Data Source={_databasePath};Version=3;";
            
            // Инициализируем базу данных при первом запуске
            InitializeDatabase();
        }

        /// <summary>
        /// Получить строку подключения к базе данных
        /// </summary>
        public string ConnectionString => _connectionString;

        /// <summary>
        /// Создать новое подключение к базе данных
        /// </summary>
        /// <returns>Объект подключения SQLite</returns>
        public SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(_connectionString);
        }

        /// <summary>
        /// Инициализация базы данных - создание таблиц при первом запуске
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                // Создаем файл базы данных, если он не существует
                if (!File.Exists(_databasePath))
                {
                    SQLiteConnection.CreateFile(_databasePath);
                }

                // Создаем таблицу сотрудников
                using (var connection = CreateConnection())
                {
                    connection.Open();
                    
                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS Employees (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FirstName TEXT NOT NULL,
                            LastName TEXT NOT NULL,
                            MiddleName TEXT,
                            DateOfBirth DATE NOT NULL,
                            Address TEXT,
                            Department TEXT,
                            AboutMe TEXT,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                            UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        );";

                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Создаем индексы для оптимизации поиска
                    string createIndexQuery = @"
                        CREATE INDEX IF NOT EXISTS idx_employee_name 
                        ON Employees (LastName, FirstName);
                        
                        CREATE INDEX IF NOT EXISTS idx_employee_department 
                        ON Employees (Department);";

                    using (var command = new SQLiteCommand(createIndexQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при инициализации базы данных: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Проверить подключение к базе данных
        /// </summary>
        /// <returns>True, если подключение успешно</returns>
        public bool TestConnection()
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    connection.Open();
                    return connection.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}