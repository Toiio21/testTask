using System;

namespace EmployeeManagement.Models
{
    /// <summary>
    /// Модель данных сотрудника
    /// Содержит все необходимые поля для хранения информации о сотруднике
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Уникальный идентификатор сотрудника (первичный ключ)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя сотрудника
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Фамилия сотрудника
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Отчество сотрудника
        /// </summary>
        public string MiddleName { get; set; } = string.Empty;

        /// <summary>
        /// Дата рождения сотрудника
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Адрес проживания сотрудника
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Отдел, в котором работает сотрудник
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Поле для дополнительной информации о сотруднике
        /// </summary>
        public string AboutMe { get; set; } = string.Empty;

        /// <summary>
        /// Дата создания записи
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Дата последнего обновления записи
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Полное имя сотрудника (ФИО)
        /// </summary>
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        /// <summary>
        /// Возраст сотрудника
        /// </summary>
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}