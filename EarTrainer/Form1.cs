using System.Runtime.InteropServices.Swift;

namespace EarTrainer
{
    public partial class Form1 : Form
    {
        public int Score;
        public int AskedQuestions;

        private static readonly string[] WithAccidentals = [
            "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"
        ];
        private static readonly string[] WithoutAccidentals = [
            "C", "D", "E", "F", "G", "A", "B"
        ];

        private string[] Notes;
        private int[] Octaves;
        private Stack<string> Possibles;
        private string CorrectNote;
        private Sound CorrectSound;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Ear Trainer";
            difficultyDropdown.SelectedIndex = 0;
            Score = 0;
            correctIncorrectLabel.Text = "";

        }

        private void startButton_Click(object sender, EventArgs e)
        {
            // First we need to hide some initial stuff
            difficultyDropdown.Hide();
            difficultyLabel.Hide();
            startButton.Hide();
            playSoundButton.Show();
            buttonTable.Show();
            scoreLabel.Show();
            scoreStaticLabel.Show();
            
            scoreLabel.Text = Score.ToString();
            switch (difficultyDropdown.SelectedIndex)
            {
                case 0:
                    Octaves = [4];
                    Notes = WithoutAccidentals;
                    break;
                case 1:
                    Octaves = [4];
                    Notes = WithAccidentals;
                    break;
                case 2:
                    Octaves = [2, 3, 4, 5, 6, 7, 8];
                    Notes = WithAccidentals;
                    break;
            }

            GenerateSounds();
        }

        private void playSoundButton_Click(object sender, EventArgs e)
        {
            string buttonText = (sender as Button).Text;
            if (buttonText.Equals("Play Sound"))
                CorrectSound.PlaySound();
            else
            {
                playSoundButton.Text = "Play Sound";
                correctIncorrectLabel.Text = "";
                correctIncorrectLabel.Hide();
                GenerateSounds();
            }
                
        }

        private void nextSound_Click(object sender, EventArgs e)
        {
            int correctIncorrectLabelWidth;
            int correctIncorrectLabelYPosition = correctIncorrectLabel.Location.Y;
            int formWindowWidth = this.Width;

            string clickedText = (sender as Button).Text;
            if (clickedText.Equals(CorrectNote)){
                Score++;
                correctIncorrectLabel.Text = "Correct!";
            }
            else
            {
                correctIncorrectLabel.Text = "Incorrect! The correct answer was: " + CorrectNote;
            }
            correctIncorrectLabelWidth = correctIncorrectLabel.Size.Width;
            int remainingWidth = formWindowWidth - correctIncorrectLabelWidth;
            int leftPositionAnchor = (int)Math.Floor(remainingWidth / 2.0);
            correctIncorrectLabel.Location = new Point(leftPositionAnchor, correctIncorrectLabelYPosition);
            correctIncorrectLabel.Show();
            playSoundButton.Text = "Next Sound";
            firstOptionButton.Enabled = false;
            secondOptionButton.Enabled = false;
            thirdOptionButton.Enabled = false;
            fourthOptionButton.Enabled = false;
            scoreLabel.Text = Score.ToString();
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            difficultyDropdown.Show();
            difficultyLabel.Show();
            startButton.Show();
            playSoundButton.Hide();
            buttonTable.Hide();
            scoreLabel.Hide();
            scoreStaticLabel.Hide();
            correctIncorrectLabel.Hide();
            Octaves = [];
            Notes = [];
            Score = 0;
        }

        private void GenerateSounds()
        {
            string[] tempNotes = new string[4];
            firstOptionButton.Text = "";
            secondOptionButton.Text = "";
            thirdOptionButton.Text = "";
            fourthOptionButton.Text = "";
            Possibles = [];
            while (Possibles.Count != 4)
            {
                int octaveRand = Random.Shared.Next(Octaves.Length);
                int notesRand = Random.Shared.Next(Notes.Length);
                string tempNote = Notes[notesRand] + Octaves[octaveRand].ToString();
                if (Possibles.Contains(tempNote) == false)
                {
                    tempNotes[Possibles.Count] = tempNote;
                    Possibles.Push(tempNote);
                }
                    
            }
            firstOptionButton.Text = Possibles.Pop();
            firstOptionButton.Enabled = true;
            secondOptionButton.Text = Possibles.Pop();
            secondOptionButton.Enabled = true;
            thirdOptionButton.Text = Possibles.Pop();
            thirdOptionButton.Enabled = true;
            fourthOptionButton.Text = Possibles.Pop();
            fourthOptionButton.Enabled = true;
            CorrectNote = tempNotes[Random.Shared.Next(0, 3)];
            CorrectSound = new Sound(CorrectNote);

        }

    }
}
