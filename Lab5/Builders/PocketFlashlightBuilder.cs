namespace Lab5.Builders
{
    public class PocketFlashlightBuilder : FlashlightBuilder
    {
        public override void BuildBody()
        {
            flashlight.Body = "алюмінієвий кишеньковий";
        }

        public override void BuildLed()
        {
            flashlight.Led = "CREE XP-G3, 500 лм";
        }

        public override void BuildBattery()
        {
            flashlight.Battery = "1 акумулятор 14500";
        }

        public override void BuildOptics()
        {
            flashlight.Optics = "лінза з фокусуванням";
        }

        public override void BuildSwitch()
        {
            flashlight.Switch = "кнопка в торці";
        }
    }
}
