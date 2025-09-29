using System;
using System.Collections.Generic;
using System.Data.SQLite;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    /// <summary>
    /// Сервис для работы с данными сотрудников
    /// Реализует все CRUD операции для управления сотрудниками
    /// </summary>
    public class EmployeeService
    {
        private readonly DatabaseContext _dbContext;

        /// <summary>
        /// Конструктор сервиса сотрудников
        /// </summary>
        /// <param name="dbContext">Контекст базы данных</param>
        public EmployeeService(DatabaseContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        /// <summary>
        /// Получить всех сотрудников
        /// </summary>
        /// <returns>Список всех сотрудников</returns>
        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();
            
            try
            {
                using (var connection = _dbContext.CreateConnection())
                {
                    connection.Open();
                    
                    string query = @"
                        SELECT Id, FirstName, LastName, MiddleName, DateOfBirth, 
                               Address, Department, AboutMe, CreatedAt, UpdatedAt
                        FROM Employees 
                        ORDER BY LastName, FirstName";

                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(MapReaderToEmployee(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка сотрудников: {ex.Message}", ex);
            }

            return employees;
        }

        /// <summary>
        /// Получить сотрудника по ID
        /// </summary>
        /// <param name="id">ID сотрудника</param>
        /// <returns>Объект сотрудника или null, если не найден</returns>
        public Employee? GetEmployeeById(int id)
        {
            try
            {
                using (var connection = _dbContext.CreateConnection())
                {
                    connection.Open();
                    
                    string query = @"
                        SELECT Id, FirstName, LastName, MiddleName, DateOfBirth, 
                               Address, Department, AboutMe, CreatedAt, UpdatedAt
                        FROM Employees 
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapReaderToEmployee(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении сотрудника с ID {id}: {ex.Message}", ex);
            }

            return null;
        }

        /// <summary>
        /// Добавить нового сотрудника
        /// </summary>
        /// <param name="employee">Данные сотрудника</param>
        /// <returns>ID созданного сотрудника</returns>
        public int AddEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            ValidateEmployee(employee);

            try
            {
                using (var connection = _dbContext.CreateConnection())
                {
                    connection.Open();
                    
                    string query = @"
                        INSERT INTO Employees (FirstName, LastName, MiddleName, DateOfBirth, 
                                             Address, Department, AboutMe, CreatedAt, UpdatedAt)
                        VALUES (@FirstName, @LastName, @MiddleName, @DateOfBirth, 
                                @Address, @Department, @AboutMe, @CreatedAt, @UpdatedAt);
                        SELECT last_insert_rowid();";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        AddEmployeeParameters(command, employee);
                        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        
                        var result = command.ExecuteScalar();
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении сотрудника: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Обновить данные сотрудника
        /// </summary>
        /// <param name="employee">Обновленные данные сотрудника</param>
        /// <returns>True, если обновление прошло успешно</returns>
        public bool UpdateEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            ValidateEmployee(employee);

            try
            {
                using (var connection = _dbContext.CreateConnection())
                {
                    connection.Open();
                    
                    string query = @"
                        UPDATE Employees 
                        SET FirstName = @FirstName, LastName = @LastName, MiddleName = @MiddleName,
                            DateOfBirth = @DateOfBirth, Address = @Address, Department = @Department,
                            AboutMe = @AboutMe, UpdatedAt = @UpdatedAt
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        AddEmployeeParameters(command, employee);
                        command.Parameters.AddWithValue("@Id", employee.Id);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении сотрудника: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Удалить сотрудника
        /// </summary>
        /// <param name="id">ID сотрудника для удаления</param>
        /// <returns>True, если удаление прошло успешно</returns>
        public bool DeleteEmployee(int id)
        {
            try
            {
                using (var connection = _dbContext.CreateConnection())
                {
                    connection.Open();
                    
                    string query = "DELETE FROM Employees WHERE Id = @Id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении сотрудника: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Поиск сотрудников по фамилии или отделу
        /// </summary>
        /// <param name="searchTerm">Поисковый запрос</param>
        /// <returns>Список найденных сотрудников</returns>
        public List<Employee> SearchEmployees(string searchTerm)
        {
            var employees = new List<Employee>();
            
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllEmployees();

            try
            {
                using (var connection = _dbContext.CreateConnection())
                {
                    connection.Open();
                    
                    string query = @"
                        SELECT Id, FirstName, LastName, MiddleName, DateOfBirth, 
                               Address, Department, AboutMe, CreatedAt, UpdatedAt
                        FROM Employees 
                        WHERE LastName LIKE @SearchTerm 
                           OR FirstName LIKE @SearchTerm 
                           OR Department LIKE @SearchTerm
                        ORDER BY LastName, FirstName";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employees.Add(MapReaderToEmployee(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при поиске сотрудников: {ex.Message}", ex);
            }

            return employees;
        }

        /// <summary>
        /// Преобразовать данные из SQLiteDataReader в объект Employee
        /// </summary>
        /// <param name="reader">Объект для чтения данных из базы</param>
        /// <returns>Объект сотрудника</returns>
        private Employee MapReaderToEmployee(SQLiteDataReader reader)
        {
            return new Employee
            {
                Id = reader.GetInt32("Id"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                MiddleName = reader.IsDBNull("MiddleName") ? string.Empty : reader.GetString("MiddleName"),
                DateOfBirth = reader.GetDateTime("DateOfBirth"),
                Address = reader.IsDBNull("Address") ? string.Empty : reader.GetString("Address"),
                Department = reader.IsDBNull("Department") ? string.Empty : reader.GetString("Department"),
                AboutMe = reader.IsDBNull("AboutMe") ? string.Empty : reader.GetString("AboutMe"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                UpdatedAt = reader.GetDateTime("UpdatedAt")
            };
        }

        /// <summary>
        /// Добавить параметры сотрудника в команду SQL
        /// </summary>
        /// <param name="command">SQL команда</param>
        /// <param name="employee">Объект сотрудника</param>
        private void AddEmployeeParameters(SQLiteCommand command, Employee employee)
        {
            command.Parameters.AddWithValue("@FirstName", employee.FirstName);
            command.Parameters.AddWithValue("@LastName", employee.LastName);
            command.Parameters.AddWithValue("@MiddleName", string.IsNullOrEmpty(employee.MiddleName) ? DBNull.Value : employee.MiddleName);
            command.Parameters.AddWithValue("@DateOfBirth", employee.DateOfBirth);
            command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(employee.Address) ? DBNull.Value : employee.Address);
            command.Parameters.AddWithValue("@Department", string.IsNullOrEmpty(employee.Department) ? DBNull.Value : employee.Department);
            command.Parameters.AddWithValue("@AboutMe", string.IsNullOrEmpty(employee.AboutMe) ? DBNull.Value : employee.AboutMe);
        }

        /// <summary>
        /// Валидация данных сотрудника
        /// </summary>
        /// <param name="employee">Объект сотрудника для валидации</param>
        private void ValidateEmployee(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.FirstName))
                throw new ArgumentException("Имя сотрудника обязательно для заполнения");

            if (string.IsNullOrWhiteSpace(employee.LastName))
                throw new ArgumentException("Фамилия сотрудника обязательна для заполнения");

            if (employee.DateOfBirth > DateTime.Today)
                throw new ArgumentException("Дата рождения не может быть в будущем");

            if (employee.DateOfBirth < DateTime.Today.AddYears(-100))
                throw new ArgumentException("Дата рождения не может быть более 100 лет назад");
        }
    }
}