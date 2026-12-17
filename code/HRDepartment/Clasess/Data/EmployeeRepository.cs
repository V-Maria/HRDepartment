using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace HRDepartment.Clasess.Data
{
    public class EmployeeRepository
    {
        private List<Employee> _employees;
        private List<Department> _departments;
        private List<Position> _positions;
        private List<Education> _educations;
        private int _nextEmployeeId;

        private string _employeesFile = Path.Combine(Application.StartupPath, "employees.txt");
        private string _referencesFile = Path.Combine(Application.StartupPath, "references.txt");
        /// <summary>
        /// Класс-хранилище данных о сотрудниках и справочниках
        /// </summary>
        public EmployeeRepository()
        {
            _departments = new List<Department>();
            _positions = new List<Position>();
            _educations = new List<Education>();
            _employees = new List<Employee>();

            // Загружаем справочники
            if (File.Exists(_referencesFile))
                LoadReferences();
            else
                FillReferences();

            // Загружаем сотрудников
            if (File.Exists(_employeesFile))
                LoadEmployees();
            else
                FillTestData();
        }


        /// <summary>
        /// Тестовые данные справочников (по умолчанию в программе)
        /// </summary>
        private void FillReferences()
        {
            _educations.Add(new Education(1, "Высшее"));
            _educations.Add(new Education(2, "Среднее специальное"));
            _educations.Add(new Education(3, "Среднее"));
            _educations.Add(new Education(4, "Неоконченное высшее"));
            _educations.Add(new Education(5, "Кандидат наук"));

            _departments.Add(new Department(1, "Отдел кадров"));
            _departments.Add(new Department(2, "Бухгалтерия"));
            _departments.Add(new Department(3, "Отдел разработки"));
            _departments.Add(new Department(4, "Отдел продаж"));
            _departments.Add(new Department(5, "Техническая поддержка"));
            _departments.Add(new Department(6, "Администрация"));

            _positions.Add(new Position(1, "Генеральный директор"));
            _positions.Add(new Position(2, "Начальник отдела"));
            _positions.Add(new Position(3, "Менеджер"));
            _positions.Add(new Position(4, "Бухгалтер"));
            _positions.Add(new Position(5, "Программист"));
            _positions.Add(new Position(6, "Системный администратор"));
            _positions.Add(new Position(7, "Специалист по кадрам"));
        }

        /// <summary>
        /// Тестовые сотрудники
        /// </summary>
        private void FillTestData()
        {
            AddEmployee(new Employee { LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Gender = "М", BirthDate = new DateTime(1985, 5, 15), EducationId = 1, EducationName = "Высшее", PositionId = 1, PositionName = "Генеральный директор", Profession = "Управление", DepartmentId = 6, DepartmentName = "Администрация", HireDate = new DateTime(2010, 1, 10), Salary = 150000m, PassportSeries = "1234", PassportNumber = "567890", Address = "г. Москва, ул. Ленина, д. 1" });
            AddEmployee(new Employee { LastName = "Петрова", FirstName = "Елена", MiddleName = "Сергеевна", Gender = "Ж", BirthDate = new DateTime(1990, 8, 22), EducationId = 1, EducationName = "Высшее", PositionId = 2, PositionName = "Начальник отдела", Profession = "Управление персоналом", DepartmentId = 1, DepartmentName = "Отдел кадров", HireDate = new DateTime(2015, 3, 1), Salary = 80000m, PassportSeries = "2345", PassportNumber = "678901", Address = "г. Москва, ул. Пушкина, д. 2" });
        }

        // Сохранение и загрузка

        /// <summary>
        /// Сохраняет все данные (сотрудников и справочники) в файлы.
        /// Перезаписывает файлы полностью, чтобы избежать дублирования.
        /// </summary>
        public void SaveAll()
        {
            SaveEmployees();
            SaveReferences();
        }
        /// <summary>
        /// Сохраняет список сотрудников в файл employees.txt.
        /// </summary>
        public void SaveEmployees()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_employeesFile, false, System.Text.Encoding.UTF8))
                {
                    foreach (Employee e in _employees)
                    {
                        string line = $"{e.Id};{e.LastName};{e.FirstName};{e.MiddleName};{e.Gender};{e.BirthDate:yyyy-MM-dd};" +
                                      $"{e.EducationId};{e.EducationName};{e.PositionId};{e.PositionName};{e.Profession};" +
                                      $"{e.DepartmentId};{e.DepartmentName};{e.HireDate:yyyy-MM-dd};{e.Salary};" +
                                      $"{e.PassportSeries};{e.PassportNumber};{e.Address}";
                        writer.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении сотрудников: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Загружает список сотрудников из файла employees.txt. 
        /// Пропускает строки с недостаточным количеством полей.
        /// </summary>
        private void LoadEmployees()
        {
            try
            {
                string[] lines = File.ReadAllLines(_employeesFile, System.Text.Encoding.UTF8);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split(';');
                    if (p.Length >= 18)
                    {
                        Employee e = new Employee
                        {
                            Id = int.Parse(p[0]),
                            LastName = p[1],
                            FirstName = p[2],
                            MiddleName = p[3],
                            Gender = p[4],
                            BirthDate = DateTime.Parse(p[5]),
                            EducationId = int.Parse(p[6]),
                            EducationName = p[7],
                            PositionId = int.Parse(p[8]),
                            PositionName = p[9],
                            Profession = p[10],
                            DepartmentId = int.Parse(p[11]),
                            DepartmentName = p[12],
                            HireDate = DateTime.Parse(p[13]),
                            Salary = decimal.Parse(p[14]),
                            PassportSeries = p[15],
                            PassportNumber = p[16],
                            Address = p[17]
                        };
                        _employees.Add(e);
                        // Обновление счётчика чтобы id не повторился
                        if (e.Id >= _nextEmployeeId) _nextEmployeeId = e.Id + 1;
                    }
                }
            }
            catch
            {
                FillTestData();
            }
        }
        /// <summary>
        /// Сохраняет справочники 
        /// </summary>
        private void SaveReferences()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_referencesFile, false, System.Text.Encoding.UTF8))
                {
                    foreach (Department d in _departments) writer.WriteLine($"Department;{d.Id};{d.Name}");
                    foreach (Position p in _positions) writer.WriteLine($"Position;{p.Id};{p.Name}");
                    foreach (Education e in _educations) writer.WriteLine($"Education;{e.Id};{e.Name}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении справочников: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        ///  Загружает справочники из файла references.txt.
        /// </summary>
        private void LoadReferences()
        {
            try
            {
                string[] lines = File.ReadAllLines(_referencesFile, System.Text.Encoding.UTF8);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split(';');
                    if (p.Length == 3)
                    {
                        string type = p[0];
                        int id = int.Parse(p[1]);
                        string name = p[2];

                        if (type == "Department") _departments.Add(new Department(id, name));
                        else if (type == "Position") _positions.Add(new Position(id, name));
                        else if (type == "Education") _educations.Add(new Education(id, name));
                    }
                }
            }
            catch
            {
                FillReferences();
            }
        }


        /// <summary>
        /// Возвращает список всех сотрудников.
        /// </summary>
        /// <returns>Список объектов Employee.</returns>
        public List<Employee> GetAllEmployees() { return _employees; }


        /// <summary>
        /// Добавляет нового сотрудника в список и присваивает ему уникальный Id.
        /// </summary>
        /// <param name="employee"> Сотрудник </param>
        public void AddEmployee(Employee employee)
        {
            employee.Id = _nextEmployeeId++;
            _employees.Add(employee);
        }


        /// <summary>
        /// Обновляет данные сотрудника (поиск по Id).
        /// </summary>
        /// <param name="employee">Сотрудник с обновленными данными</param>
        public void UpdateEmployee(Employee employee)
        {
            for (int i = 0; i < _employees.Count; i++)
            {
                if (_employees[i].Id == employee.Id)
                {
                    _employees[i] = employee;
                    return;
                }
            }
        }



        /// <summary>
        /// Удаляет сотрудника по Id
        /// </summary>
        /// <param name="id"> Id сотрудника </param>
        public void DeleteEmployee(int id)
        {
            for (int i = 0; i < _employees.Count; i++)
            {
                if (_employees[i].Id == id)
                {
                    _employees.RemoveAt(i);
                    return;
                }
            }
        }



        /// <summary>
        /// Ищет сотрудников по фамилии, имени, отчеству, должности или подразделению
        /// </summary>
        /// <param name="text">Строка поиска</param>
        /// <returns>Список найденных сотрудников</returns>
        public List<Employee> SearchEmployees(string text)
        {
            List<Employee> result = new List<Employee>();
            foreach (Employee e in _employees)
            {
                bool match = e.LastName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                    || e.FirstName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                    || e.MiddleName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                    || e.PositionName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                    || e.DepartmentName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
                if (match) result.Add(e);
            }
            return result;
        }


        /// <summary>
        /// Возвращает список подразделений
        /// </summary>
        /// <returns>Список подразделений</returns>
        public List<Department> GetDepartments() { return _departments; }


        /// <summary>
        /// Возвращает список должностей
        /// </summary>
        /// <returns> список должностей</returns>
        public List<Position> GetPositions() { return _positions; }


        /// <summary>
        /// Возвращает список образования
        /// </summary>
        /// <returns>список образования</returns>
        public List<Education> GetEducations() { return _educations; }


        /// <summary>
        /// Добавление нового подразделения
        /// </summary>
        /// <param name="name">Название подразделения</param>
        public void AddDepartment(string name)
        {
            _departments.Add(new Department(_departments.Count + 1, name));
        }

        /// <summary>
        /// Добавление новой должности
        /// </summary>
        /// <param name="name">Название должности</param>
        public void AddPosition(string name)
        {
            _positions.Add(new Position(_positions.Count + 1, name));
        }


        /// <summary>
        /// Добавление нового образования
        /// </summary>
        /// <param name="name">название образования</param>
        public void AddEducation(string name)
        {
            _educations.Add(new Education(_educations.Count + 1, name));
        }


        /// <summary>
        /// Удаление подразделения
        /// </summary>
        /// <param name="id">id подразделения</param>
        public void DeleteDepartment(int id)
        {
            for (int i = 0; i < _departments.Count; i++) { if (_departments[i].Id == id) { _departments.RemoveAt(i); return; } }
        }

        /// <summary>
        /// Удаление должности
        /// </summary>
        /// <param name="id"> id должности </param>
        public void DeletePosition(int id)
        {
            for (int i = 0; i < _positions.Count; i++) { if (_positions[i].Id == id) { _positions.RemoveAt(i); return; } }
        }


        /// <summary>
        /// Удаление образования
        /// </summary>
        /// <param name="id">id образования</param>
        public void DeleteEducation(int id)
        {
            for (int i = 0; i < _educations.Count; i++) { if (_educations[i].Id == id) { _educations.RemoveAt(i); return; } }
        }
    }
}