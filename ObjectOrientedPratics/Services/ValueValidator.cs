using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ObjectOrientedPratics.Services
{
    public class ValueValidator
    {
        public void AssertStringOnLength(string value, int maxLength, string propertyName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(propertyName + " не может быть пустым");
            }
            if (value.Length > maxLength)
            {
                throw new ArgumentException(propertyName + " должен быть меньше " + maxLength + " символов");
            }
        }
        public int ChechValueOnNull(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
    }
}
