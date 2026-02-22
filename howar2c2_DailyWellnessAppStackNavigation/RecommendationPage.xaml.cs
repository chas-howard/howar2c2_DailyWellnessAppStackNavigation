namespace howar2c2_DailyWellnessAppStackNavigation
{
    public partial class RecommendationPage : ContentPage
    {
        public RecommendationPage(string recommendation)
        {
            InitializeComponent();
            LblRecommendations.Text = recommendation;
        }

        private void BtnSubmission_Clicked(object sender, EventArgs e)
        {
            Navigation.PopAsync();
        }

        private void BtnSubmission_Clicked_1(object sender, EventArgs e)
        {
            Navigation.PopToRootAsync();
        }
    }
}