using Lab5.Models;

namespace Lab5.Builders
{
    public abstract class FlashlightBuilder
    {
        public const int TotalSteps = 5;

        protected Flashlight flashlight = new Flashlight();

        public int CurrentStep { get; private set; }

        public void Reset()
        {
            flashlight = new Flashlight();
            CurrentStep = 0;
        }

        public bool BuildNextStep()
        {
            switch (CurrentStep)
            {
                case 0:
                    BuildBody();
                    break;
                case 1:
                    BuildLed();
                    break;
                case 2:
                    BuildBattery();
                    break;
                case 3:
                    BuildOptics();
                    break;
                case 4:
                    BuildSwitch();
                    break;
                default:
                    return false;
            }

            CurrentStep++;
            return true;
        }

        public abstract void BuildBody();
        public abstract void BuildLed();
        public abstract void BuildBattery();
        public abstract void BuildOptics();
        public abstract void BuildSwitch();

        public Flashlight GetFlashlight()
        {
            return flashlight;
        }
    }
}
