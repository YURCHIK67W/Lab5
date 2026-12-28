namespace Lab5.Builders
{
    public class HeadFlashlightBuilder : FlashlightBuilder
    {
        public override void BuildBody()
        {
            flashlight.Body = "пластиковий з налобним ременем";
        }

        public override void BuildLed()
        {
            flashlight.Led = "CREE XM-L2, 350 лм";
        }

        public override void BuildBattery()
        {
            flashlight.Battery = "3 батарейки AAA";
        }

        public override void BuildOptics()
        {
            flashlight.Optics = "розсіювальна лінза";
        }

        public override void BuildSwitch()
        {
            flashlight.Switch = "кнопка зверху";
        }
    }
}
