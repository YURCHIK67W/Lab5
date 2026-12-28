using Lab5.Builders;
using Lab5.Models;

namespace Lab5
{
    public class FlashlightDirector
    {
        private FlashlightBuilder builder;

        public int CurrentStep
        {
            get { return builder == null ? 0 : builder.CurrentStep; }
        }

        public void SetBuilder(FlashlightBuilder newBuilder)
        {
            builder = newBuilder;
            builder.Reset();
        }

        public bool BuildNextStep()
        {
            return builder != null && builder.BuildNextStep();
        }

        public void ConstructFlashlight()
        {
            while (BuildNextStep())
            {
            }
        }

        public Flashlight GetFlashlight()
        {
            return builder?.GetFlashlight();
        }
    }
}
