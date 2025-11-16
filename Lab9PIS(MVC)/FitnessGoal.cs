namespace Lab9PIS_MVC_
{
    public class FitnessGoal
    {
        int targetSteps;
        int days;

        public FitnessGoal(int x, int y)
        {
            targetSteps = x;
            days = y;
        }

        public FitnessGoal()
        {
            targetSteps = 100;
            days = 10;
        }

        public int StepsPerDay()
        {
                if (days <= 0 || targetSteps <= 0) return 0;
                return targetSteps / days;
        }
    }
}
