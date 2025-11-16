namespace Lab9PIS_MVC_
{
    public class FitnessGoal
    {
        public int TargetSteps { get; set; }
        public int Days { get; set; }

        public FitnessGoal(int targetSteps, int days)
        {
            TargetSteps = targetSteps;
            Days = days;
        }

        public int StepsPerDay
        {
            get
            {
                if (Days <= 0 || TargetSteps <= 0) return 0;
                return TargetSteps / Days;
            }
        }
    }
}
