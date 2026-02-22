using System.Xml.Serialization;

namespace howar2c2_DailyWellnessAppStackNavigation
{
    public partial class MainPage : ContentPage
    {
        string choice = "";

        public MainPage()
        {
            InitializeComponent();
        }

        private void TapFemale_Tapped(object sender, TappedEventArgs e)
        {
            choice = "Female";
            FrameMale.BorderColor = Color.FromArgb("fdfdfd");
            FrameFemale.BorderColor = Color.FromArgb("0a0e29");
        }

        private void TapMale_Tapped(object sender, TappedEventArgs e)
        {
            choice = "Male";
            FrameMale.BorderColor = Color.FromArgb("0a0e29");
            FrameFemale.BorderColor = Color.FromArgb("fdfdfd");
        }

        private void BtnSubmission_Clicked(object sender, EventArgs e)
        {
            string howWell = "";
            string recommendation = "";

            double sleepHours = SleepHours.Value;
            double activityHours = ActivityHours.Value;
            double stressLevel = StressLevel.Value;

            double wellnessScore = (sleepHours * 8) - (stressLevel * 5) + (activityHours * 0.5);

            if (wellnessScore < 0)
            {
                wellnessScore = 0.0;
            }
            else if (wellnessScore > 100)
            {
                wellnessScore = 100.00;
            }

            if (wellnessScore >= 80 && wellnessScore <= 100)
            {
                howWell = "Excellent";
            }
            else if (wellnessScore >= 60 && wellnessScore <= 79)
            {
                howWell = "Good";
            }
            else if (wellnessScore >= 40 && wellnessScore <= 59)
            {
                howWell = "Fair";
            }
            else if (wellnessScore >= 0 && wellnessScore <= 39)
            {
                howWell = "Poor";
            }

            if (howWell == "Excellent" && choice == "Male")
            {
                recommendation = "Maintain routine; include resistance training 2-3x per week; ensure protein intake across meals.";
            }
            else if (howWell == "Excellent" && choice == "Female")
            {
                recommendation = "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.";
            }
            else if (howWell == "Good" && choice == "Male")
            {
                recommendation = "Improve recovery with an earlier bedtime; add 15 min of light cardio or stretching; keep hydration steady.";
            }
            else if (howWell == "Good" && choice == "Female")
            {
                recommendation = "Boost energy with a balanced breakfast; add 15 min of walking; focus on iron-rich foods if feeling low.";
            }
            else if (howWell == "Fair" && choice == "Male")
            {
                recommendation = "Aim for +1 hour of sleep; reduce caffeine after noon; schedule light mobility or an easy walk.";
            }
            else if (howWell == "Fair" && choice == "Female")
            {
                recommendation = "Increase sleep consistency; reduce evening screen time; include calming routines like meditation or journaling.";
            }
            else if (howWell == "Poor" && choice == "Male")
            {
                recommendation = "Rest today; avoid strenuous workouts; focus on hydration and 20-30 min of gentle walking.";
            }
            else if (howWell == "Poor" && choice == "Female")
            {
                recommendation = "Prioritize rest and self-care; consider a short nap if possible; gentle yoga/stretching only.";
            }

            //DisplayAlert("Wellness Recommendation", recommendation, "Ok");

            Navigation.PushAsync(new StatusPage(sleepHours, activityHours, stressLevel, wellnessScore, howWell, recommendation));
        }
    }
}
