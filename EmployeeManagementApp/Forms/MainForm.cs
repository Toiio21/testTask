using System.ComponentModel;
using EmployeeManagementApp.Data;
using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Forms
{
    /// <summary>
    /// Главная форма приложения для управления сотрудниками
    /// Main application form for employee management
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Контекст базы данных для работы с сотрудниками
        /// Database context for employee operations
        /// </summary>
        private readonly EmployeeContext _context;

        /// <summary>
        /// Список сотрудников для отображения в DataGridView
        /// Employee list for DataGridView display
        /// </summary>
        private BindingList<Employee> _employees;

        /// <summary>
        /// Конструктор главной формы
        /// Main form constructor
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            
            // Инициализация контекста базы данных
            // Initialize database context
            _context = new EmployeeContext();
            
            // Инициализация базы данных
            // Initialize database
            _context.InitializeDatabase();
            
            // Инициализация списка сотрудников
            // Initialize employee list
            _employees = new BindingList<Employee>();
            
            // Настройка формы
            // Configure form
            SetupForm();
            
            // Загрузка данных
            // Load data
            LoadEmployees();
        }

        /// <summary>
        /// Настройка внешнего вида и поведения формы
        /// Configure form appearance and behavior
        /// </summary>
        private void SetupForm()
        {
            // Настройка заголовка и размеров формы
            // Configure form title and size
            this.Text = "Управление сотрудниками - Employee Management";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 500);

            // Настройка DataGridView для отображения списка сотрудников
            // Configure DataGridView for employee list display
            dataGridViewEmployees.AutoGenerateColumns = false;
            dataGridViewEmployees.AllowUserToAddRows = false;
            dataGridViewEmployees.AllowUserToDeleteRows = false;
            dataGridViewEmployees.ReadOnly = true;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.MultiSelect = false;

            // Настройка колонок DataGridView
            // Configure DataGridView columns
            SetupDataGridViewColumns();

            // Привязка данных к DataGridView
            // Bind data to DataGridView
            dataGridViewEmployees.DataSource = _employees;

            // Настройка обработчиков событий
            // Configure event handlers
            SetupEventHandlers();
        }

        /// <summary>
        /// Настройка колонок DataGridView
        /// Configure DataGridView columns
        /// </summary>
        private void SetupDataGridViewColumns()
        {
            // Очищаем существующие колонки
            // Clear existing columns
            dataGridViewEmployees.Columns.Clear();

            // Добавляем колонки
            // Add columns
            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50,
                Visible = false
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Полное имя / Full Name",
                DataPropertyName = "FullName",
                Width = 200,
                ReadOnly = true
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BirthDate",
                HeaderText = "Дата рождения / Birth Date",
                DataPropertyName = "BirthDate",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Age",
                HeaderText = "Возраст / Age",
                DataPropertyName = "Age",
                Width = 80,
                ReadOnly = true
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Department",
                HeaderText = "Отдел / Department",
                DataPropertyName = "Department",
                Width = 150
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Address",
                HeaderText = "Адрес / Address",
                DataPropertyName = "Address",
                Width = 250
            });
        }

        /// <summary>
        /// Настройка обработчиков событий
        /// Configure event handlers
        /// </summary>
        private void SetupEventHandlers()
        {
            // Обработчики для кнопок
            // Button event handlers
            buttonAdd.Click += ButtonAdd_Click;
            buttonEdit.Click += ButtonEdit_Click;
            buttonDelete.Click += ButtonDelete_Click;
            buttonRefresh.Click += ButtonRefresh_Click;

            // Обработчик для двойного клика по строке в DataGridView
            // Double-click handler for DataGridView row
            dataGridViewEmployees.CellDoubleClick += DataGridViewEmployees_CellDoubleClick;

            // Обработчик изменения выбора в DataGridView
            // Selection change handler for DataGridView
            dataGridViewEmployees.SelectionChanged += DataGridViewEmployees_SelectionChanged;

            // Обработчик закрытия формы
            // Form closing handler
            this.FormClosing += MainForm_FormClosing;
        }

        /// <summary>
        /// Загрузка списка сотрудников из базы данных
        /// Load employee list from database
        /// </summary>
        private void LoadEmployees()
        {
            try
            {
                // Очищаем текущий список
                // Clear current list
                _employees.Clear();

                // Загружаем сотрудников из базы данных
                // Load employees from database
                var employees = _context.Employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToList();

                // Добавляем сотрудников в список для отображения
                // Add employees to display list
                foreach (var employee in employees)
                {
                    _employees.Add(employee);
                }

                // Обновляем состояние кнопок
                // Update button states
                UpdateButtonStates();

                // Обновляем строку состояния
                // Update status bar
                toolStripStatusLabelCount.Text = $"Всего сотрудников: {_employees.Count}";
            }
            catch (Exception ex)
            {
                // Отображение ошибки пользователю
                // Display error to user
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обновление состояния кнопок в зависимости от выбранного элемента
        /// Update button states based on selected item
        /// </summary>
        private void UpdateButtonStates()
        {
            bool hasSelection = dataGridViewEmployees.SelectedRows.Count > 0;
            buttonEdit.Enabled = hasSelection;
            buttonDelete.Enabled = hasSelection;
        }

        /// <summary>
        /// Получение выбранного сотрудника
        /// Get selected employee
        /// </summary>
        /// <returns>Выбранный сотрудник или null / Selected employee or null</returns>
        private Employee? GetSelectedEmployee()
        {
            if (dataGridViewEmployees.SelectedRows.Count > 0)
            {
                return dataGridViewEmployees.SelectedRows[0].DataBoundItem as Employee;
            }
            return null;
        }

        #region Event Handlers / Обработчики событий

        /// <summary>
        /// Обработчик нажатия кнопки "Добавить"
        /// Add button click handler
        /// </summary>
        private void ButtonAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                // Открываем форму для добавления нового сотрудника
                // Open form for adding new employee
                using (var employeeForm = new EmployeeForm())
                {
                    if (employeeForm.ShowDialog() == DialogResult.OK)
                    {
                        // Добавляем нового сотрудника в базу данных
                        // Add new employee to database
                        var newEmployee = employeeForm.Employee;
                        _context.Employees.Add(newEmployee);
                        _context.SaveChanges();

                        // Обновляем список
                        // Refresh list
                        LoadEmployees();

                        MessageBox.Show("Сотрудник успешно добавлен!", "Успех", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления сотрудника: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Редактировать"
        /// Edit button click handler
        /// </summary>
        private void ButtonEdit_Click(object? sender, EventArgs e)
        {
            EditSelectedEmployee();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Удалить"
        /// Delete button click handler
        /// </summary>
        private void ButtonDelete_Click(object? sender, EventArgs e)
        {
            DeleteSelectedEmployee();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Обновить"
        /// Refresh button click handler
        /// </summary>
        private void ButtonRefresh_Click(object? sender, EventArgs e)
        {
            LoadEmployees();
        }

        /// <summary>
        /// Обработчик двойного клика по строке в DataGridView
        /// DataGridView row double-click handler
        /// </summary>
        private void DataGridViewEmployees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedEmployee();
            }
        }

        /// <summary>
        /// Обработчик изменения выбора в DataGridView
        /// DataGridView selection change handler
        /// </summary>
        private void DataGridViewEmployees_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        /// <summary>
        /// Обработчик закрытия формы
        /// Form closing handler
        /// </summary>
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Освобождаем ресурсы базы данных
            // Dispose database resources
            _context?.Dispose();
        }

        #endregion

        #region Helper Methods / Вспомогательные методы

        /// <summary>
        /// Редактирование выбранного сотрудника
        /// Edit selected employee
        /// </summary>
        private void EditSelectedEmployee()
        {
            var selectedEmployee = GetSelectedEmployee();
            if (selectedEmployee == null) return;

            try
            {
                // Открываем форму для редактирования сотрудника
                // Open form for editing employee
                using (var employeeForm = new EmployeeForm(selectedEmployee))
                {
                    if (employeeForm.ShowDialog() == DialogResult.OK)
                    {
                        // Обновляем данные сотрудника в базе данных
                        // Update employee data in database
                        var updatedEmployee = employeeForm.Employee;
                        
                        // Находим сотрудника в контексте и обновляем его данные
                        // Find employee in context and update data
                        var existingEmployee = _context.Employees.Find(updatedEmployee.Id);
                        if (existingEmployee != null)
                        {
                            existingEmployee.FirstName = updatedEmployee.FirstName;
                            existingEmployee.LastName = updatedEmployee.LastName;
                            existingEmployee.MiddleName = updatedEmployee.MiddleName;
                            existingEmployee.BirthDate = updatedEmployee.BirthDate;
                            existingEmployee.Address = updatedEmployee.Address;
                            existingEmployee.Department = updatedEmployee.Department;
                            existingEmployee.AboutMe = updatedEmployee.AboutMe;
                            existingEmployee.UpdatedAt = DateTime.Now;

                            _context.SaveChanges();

                            // Обновляем список
                            // Refresh list
                            LoadEmployees();

                            MessageBox.Show("Данные сотрудника успешно обновлены!", "Успех", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка редактирования сотрудника: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Удаление выбранного сотрудника
        /// Delete selected employee
        /// </summary>
        private void DeleteSelectedEmployee()
        {
            var selectedEmployee = GetSelectedEmployee();
            if (selectedEmployee == null) return;

            try
            {
                // Подтверждение удаления
                // Confirm deletion
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить сотрудника {selectedEmployee.FullName}?\n\n" +
                    "Это действие нельзя отменить!",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Удаляем сотрудника из базы данных
                    // Remove employee from database
                    var employeeToDelete = _context.Employees.Find(selectedEmployee.Id);
                    if (employeeToDelete != null)
                    {
                        _context.Employees.Remove(employeeToDelete);
                        _context.SaveChanges();

                        // Обновляем список
                        // Refresh list
                        LoadEmployees();

                        MessageBox.Show("Сотрудник успешно удален!", "Успех", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления сотрудника: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}