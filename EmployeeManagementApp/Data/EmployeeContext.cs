using Microsoft.EntityFrameworkCore;
using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Data
{
    /// <summary>
    /// Контекст базы данных для работы с сотрудниками
    /// Database context for employee management
    /// </summary>
    public class EmployeeContext : DbContext
    {
        /// <summary>
        /// Таблица сотрудников в базе данных
        /// Employees table in the database
        /// </summary>
        public DbSet<Employee> Employees { get; set; }

        /// <summary>
        /// Путь к файлу базы данных SQLite
        /// Path to SQLite database file
        /// </summary>
        private readonly string _databasePath;

        /// <summary>
        /// Конструктор контекста базы данных
        /// Database context constructor
        /// </summary>
        public EmployeeContext()
        {
            // Создаем базу данных в папке приложения
            // Create database in application folder
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "EmployeeManagementApp");
            
            // Создаем папку, если она не существует
            // Create folder if it doesn't exist
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }
            
            _databasePath = Path.Combine(appFolder, "employees.db");
        }

        /// <summary>
        /// Конфигурация подключения к базе данных
        /// Database connection configuration
        /// </summary>
        /// <param name="optionsBuilder">Построитель опций / Options builder</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Настройка подключения к SQLite
            // Configure SQLite connection
            optionsBuilder.UseSqlite($"Data Source={_databasePath}");
        }

        /// <summary>
        /// Конфигурация модели данных
        /// Data model configuration
        /// </summary>
        /// <param name="modelBuilder">Построитель модели / Model builder</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка таблицы сотрудников
            // Configure employees table
            modelBuilder.Entity<Employee>(entity =>
            {
                // Настройка первичного ключа
                // Configure primary key
                entity.HasKey(e => e.Id);

                // Настройка автоинкремента для Id
                // Configure auto-increment for Id
                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                // Настройка обязательных полей
                // Configure required fields
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
                
                // Настройка необязательных полей
                // Configure optional fields
                entity.Property(e => e.MiddleName).HasMaxLength(50);
                entity.Property(e => e.AboutMe).HasMaxLength(1000);

                // Настройка дат
                // Configure dates
                entity.Property(e => e.BirthDate).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                // Индексы для улучшения производительности поиска
                // Indexes for better search performance
                entity.HasIndex(e => e.LastName);
                entity.HasIndex(e => e.Department);
            });

            base.OnModelCreating(modelBuilder);
        }

        /// <summary>
        /// Инициализация базы данных с тестовыми данными
        /// Initialize database with sample data
        /// </summary>
        public void InitializeDatabase()
        {
            try
            {
                // Создаем базу данных, если она не существует
                // Create database if it doesn't exist
                Database.EnsureCreated();

                // Добавляем тестовые данные, если таблица пуста
                // Add sample data if table is empty
                if (!Employees.Any())
                {
                    var sampleEmployees = new List<Employee>
                    {
                        new Employee
                        {
                            FirstName = "Иван",
                            LastName = "Иванов",
                            MiddleName = "Иванович",
                            BirthDate = new DateTime(1985, 5, 15),
                            Address = "г. Москва, ул. Ленина, д. 10, кв. 5",
                            Department = "IT отдел",
                            AboutMe = "Опытный разработчик с 10-летним стажем работы в области веб-разработки."
                        },
                        new Employee
                        {
                            FirstName = "Мария",
                            LastName = "Петрова",
                            MiddleName = "Александровна",
                            BirthDate = new DateTime(1990, 8, 22),
                            Address = "г. Санкт-Петербург, пр. Невский, д. 25, кв. 12",
                            Department = "Отдел кадров",
                            AboutMe = "Специалист по управлению персоналом, люблю работать с людьми."
                        },
                        new Employee
                        {
                            FirstName = "Алексей",
                            LastName = "Сидоров",
                            MiddleName = "Петрович",
                            BirthDate = new DateTime(1988, 12, 3),
                            Address = "г. Екатеринбург, ул. Мира, д. 7, кв. 18",
                            Department = "Финансовый отдел",
                            AboutMe = "Аналитик с опытом работы в банковской сфере."
                        }
                    };

                    Employees.AddRange(sampleEmployees);
                    SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Логирование ошибки инициализации базы данных
                // Log database initialization error
                System.Diagnostics.Debug.WriteLine($"Ошибка инициализации базы данных: {ex.Message}");
                throw;
            }
        }
    }
}