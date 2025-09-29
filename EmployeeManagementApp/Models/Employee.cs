using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApp.Models
{
    /// <summary>
    /// Модель данных сотрудника
    /// Employee data model containing all required fields
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Уникальный идентификатор сотрудника
        /// Unique identifier for the employee
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя сотрудника
        /// Employee's first name
        /// </summary>
        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [StringLength(50, ErrorMessage = "Имя не должно превышать 50 символов")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Фамилия сотрудника
        /// Employee's last name
        /// </summary>
        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [StringLength(50, ErrorMessage = "Фамилия не должна превышать 50 символов")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Отчество сотрудника
        /// Employee's middle name (patronymic)
        /// </summary>
        [StringLength(50, ErrorMessage = "Отчество не должно превышать 50 символов")]
        public string? MiddleName { get; set; }

        /// <summary>
        /// Дата рождения сотрудника
        /// Employee's birth date
        /// </summary>
        [Required(ErrorMessage = "Дата рождения обязательна для заполнения")]
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Адрес проживания сотрудника
        /// Employee's residential address
        /// </summary>
        [Required(ErrorMessage = "Адрес обязателен для заполнения")]
        [StringLength(200, ErrorMessage = "Адрес не должен превышать 200 символов")]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Отдел, в котором работает сотрудник
        /// Department where the employee works
        /// </summary>
        [Required(ErrorMessage = "Отдел обязателен для заполнения")]
        [StringLength(100, ErrorMessage = "Название отдела не должно превышать 100 символов")]
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Информация о себе (свободное поле)
        /// About me information (free text field)
        /// </summary>
        [StringLength(1000, ErrorMessage = "Информация о себе не должна превышать 1000 символов")]
        public string? AboutMe { get; set; }

        /// <summary>
        /// Дата создания записи
        /// Record creation date
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Дата последнего обновления записи
        /// Last update date
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Возвращает полное имя сотрудника
        /// Returns the full name of the employee
        /// </summary>
        public string FullName
        {
            get
            {
                var fullName = $"{LastName} {FirstName}";
                if (!string.IsNullOrEmpty(MiddleName))
                {
                    fullName += $" {MiddleName}";
                }
                return fullName;
            }
        }

        /// <summary>
        /// Возвращает возраст сотрудника
        /// Returns the age of the employee
        /// </summary>
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}