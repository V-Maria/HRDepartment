using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Clasess
{
    public class Employee
    {
        private int _id;
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private string _gender;
        private DateTime _birthDate;
        private int _educationId;
        private string _educationName;
        private int _positionId;
        private string _positionName;
        private string _profession;
        private int _departmentId;
        private string _departmentName;
        private DateTime _hireDate;
        private decimal _salary;
        private string _passportSeries;
        private string _passportNumber;
        private string _address;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _lastName = "Не указана";
                else _lastName = value.Trim();
            }
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _firstName = "Не указано";
                else _firstName = value.Trim();
            }
        }

        public string MiddleName
        {
            get { return _middleName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _middleName = string.Empty;
                else _middleName = value.Trim();
            }
        }

        public string Gender
        {
            get { return _gender; }
            set
            {
                if (value == "М" || value == "Ж") _gender = value;
                else _gender = "М";
            }
        }

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set
            {
                if (value < DateTime.Now && value > new DateTime(1900, 1, 1)) _birthDate = value;
                else _birthDate = new DateTime(1990, 1, 1);
            }
        }

        public int EducationId
        {
            get { return _educationId; }
            set { _educationId = value; }
        }

        public string EducationName
        {
            get { return _educationName; }
            set { _educationName = value; }
        }

        public int PositionId
        {
            get { return _positionId; }
            set { _positionId = value; }
        }

        public string PositionName
        {
            get { return _positionName; }
            set { _positionName = value; }
        }

        public string Profession
        {
            get { return _profession; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _profession = "Не указана";
                else _profession = value.Trim();
            }
        }

        public int DepartmentId
        {
            get { return _departmentId; }
            set { _departmentId = value; }
        }

        public string DepartmentName
        {
            get { return _departmentName; }
            set { _departmentName = value; }
        }

        public DateTime HireDate
        {
            get { return _hireDate; }
            set
            {
                if (value <= DateTime.Now && value > new DateTime(1950, 1, 1)) _hireDate = value;
                else _hireDate = DateTime.Now;
            }
        }

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value > 0) _salary = value;
                else _salary = 1;
            }
        }

        public string PassportSeries
        {
            get { return _passportSeries; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _passportSeries = "0000";
                else _passportSeries = value.Trim();
            }
        }

        public string PassportNumber
        {
            get { return _passportNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _passportNumber = "000000";
                else _passportNumber = value.Trim();
            }
        }

        public string Address
        {
            get { return _address; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _address = "Не указан";
                else _address = value.Trim();
            }
        }

        public Employee() { }

        /// <summary>
        /// Возвращает полное ФИО работника.
        /// </summary>
        public string GetFullName()
        {
            return (LastName + " " + FirstName + " " + MiddleName).Trim();
        }

        /// <summary>
        /// Возвращает краткую информацию о работнике.
        /// </summary>
        public string GetInfo()
        {
            return GetFullName() + ", " + PositionName + ", " + DepartmentName + ", оклад: " + Salary.ToString("C");
        }
    }
}
