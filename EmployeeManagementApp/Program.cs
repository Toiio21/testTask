using System;
using System.Windows.Forms;
using EmployeeManagementApp.Forms;

namespace EmployeeManagementApp
{
    /// <summary>
    /// Главный класс приложения
    /// Main application class
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения
        /// The main entry point for the application
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Настройка приложения для поддержки высокого DPI
            // Configure application for high DPI support
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            
            // Включение визуальных стилей Windows
            // Enable Windows visual styles
            Application.EnableVisualStyles();
            
            // Установка совместимого рендеринга текста
            // Set compatible text rendering
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Запуск главной формы приложения
                // Start the main application form
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                // Обработка критических ошибок приложения
                // Handle critical application errors
                MessageBox.Show(
                    $"Произошла критическая ошибка приложения:\n\n{ex.Message}\n\nПриложение будет закрыто.",
                    "Критическая ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}