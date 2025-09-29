using System;
using System.Windows.Forms;
using EmployeeManagement.Forms;

namespace EmployeeManagement
{
    /// <summary>
    /// Главный класс приложения
    /// Точка входа в программу
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // Включение визуальных стилей для современного вида приложения
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                // Запуск главной формы приложения
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                // Обработка критических ошибок при запуске приложения
                MessageBox.Show($"Критическая ошибка при запуске приложения: {ex.Message}", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}