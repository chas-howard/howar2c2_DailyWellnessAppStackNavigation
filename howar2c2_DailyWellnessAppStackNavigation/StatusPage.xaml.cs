namespace howar2c2_DailyWellnessAppStackNavigation
{
    public partial class StatusPage : ContentPage
    {
        double sleepHours;
        double activityHours;
        double stressLevel;

        double wellnessScore;
        string howWell;
        string recommendation;
        public StatusPage(double sleepHours, double activityHours, double stressLevel, double wellnessScore, string howWell, string recommendation)
        {
            InitializeComponent();
            LblWellnessScore.Text = Math.Round(wellnessScore).ToString();
            LblHowWell.Text = howWell;
            this.sleepHours = sleepHours;
            this.activityHours = activityHours;
            this.stressLevel = stressLevel;
            this.wellnessScore = wellnessScore;
            this.howWell = howWell;
            this.recommendation = recommendation;
        }

        private void BtnSubmission_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new RecommendationPage(recommendation));
        }

    }
}