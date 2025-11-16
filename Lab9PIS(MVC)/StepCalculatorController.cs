namespace Lab9PIS_MVC_
{
    public class StepCalculatorController
    {
        public int Calculate(int targetSteps, int days)
        {
            var goal = new FitnessGoal(targetSteps, days);
            return goal.StepsPerDay();
        }
    }
}
