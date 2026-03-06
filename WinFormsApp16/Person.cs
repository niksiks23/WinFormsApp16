using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp16
{
    public class Person
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public DateTime Date {  get; set; }

        public int CalculateAge()
    {
        var today = DateTime.Today;
        var age = today.Year - Date.Year;
        if (Date.Date > today.AddYears(-age))
        {
            age--;
        }
        return age;
        }
    }
}
