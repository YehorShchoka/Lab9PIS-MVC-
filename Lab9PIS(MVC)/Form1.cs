namespace Lab9PIS_MVC_
{
    public partial class Form1 : Form
    {
        private StepCalculatorController controller = new StepCalculatorController();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click_1(object sender, EventArgs e)
        {
            try
            {
                int targetSteps = int.Parse(textBoxTarget.Text);
                int days = int.Parse(textBoxDays.Text);
                int result = controller.Calculate(targetSteps, days);
                labelResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка введення: " + ex.Message);
            }
        }
    }
}
