using System.ComponentModel.DataAnnotations;
using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Forms
{
    /// <summary>
    /// Форма для добавления и редактирования данных сотрудника
    /// Form for adding and editing employee data
    /// </summary>
    public partial class EmployeeForm : Form
    {
        /// <summary>
        /// Сотрудник, с которым работает форма
        /// Employee being worked with in the form
        /// </summary>
        public Employee Employee { get; private set; }

        /// <summary>
        /// Флаг, указывающий на режим редактирования
        /// Flag indicating edit mode
        /// </summary>
        private readonly bool _isEditMode;

        /// <summary>
        /// Конструктор для создания нового сотрудника
        /// Constructor for creating new employee
        /// </summary>
        public EmployeeForm()
        {
            InitializeComponent();
            _isEditMode = false;
            Employee = new Employee();
            SetupForm();
        }

        /// <summary>
        /// Конструктор для редактирования существующего сотрудника
        /// Constructor for editing existing employee
        /// </summary>
        /// <param name="employee">Сотрудник для редактирования / Employee to edit</param>
        public EmployeeForm(Employee employee)
        {
            InitializeComponent();
            _isEditMode = true;
            Employee = new Employee
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                MiddleName = employee.MiddleName,
                BirthDate = employee.BirthDate,
                Address = employee.Address,
                Department = employee.Department,
                AboutMe = employee.AboutMe,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
            SetupForm();
            LoadEmployeeData();
        }

        /// <summary>
        /// Настройка формы
        /// Setup form
        /// </summary>
        private void SetupForm()
        {
            // Настройка заголовка формы
            // Setup form title
            this.Text = _isEditMode ? 
                "Редактирование сотрудника - Edit Employee" : 
                "Добавление сотрудника - Add Employee";

            // Настройка размеров и позиции формы
            // Setup form size and position
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Настройка DateTimePicker для даты рождения
            // Setup DateTimePicker for birth date
            dateTimePickerBirthDate.Format = DateTimePickerFormat.Short;
            dateTimePickerBirthDate.MaxDate = DateTime.Today.AddYears(-16); // Минимальный возраст 16 лет / Minimum age 16 years
            dateTimePickerBirthDate.MinDate = DateTime.Today.AddYears(-100); // Максимальный возраст 100 лет / Maximum age 100 years
            dateTimePickerBirthDate.Value = DateTime.Today.AddYears(-25); // По умолчанию 25 лет / Default 25 years old

            // Настройка многострочного текстового поля для "О себе"
            // Setup multiline text box for "About Me"
            textBoxAboutMe.Multiline = true;
            textBoxAboutMe.ScrollBars = ScrollBars.Vertical;
            textBoxAboutMe.AcceptsReturn = true;
            textBoxAboutMe.AcceptsTab = false;

            // Настройка обработчиков событий
            // Setup event handlers
            SetupEventHandlers();

            // Настройка валидации в реальном времени
            // Setup real-time validation
            SetupValidation();
        }

        /// <summary>
        /// Настройка обработчиков событий
        /// Setup event handlers
        /// </summary>
        private void SetupEventHandlers()
        {
            // Обработчики для кнопок
            // Button event handlers
            buttonSave.Click += ButtonSave_Click;
            buttonCancel.Click += ButtonCancel_Click;

            // Обработчики для валидации полей в реальном времени
            // Real-time field validation handlers
            textBoxFirstName.TextChanged += TextBox_TextChanged;
            textBoxLastName.TextChanged += TextBox_TextChanged;
            textBoxAddress.TextChanged += TextBox_TextChanged;
            textBoxDepartment.TextChanged += TextBox_TextChanged;
        }

        /// <summary>
        /// Настройка валидации
        /// Setup validation
        /// </summary>
        private void SetupValidation()
        {
            // Настройка подсказок для обязательных полей
            // Setup tooltips for required fields
            var toolTip = new ToolTip();
            toolTip.SetToolTip(textBoxFirstName, "Обязательное поле. Максимум 50 символов.");
            toolTip.SetToolTip(textBoxLastName, "Обязательное поле. Максимум 50 символов.");
            toolTip.SetToolTip(textBoxAddress, "Обязательное поле. Максимум 200 символов.");
            toolTip.SetToolTip(textBoxDepartment, "Обязательное поле. Максимум 100 символов.");
            toolTip.SetToolTip(textBoxMiddleName, "Необязательное поле. Максимум 50 символов.");
            toolTip.SetToolTip(textBoxAboutMe, "Необязательное поле. Максимум 1000 символов.");
        }

        /// <summary>
        /// Загрузка данных сотрудника в поля формы
        /// Load employee data into form fields
        /// </summary>
        private void LoadEmployeeData()
        {
            if (Employee == null) return;

            textBoxFirstName.Text = Employee.FirstName;
            textBoxLastName.Text = Employee.LastName;
            textBoxMiddleName.Text = Employee.MiddleName ?? string.Empty;
            dateTimePickerBirthDate.Value = Employee.BirthDate;
            textBoxAddress.Text = Employee.Address;
            textBoxDepartment.Text = Employee.Department;
            textBoxAboutMe.Text = Employee.AboutMe ?? string.Empty;
        }

        /// <summary>
        /// Сохранение данных из полей формы в объект сотрудника
        /// Save data from form fields to employee object
        /// </summary>
        private void SaveEmployeeData()
        {
            Employee.FirstName = textBoxFirstName.Text.Trim();
            Employee.LastName = textBoxLastName.Text.Trim();
            Employee.MiddleName = string.IsNullOrWhiteSpace(textBoxMiddleName.Text) ? null : textBoxMiddleName.Text.Trim();
            Employee.BirthDate = dateTimePickerBirthDate.Value.Date;
            Employee.Address = textBoxAddress.Text.Trim();
            Employee.Department = textBoxDepartment.Text.Trim();
            Employee.AboutMe = string.IsNullOrWhiteSpace(textBoxAboutMe.Text) ? null : textBoxAboutMe.Text.Trim();
            
            if (!_isEditMode)
            {
                Employee.CreatedAt = DateTime.Now;
            }
            Employee.UpdatedAt = DateTime.Now;
        }

        /// <summary>
        /// Валидация данных формы
        /// Validate form data
        /// </summary>
        /// <returns>True, если данные корректны / True if data is valid</returns>
        private bool ValidateForm()
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(Employee);

            // Сохраняем данные во временный объект для валидации
            // Save data to temporary object for validation
            var tempEmployee = new Employee();
            try
            {
                tempEmployee.FirstName = textBoxFirstName.Text.Trim();
                tempEmployee.LastName = textBoxLastName.Text.Trim();
                tempEmployee.MiddleName = string.IsNullOrWhiteSpace(textBoxMiddleName.Text) ? null : textBoxMiddleName.Text.Trim();
                tempEmployee.BirthDate = dateTimePickerBirthDate.Value.Date;
                tempEmployee.Address = textBoxAddress.Text.Trim();
                tempEmployee.Department = textBoxDepartment.Text.Trim();
                tempEmployee.AboutMe = string.IsNullOrWhiteSpace(textBoxAboutMe.Text) ? null : textBoxAboutMe.Text.Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в данных формы: {ex.Message}", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Выполняем валидацию с использованием Data Annotations
            // Perform validation using Data Annotations
            bool isValid = Validator.TryValidateObject(tempEmployee, new ValidationContext(tempEmployee), validationResults, true);

            // Дополнительные проверки
            // Additional validations
            if (string.IsNullOrWhiteSpace(tempEmployee.FirstName))
            {
                validationResults.Add(new ValidationResult("Имя обязательно для заполнения", new[] { "FirstName" }));
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(tempEmployee.LastName))
            {
                validationResults.Add(new ValidationResult("Фамилия обязательна для заполнения", new[] { "LastName" }));
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(tempEmployee.Address))
            {
                validationResults.Add(new ValidationResult("Адрес обязателен для заполнения", new[] { "Address" }));
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(tempEmployee.Department))
            {
                validationResults.Add(new ValidationResult("Отдел обязателен для заполнения", new[] { "Department" }));
                isValid = false;
            }

            // Проверка возраста
            // Age validation
            var age = DateTime.Today.Year - tempEmployee.BirthDate.Year;
            if (tempEmployee.BirthDate.Date > DateTime.Today.AddYears(-age)) age--;
            
            if (age < 16)
            {
                validationResults.Add(new ValidationResult("Возраст сотрудника должен быть не менее 16 лет", new[] { "BirthDate" }));
                isValid = false;
            }

            if (age > 100)
            {
                validationResults.Add(new ValidationResult("Возраст сотрудника не может превышать 100 лет", new[] { "BirthDate" }));
                isValid = false;
            }

            // Отображение ошибок валидации
            // Display validation errors
            if (!isValid)
            {
                var errorMessage = "Обнаружены следующие ошибки:\n\n";
                foreach (var error in validationResults)
                {
                    errorMessage += $"• {error.ErrorMessage}\n";
                }

                MessageBox.Show(errorMessage, "Ошибки валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return isValid;
        }

        /// <summary>
        /// Подсветка обязательных полей
        /// Highlight required fields
        /// </summary>
        private void HighlightRequiredFields()
        {
            // Сброс цветов всех полей
            // Reset colors for all fields
            textBoxFirstName.BackColor = SystemColors.Window;
            textBoxLastName.BackColor = SystemColors.Window;
            textBoxAddress.BackColor = SystemColors.Window;
            textBoxDepartment.BackColor = SystemColors.Window;

            // Подсветка пустых обязательных полей
            // Highlight empty required fields
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text))
                textBoxFirstName.BackColor = Color.LightPink;

            if (string.IsNullOrWhiteSpace(textBoxLastName.Text))
                textBoxLastName.BackColor = Color.LightPink;

            if (string.IsNullOrWhiteSpace(textBoxAddress.Text))
                textBoxAddress.BackColor = Color.LightPink;

            if (string.IsNullOrWhiteSpace(textBoxDepartment.Text))
                textBoxDepartment.BackColor = Color.LightPink;
        }

        #region Event Handlers / Обработчики событий

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить"
        /// Save button click handler
        /// </summary>
        private void ButtonSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Подсвечиваем обязательные поля
                // Highlight required fields
                HighlightRequiredFields();

                // Валидация данных
                // Validate data
                if (!ValidateForm())
                {
                    return;
                }

                // Сохранение данных
                // Save data
                SaveEmployeeData();

                // Закрытие формы с результатом OK
                // Close form with OK result
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена"
        /// Cancel button click handler
        /// </summary>
        private void ButtonCancel_Click(object? sender, EventArgs e)
        {
            // Закрытие формы с результатом Cancel
            // Close form with Cancel result
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Обработчик изменения текста в текстовых полях
        /// Text change handler for text boxes
        /// </summary>
        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            // Обновление подсветки обязательных полей при изменении текста
            // Update required field highlighting when text changes
            if (sender is TextBox textBox)
            {
                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.BackColor = SystemColors.Window;
                }
            }
        }

        #endregion
    }
}