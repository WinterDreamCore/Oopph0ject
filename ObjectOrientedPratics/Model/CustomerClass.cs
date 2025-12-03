using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ObjectOrientedPratics.Services;

namespace ObjectOrientedPratics.Model
{
    public class Customer
    {
        private readonly int _id;
        private string _fullname;
        private string _address;
        private ValueValidator validator = new ValueValidator();

        public string Address
        {
            get => _address;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Адрес не может быть пустым");
                }
                validator.AssertStringOnLength(value, 500, "Адрес");
                _address = value;
            }
        }

        public int Id
        {
            get => _id;
        }

        public string FullName
        {
            get => _fullname;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ФИО не может быть пустым");
                }
                validator.AssertStringOnLength(value, 200, "ФИО");
                _fullname = value;
            }
        }

        public Customer(string fullname, string address)
        {
            _id = IdGenerate.GetNextId();
            FullName = fullname;
            Address = address;
        }

        public override string ToString()
        {
            return FullName;
        }
    }
}