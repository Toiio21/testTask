using System;
using System.Linq;
using System.Windows.Forms;
using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Services;

namespace EmployeeManagement.Forms
{
    /// <summary>
    /// Главная форма приложения для управления сотрудниками
    /// Содержит список сотрудников и кнопки для управления
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly EmployeeService _employeeService;
        private DataGridView _employeesGrid;
        private TextBox _searchTextBox;
        private Button _addButton;
        private Button _editButton;
        private Button _deleteButton;
        private Button _searchButton;
        private Label _statusLabel;

        /// <summary>
        /// Конструктор главной формы
        /// </summary>
        public MainForm()
        {
            // Инициализируем сервис для работы с данными
            var dbContext = new DatabaseContext();
            _employeeService = new EmployeeService(dbContext);
            
            InitializeComponent();
            LoadEmployees();
        }

        /// <summary>
        /// Инициализация компонентов формы
        /// </summary>
        private void InitializeComponent()
        {
            // Настройка основных свойств формы
            this.Text = "Управление сотрудниками";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(800, 500);

            // Создание и настройка DataGridView для отображения списка сотрудников
            _employeesGrid = new DataGridView
            {
                Location = new System.Drawing.Point(12, 50),
                Size = new System.Drawing.Size(960, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            // Настройка колонок DataGridView
            SetupGridColumns();

            // Обработчик двойного клика для редактирования
            _employeesGrid.CellDoubleClick += EmployeesGrid_CellDoubleClick;
            _employeesGrid.SelectionChanged += EmployeesGrid_SelectionChanged;

            // Поле поиска
            var searchLabel = new Label
            {
                Text = "Поиск:",
                Location = new System.Drawing.Point(12, 15),
                Size = new System.Drawing.Size(50, 23)
            };

            _searchTextBox = new TextBox
            {
                Location = new System.Drawing.Point(70, 12),
                Size = new System.Drawing.Size(200, 23)
            };

            // Обработчик Enter в поле поиска
            _searchTextBox.KeyDown += SearchTextBox_KeyDown;

            // Кнопка поиска
            _searchButton = new Button
            {
                Text = "Найти",
                Location = new System.Drawing.Point(280, 12),
                Size = new System.Drawing.Size(75, 25)
            };
            _searchButton.Click += SearchButton_Click;

            // Кнопка добавления
            _addButton = new Button
            {
                Text = "Добавить",
                Location = new System.Drawing.Point(12, 460),
                Size = new System.Drawing.Size(100, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            _addButton.Click += AddButton_Click;

            // Кнопка редактирования
            _editButton = new Button
            {
                Text = "Редактировать",
                Location = new System.Drawing.Point(120, 460),
                Size = new System.Drawing.Size(100, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Enabled = false
            };
            _editButton.Click += EditButton_Click;

            // Кнопка удаления
            _deleteButton = new Button
            {
                Text = "Удалить",
                Location = new System.Drawing.Point(230, 460),
                Size = new System.Drawing.Size(100, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Enabled = false
            };
            _deleteButton.Click += DeleteButton_Click;

            // Статусная строка
            _statusLabel = new Label
            {
                Text = "Готов",
                Location = new System.Drawing.Point(12, 500),
                Size = new System.Drawing.Size(960, 20),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Добавление контролов на форму
            this.Controls.AddRange(new Control[] 
            {
                searchLabel,
                _searchTextBox,
                _searchButton,
                _employeesGrid,
                _addButton,
                _editButton,
                _deleteButton,
                _statusLabel
            });
        }

        /// <summary>
        /// Настройка колонок DataGridView
        /// </summary>
        private void SetupGridColumns()
        {
            _employeesGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Id",
                    HeaderText = "ID",
                    Width = 50,
                    Visible = false
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "LastName",
                    HeaderText = "Фамилия",
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "FirstName",
                    HeaderText = "Имя",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "MiddleName",
                    HeaderText = "Отчество",
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Age",
                    HeaderText = "Возраст",
                    Width = 70
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Department",
                    HeaderText = "Отдел",
                    Width = 150
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Address",
                    HeaderText = "Адрес",
                    Width = 200,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                }
            });
        }

        /// <summary>
        /// Загрузка списка сотрудников
        /// </summary>
        private void LoadEmployees()
        {
            try
            {
                var employees = _employeeService.GetAllEmployees();
                _employeesGrid.DataSource = employees;
                _statusLabel.Text = $"Загружено сотрудников: {employees.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _statusLabel.Text = "Ошибка загрузки данных";
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Добавить"
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            var employeeForm = new EmployeeForm();
            if (employeeForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _employeeService.AddEmployee(employeeForm.Employee);
                    LoadEmployees();
                    _statusLabel.Text = "Сотрудник успешно добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении сотрудника: {ex.Message}", 
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Редактировать"
        /// </summary>
        private void EditButton_Click(object sender, EventArgs e)
        {
            if (GetSelectedEmployee() is Employee selectedEmployee)
            {
                var employeeForm = new EmployeeForm(selectedEmployee);
                if (employeeForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _employeeService.UpdateEmployee(employeeForm.Employee);
                        LoadEmployees();
                        _statusLabel.Text = "Данные сотрудника успешно обновлены";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении данных сотрудника: {ex.Message}", 
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Удалить"
        /// </summary>
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (GetSelectedEmployee() is Employee selectedEmployee)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить сотрудника {selectedEmployee.FullName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _employeeService.DeleteEmployee(selectedEmployee.Id);
                        LoadEmployees();
                        _statusLabel.Text = "Сотрудник успешно удален";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении сотрудника: {ex.Message}", 
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки поиска
        /// </summary>
        private void SearchButton_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        /// <summary>
        /// Обработчик нажатия Enter в поле поиска
        /// </summary>
        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
            }
        }

        /// <summary>
        /// Выполнение поиска
        /// </summary>
        private void PerformSearch()
        {
            try
            {
                var searchTerm = _searchTextBox.Text.Trim();
                var employees = string.IsNullOrEmpty(searchTerm) 
                    ? _employeeService.GetAllEmployees()
                    : _employeeService.SearchEmployees(searchTerm);
                
                _employeesGrid.DataSource = employees;
                _statusLabel.Text = $"Найдено сотрудников: {employees.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик двойного клика по строке в таблице
        /// </summary>
        private void EmployeesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditButton_Click(sender, e);
            }
        }

        /// <summary>
        /// Обработчик изменения выделения в таблице
        /// </summary>
        private void EmployeesGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = _employeesGrid.SelectedRows.Count > 0;
            _editButton.Enabled = hasSelection;
            _deleteButton.Enabled = hasSelection;
        }

        /// <summary>
        /// Получить выделенного сотрудника
        /// </summary>
        /// <returns>Объект выделенного сотрудника или null</returns>
        private Employee? GetSelectedEmployee()
        {
            if (_employeesGrid.SelectedRows.Count > 0)
            {
                return _employeesGrid.SelectedRows[0].DataBoundItem as Employee;
            }
            return null;
        }
    }
}