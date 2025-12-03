using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedPratics.Services;

namespace ObjectOrientedPratics.View
{
	public class Item
	{
		private readonly int _id;

		private string _name;
		private string _info;
		private float _cost;

        ValueValidator validator = new ValueValidator();
        public string Name
		{
			get => _name;
			set
			{
                validator.AssertStringOnLength(value, 200, "Name");
                _name = value;
			}
		}
		public int Id
		{
			get => _id;
		}
		public string Info
		{
			get => _info;
			set
			{
                validator.AssertStringOnLength(value, 1000, "Info");
                _info = value;
            }
		}
		public float Cost
		{
			get => _cost;
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Стоимость не может быть отрицательной");
				}
				if (value > 100000)
				{
					throw new ArgumentException("Стоимость не может быть больше 100.000");
				}
				_cost = value;
			}
		}



		public Item(string name, string info, float cost)
		{
			_id = IdGenerate.GetNextId();
			Name = name;
			Info = info;
			Cost = cost;
		}
        public override string ToString()
        {
            return Name;
        }
    }
}