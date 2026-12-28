using System;

namespace Lab5.Models
{
    public class Flashlight : IFlashlightPrototype
    {
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public string Led { get; set; } = "";
        public string Battery { get; set; } = "";
        public string Optics { get; set; } = "";
        public string Switch { get; set; } = "";

        public Flashlight Clone()
        {
            // усі поля є незмінними рядками, тому поверхневої копії достатньо
            return (Flashlight)MemberwiseClone();
        }

        public override string ToString()
        {
            return Title;
        }

        public string ShowInfo()
        {
            return "ХАРАКТЕРИСТИКИ ЛІХТАРЯ" + Environment.NewLine + Environment.NewLine
                + "Корпус: " + Body + Environment.NewLine
                + "Світлодіод: " + Led + Environment.NewLine
                + "Живлення: " + Battery + Environment.NewLine
                + "Оптика: " + Optics + Environment.NewLine
                + "Перемикач: " + Switch;
        }
    }
}
