namespace Lab5.Builders
{
    public class CampingFlashlightBuilder : FlashlightBuilder
    {
        public override void BuildBody()
        {
            flashlight.Body = "ударостійкий з ручкою";
        }

        public override void BuildLed()
        {
            flashlight.Led = "COB-панель, 1000 лм";
        }

        public override void BuildBattery()
        {
            flashlight.Battery = "акумулятор 18650, 5200 мА·год";
        }

        public override void BuildOptics()
        {
            flashlight.Optics = "матовий плафон на 360°";
        }

        public override void BuildSwitch()
        {
            flashlight.Switch = "поворотний регулятор яскравості";
        }
    }
}
