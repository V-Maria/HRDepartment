using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Clasess
{
    public class Position
    {
        private int _id;
        private string _name;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) _name = "Не указано";
                else _name = value.Trim();
            }
        }

      

        public Position(int id, string name)
        {
            Id = id;
            Name = name;
        }


    }
}
