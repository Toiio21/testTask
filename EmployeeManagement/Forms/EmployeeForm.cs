using System;
using System.Windows.Forms;
using EmployeeManagement.Models;

namespace EmployeeManagement.Forms
{
    /// <summary>
    /// Форма для добавления и редактирования данных сотрудника
    /// </summary>
    public partial class EmployeeForm : Form
    {
        private TextBox _firstNameTextBox;
        private TextBox _lastNameTextBox;
        private TextBox _middleNameTextBox;
        private DateTimePicker _dateOfBirthPicker;
        private TextBox _addressTextBox;
        private TextBox _departmentTextBox;
        private TextBox _aboutMeTextBox;
        private Button _saveButton;
        private Button _cancelButton;

        /// <summary>
        /// Объект сотрудника для редактирования
        /// </summary>
        public Employee Employee { get; private set; }

        /// <summary>
        /// Конструктор для добавления нового сотрудника
        /// </summary>
        public EmployeeForm()
        {
            Employee = new Employee();
            InitializeComponent();
            this.Text = "Добавить сотрудника";
        }

        /// <summary>
        /// Конструктор для редактирования существующего сотрудника
        /// </summary>
        /// <param name="employee">Сотрудник для редактирования</param>
        public EmployeeForm(Employee employee)
        {
            Employee = new Employee
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                MiddleName = employee.MiddleName,
                DateOfBirth = employee.DateOfBirth,
                Address = employee.Address,
                Department = employee.Department,
                AboutMe = employee.AboutMe,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
            
            InitializeComponent();
            LoadEmployeeData();
            this.Text = "Редактировать сотрудника";
        }

        /// <summary>
        /// Инициализация компонентов формы
        /// </summary>
        private void InitializeComponent()
        {
            // Настройка основных свойств формы
            this.Size = new System.Drawing.Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int labelWidth = 100;
            int textBoxWidth = 300;
            int currentY = 20;
            int spacing = 35;

            // Фамилия
            var lastNameLabel = new Label
            {
                Text = "Фамилия*:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _lastNameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 23),
                MaxLength = 100
            };

            currentY += spacing;

            // Имя
            var firstNameLabel = new Label
            {
                Text = "Имя*:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _firstNameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 23),
                MaxLength = 100
            };

            currentY += spacing;

            // Отчество
            var middleNameLabel = new Label
            {
                Text = "Отчество:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _middleNameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 23),
                MaxLength = 100
            };

            currentY += spacing;

            // Дата рождения
            var dateOfBirthLabel = new Label
            {
                Text = "Дата рождения*:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _dateOfBirthPicker = new DateTimePicker
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 23),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                MinDate = DateTime.Today.AddYears(-100)
            };

            currentY += spacing;

            // Адрес
            var addressLabel = new Label
            {
                Text = "Адрес:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _addressTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 23),
                MaxLength = 500
            };

            currentY += spacing;

            // Отдел
            var departmentLabel = new Label
            {
                Text = "Отдел:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _departmentTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 23),
                MaxLength = 200
            };

            currentY += spacing;

            // О себе
            var aboutMeLabel = new Label
            {
                Text = "О себе:",
                Location = new System.Drawing.Point(20, currentY),
                Size = new System.Drawing.Size(labelWidth, 23)
            };

            _aboutMeTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, currentY),
                Size = new System.Drawing.Size(textBoxWidth, 100),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 1000
            };

            currentY += 120;

            // Кнопка "Сохранить"
            _saveButton = new Button
            {
                Text = "Сохранить",
                Location = new System.Drawing.Point(250, currentY),
                Size = new System.Drawing.Size(90, 30)
            };
            _saveButton.Click += SaveButton_Click;

            // Кнопка "Отмена"
            _cancelButton = new Button
            {
                Text = "Отмена",
                Location = new System.Drawing.Point(350, currentY),
                Size = new System.Drawing.Size(90, 30)
            };
            _cancelButton.Click += CancelButton_Click;

            // Примечание об обязательных полях
            var requiredLabel = new Label
            {
                Text = "* - обязательные поля",
                Location = new System.Drawing.Point(20, currentY + 5),
                Size = new System.Drawing.Size(200, 20),
                ForeColor = System.Drawing.Color.Gray
            };

            // Добавление контролов на форму
            this.Controls.AddRange(new Control[]
            {
                lastNameLabel, _lastNameTextBox,
                firstNameLabel, _firstNameTextBox,
                middleNameLabel, _middleNameTextBox,
                dateOfBirthLabel, _dateOfBirthPicker,
                addressLabel, _addressTextBox,
                departmentLabel, _departmentTextBox,
                aboutMeLabel, _aboutMeTextBox,
                _saveButton, _cancelButton,
                requiredLabel
            });

            // Установка порядка табуляции
            _lastNameTextBox.TabIndex = 0;
            _firstNameTextBox.TabIndex = 1;
            _middleNameTextBox.TabIndex = 2;
            _dateOfBirthPicker.TabIndex = 3;
            _addressTextBox.TabIndex = 4;
            _departmentTextBox.TabIndex = 5;
            _aboutMeTextBox.TabIndex = 6;
            _saveButton.TabIndex = 7;
            _cancelButton.TabIndex = 8;

            // Установка кнопок по умолчанию
            this.AcceptButton = _saveButton;
            this.CancelButton = _cancelButton;
        }

        /// <summary>
        /// Загрузка данных сотрудника в форму
        /// </summary>
        private void LoadEmployeeData()
        {
            _firstNameTextBox.Text = Employee.FirstName;
            _lastNameTextBox.Text = Employee.LastName;
            _middleNameTextBox.Text = Employee.MiddleName;
            _dateOfBirthPicker.Value = Employee.DateOfBirth;
            _addressTextBox.Text = Employee.Address;
            _departmentTextBox.Text = Employee.Department;
            _aboutMeTextBox.Text = Employee.AboutMe;
        }

        /// <summary>
        /// Сохранение данных из формы в объект сотрудника
        /// </summary>
        private void SaveFormData()
        {
            Employee.FirstName = _firstNameTextBox.Text.Trim();
            Employee.LastName = _lastNameTextBox.Text.Trim();
            Employee.MiddleName = _middleNameTextBox.Text.Trim();
            Employee.DateOfBirth = _dateOfBirthPicker.Value.Date;
            Employee.Address = _addressTextBox.Text.Trim();
            Employee.Department = _departmentTextBox.Text.Trim();
            Employee.AboutMe = _aboutMeTextBox.Text.Trim();
        }

        /// <summary>
        /// Валидация данных формы
        /// </summary>
        /// <returns>True, если данные корректны</returns>
        private bool ValidateForm()
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(_firstNameTextBox.Text))
            {
                MessageBox.Show("Поле 'Имя' обязательно для заполнения.", 
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _firstNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(_lastNameTextBox.Text))
            {
                MessageBox.Show("Поле 'Фамилия' обязательно для заполнения.", 
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _lastNameTextBox.Focus();
                return false;
            }

            // Проверка даты рождения
            if (_dateOfBirthPicker.Value > DateTime.Today)
            {
                MessageBox.Show("Дата рождения не может быть в будущем.", 
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _dateOfBirthPicker.Focus();
                return false;
            }

            if (_dateOfBirthPicker.Value < DateTime.Today.AddYears(-100))
            {
                MessageBox.Show("Дата рождения не может быть более 100 лет назад.", 
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _dateOfBirthPicker.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить"
        /// </summary>
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                SaveFormData();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена"
        /// </summary>
        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}