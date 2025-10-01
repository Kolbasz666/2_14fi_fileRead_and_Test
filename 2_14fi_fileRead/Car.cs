using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_14fi_fileRead
{
    public class Car
    {
        public Car(string[] data)
        {
            make = data[0];
            model = data[1];
            year = int.Parse(data[2]);
            power = int.Parse(data[3]);
        }
        public string make { get; set; }
        public string model { get; set; }
        public int year { get; set; }
        public int power { get; set; }
        public override string ToString()
        {
            return $"Márka: {make}, modell: {model}, évjárat: {year}, teljesítmény: {power}";
        }
    }
}
