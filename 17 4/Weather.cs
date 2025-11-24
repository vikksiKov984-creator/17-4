using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_4
public struct Weather
{
    public string City { get; set; }
    public double? Temperature { get; set; }

    public override string ToString()
    {
        string tempStr = Temperature ?? "Нет данных";
        return $"{City}: {tempStr}°C";
    }
}
}