#!/usr/bin/env python3
"""
Скрипт для валидации структуры проекта Employee Management App
Script to validate Employee Management App project structure
"""

import os
import sys

def check_file_exists(file_path, description):
    """Проверка существования файла / Check if file exists"""
    if os.path.exists(file_path):
        print(f"✓ {description}: {file_path}")
        return True
    else:
        print(f"✗ {description}: {file_path} - НЕ НАЙДЕН / NOT FOUND")
        return False

def validate_project_structure():
    """Валидация структуры проекта / Validate project structure"""
    print("===============================================================================")
    print("Валидация структуры проекта Employee Management App")
    print("Employee Management App Project Structure Validation")
    print("===============================================================================")
    
    base_dir = os.path.dirname(os.path.abspath(__file__))
    print(f"Базовая директория / Base directory: {base_dir}")
    print()
    
    # Список обязательных файлов / Required files list
    required_files = [
        ("EmployeeManagementApp.csproj", "Файл проекта / Project file"),
        ("Program.cs", "Точка входа / Entry point"),
        ("readme.txt", "Документация / Documentation"),
        ("Models/Employee.cs", "Модель сотрудника / Employee model"),
        ("Data/EmployeeContext.cs", "Контекст БД / Database context"),
        ("Forms/MainForm.cs", "Главная форма / Main form"),
        ("Forms/MainForm.Designer.cs", "Дизайнер главной формы / Main form designer"),
        ("Forms/EmployeeForm.cs", "Форма сотрудника / Employee form"),
        ("Forms/EmployeeForm.Designer.cs", "Дизайнер формы сотрудника / Employee form designer"),
        ("build.bat", "Скрипт сборки Windows / Windows build script"),
        ("build.sh", "Скрипт сборки Linux/Mac / Linux/Mac build script")
    ]
    
    all_files_exist = True
    
    for file_path, description in required_files:
        full_path = os.path.join(base_dir, file_path)
        if not check_file_exists(full_path, description):
            all_files_exist = False
    
    print()
    print("===============================================================================")
    
    if all_files_exist:
        print("✓ ВСЕ ФАЙЛЫ НАЙДЕНЫ! Структура проекта корректна.")
        print("✓ ALL FILES FOUND! Project structure is correct.")
        print()
        print("Следующие шаги / Next steps:")
        print("1. Установите .NET 6.0 SDK / Install .NET 6.0 SDK")
        print("2. Запустите build.bat (Windows) или build.sh (Linux/Mac)")
        print("3. Запустите приложение / Run the application")
        return True
    else:
        print("✗ НЕКОТОРЫЕ ФАЙЛЫ ОТСУТСТВУЮТ! Проверьте структуру проекта.")
        print("✗ SOME FILES ARE MISSING! Check project structure.")
        return False

def check_code_quality():
    """Базовая проверка качества кода / Basic code quality check"""
    print("\n===============================================================================")
    print("Проверка качества кода / Code Quality Check")
    print("===============================================================================")
    
    base_dir = os.path.dirname(os.path.abspath(__file__))
    cs_files = []
    
    # Поиск всех .cs файлов / Find all .cs files
    for root, dirs, files in os.walk(base_dir):
        for file in files:
            if file.endswith('.cs'):
                cs_files.append(os.path.join(root, file))
    
    print(f"Найдено C# файлов / Found C# files: {len(cs_files)}")
    
    total_lines = 0
    total_comments = 0
    
    for cs_file in cs_files:
        try:
            with open(cs_file, 'r', encoding='utf-8') as f:
                lines = f.readlines()
                file_lines = len(lines)
                file_comments = sum(1 for line in lines if line.strip().startswith('//') or line.strip().startswith('/*') or line.strip().startswith('*'))
                
                total_lines += file_lines
                total_comments += file_comments
                
                print(f"  {os.path.relpath(cs_file, base_dir)}: {file_lines} строк, {file_comments} комментариев")
        except Exception as e:
            print(f"  Ошибка чтения {cs_file}: {e}")
    
    print(f"\nВсего строк кода / Total lines of code: {total_lines}")
    print(f"Всего комментариев / Total comments: {total_comments}")
    
    if total_lines > 0:
        comment_ratio = (total_comments / total_lines) * 100
        print(f"Процент комментариев / Comment ratio: {comment_ratio:.1f}%")
        
        if comment_ratio >= 15:
            print("✓ Хороший уровень комментирования кода / Good code commenting level")
        else:
            print("⚠ Рекомендуется добавить больше комментариев / Consider adding more comments")

if __name__ == "__main__":
    success = validate_project_structure()
    check_code_quality()
    
    print("\n===============================================================================")
    if success:
        print("ВАЛИДАЦИЯ ЗАВЕРШЕНА УСПЕШНО / VALIDATION COMPLETED SUCCESSFULLY")
        sys.exit(0)
    else:
        print("ВАЛИДАЦИЯ ЗАВЕРШЕНА С ОШИБКАМИ / VALIDATION COMPLETED WITH ERRORS")
        sys.exit(1)