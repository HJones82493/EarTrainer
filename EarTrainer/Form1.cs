using System.Runtime.InteropServices.Swift;

namespace EarTrainer
{
    public partial class Form1 : Form
    {

        #region Private Constants
        private static readonly string WINDOW_TITLE = "Ear Trainer";
        private static readonly string PLAY_SOUND_BUTTON_DEFAULT_TEXT = "Play Sound";
        private static readonly string START_BUTTON_DEFAULT_TEXT = "Start";
        private static readonly string OPTION_BUTTON_DEFAULT_TEXT = "";
        private static readonly string SCORE_STATIC_LABEL_DEFAULT_TEXT = "Score: ";
        private static readonly string SCORE_LABEL_DEFAULT_TEXT = "0";
        private static readonly string CORRECT_INCORRECT_LABEL_DEFAULT_TEXT = "";
        private static readonly string DIFFICULTY_LABEL_DEFAULT_TEXT = "Difficulty:";
        private static readonly int DEFAULT_DIFFICULTY = 0;
        private static readonly int DEFAULT_OCTAVE_LOW = 0;
        private static readonly int DEFAULT_OCTAVE_HIGH = 6;
        private static readonly int MAXIMUM_SUPPORTED_OCTAVE = 7;
        private static readonly int DEFAULT_SCORE = 0;
        private static readonly int GROUP_OBJECT_PADDING = 5;
        private static readonly int RESET_BUTTON_RIGHT_PADDING = 30;
        private static readonly int RESET_BUTTON_TOP_PADDING = 15;
        private static readonly int ERROR_MODAL_WIDTH = 400;
        private static readonly int ERROR_MODAL_HEIGHT = 200;
        private static readonly int ERROR_MESSAGE_Y_POSITION = 50;

        private static readonly string[] WithAccidentals = [
            "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"
        ];
        private static readonly string[] WithoutAccidentals = [
            "C", "D", "E", "F", "G", "A", "B"
        ];
        #endregion Private Constants

        #region Private Variables
        private string[] Notes = [];
        private int[] Octaves = [];
        private Stack<string> Possibles = [];
        private string CorrectNote = "";
        private Sound? CorrectSound;
        private List<Control>? CenterableObjects;

        #endregion Private Variables

        #region Public Variables
        public int Score;
        #endregion Public Variables

        public Form1()
        {
            InitializeComponent();
            this.Resize += FormResize_RecalculatePositions;
            this.Text = WINDOW_TITLE;
            SetCenterableObjects();
            SetInitialState();
        }

        #region InitFunctions
        private void SetCenterableObjects()
        {
            CenterableObjects = new List<Control>();
            CenterableObjects.Add(correctIncorrectLabel);
            CenterableObjects.Add(startButton);
            CenterableObjects.Add(playSoundButton);
        }

        private void SetInitialState()
        {
            // First ensure all buttons and labels have correct default values
            playSoundButton.Text = PLAY_SOUND_BUTTON_DEFAULT_TEXT;
            startButton.Text = START_BUTTON_DEFAULT_TEXT;
            firstOptionButton.Text = OPTION_BUTTON_DEFAULT_TEXT;
            secondOptionButton.Text = OPTION_BUTTON_DEFAULT_TEXT;
            thirdOptionButton.Text = OPTION_BUTTON_DEFAULT_TEXT;
            fourthOptionButton.Text = OPTION_BUTTON_DEFAULT_TEXT;
            scoreStaticLabel.Text = SCORE_STATIC_LABEL_DEFAULT_TEXT;
            scoreLabel.Text = SCORE_LABEL_DEFAULT_TEXT;
            correctIncorrectLabel.Text = CORRECT_INCORRECT_LABEL_DEFAULT_TEXT;
            difficultyLabel.Text = DIFFICULTY_LABEL_DEFAULT_TEXT;
            octavesDropdownLow.SelectedIndex = DEFAULT_OCTAVE_LOW;
            octavesDropdownHigh.SelectedIndex = DEFAULT_OCTAVE_HIGH;

            // Next set positions of relevant UI objects
            CenterObject(correctIncorrectLabel);
            CenterObject(startButton);
            CenterGroupObjects([difficultyLabel, difficultyDropdown]);

            // Next ensure default values are properly assigned
            difficultyDropdown.SelectedIndex = DEFAULT_DIFFICULTY;
            Score = DEFAULT_SCORE;
            Octaves = [];
            Notes = [];
            Possibles = [];


            // Finally set correct visibility for UI elements
            difficultyDropdown.Show();
            difficultyLabel.Show();
            startButton.Show();
            correctIncorrectLabel.Hide();
            resetButton.Hide();
            playSoundButton.Hide();
            scoreStaticLabel.Hide();
            scoreLabel.Hide();
            buttonTable.Hide();
            octavesLabel.Hide();
            octavesDropdownLow.Hide();
            octavesDropdownHigh.Hide();
        }

        private void SetStartedState()
        {
            // First set correct visibility for UI elements
            difficultyDropdown.Hide();
            difficultyLabel.Hide();
            startButton.Hide();
            correctIncorrectLabel.Show();
            resetButton.Show();
            playSoundButton.Show();
            scoreStaticLabel.Show();
            scoreLabel.Show();
            buttonTable.Show();
        }

        private void SetOctavesAndNotes()
        {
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
        }

        #endregion InitFunctions

        #region Button Event Handlers
        private void startButton_Click(object sender, EventArgs e)
        {
            SetStartedState();
            SetOctavesAndNotes();
            GenerateSounds();
        }

        private void playSoundButton_Click(object sender, EventArgs e)
        {
            string buttonText = (sender as Button).Text;
            if (buttonText.Equals("Play Sound"))
            {
                SetChoiceButtonActivation(false);
                CorrectSound.PlaySound();
                SetChoiceButtonActivation(true);
            }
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
            string clickedText = (sender as Button).Text;
            if (clickedText.Equals(CorrectNote))
            {
                Score++;
                correctIncorrectLabel.Text = "Correct!";
            }
            else
            {
                correctIncorrectLabel.Text = "Incorrect! The correct answer was: " + CorrectNote;
            }

            CenterObject(correctIncorrectLabel);
            correctIncorrectLabel.Show();
            playSoundButton.Text = "Next Sound";
            SetChoiceButtonActivation(false);
            scoreLabel.Text = Score.ToString();
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            SetInitialState();
        }

        private void difficultyDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            int difficultySelection = (sender as ComboBox).SelectedIndex;
            if (difficultySelection != 2)
            {
                if (octavesLabel.Visible == true)
                {
                    octavesLabel.Hide();
                    octavesDropdownLow.Hide();
                    octavesDropdownHigh.Hide();
                }
                return;
            }

            octavesLabel.Show();
            octavesDropdownLow.Show();
            octavesDropdownHigh.Show();
            CenterGroupObjects([octavesLabel, octavesDropdownLow, octavesDropdownHigh]);

            // This way we can remember what a user chose if they select an octave range and change the difficulty
            // back and forth
            if (octavesDropdownLow.SelectedIndex == DEFAULT_OCTAVE_LOW &&
                octavesDropdownHigh.SelectedIndex == DEFAULT_OCTAVE_HIGH)
            {
                octavesDropdownLow.SelectedIndex = DEFAULT_OCTAVE_LOW;
                octavesDropdownHigh.SelectedIndex = DEFAULT_OCTAVE_HIGH;
            }

        }

        private void octavesDropdownLow_SelectedIndexChanged(object sender, EventArgs e)
        {
            int minimumOctave = (sender as ComboBox).SelectedIndex;
            octavesDropdownHigh.Items.Clear();
            for (int i = minimumOctave + 1; i <= MAXIMUM_SUPPORTED_OCTAVE; i++)
                octavesDropdownHigh.Items.Add(i);
            octavesDropdownHigh.SelectedIndex = 0;
        }

        #endregion Button Event Handlers

        #region UI Element Positioning
        private void DisableElements(object sender, EventArgs e)
        {
            foreach (Control control in GetVisibleElements())
                control.Enabled = false;
        }

        private void EnableElements(object sender, EventArgs e)
        {
            foreach (Control control in GetVisibleElements())
                control.Enabled = true;
        }
        private void CenterObject(Control objectToCenter)
        {
            int formWidth = this.Size.Width;
            int objectYPosition = objectToCenter.Location.Y;
            int objectWidth = objectToCenter.Width;

            int leftPadding = (int)Math.Floor((formWidth - objectWidth) / 2.0);
            objectToCenter.Location = new Point(leftPadding, objectYPosition);
        }

        private void CenterGroupObjects(Control[] objectsToCenter)
        {
            int formWidth = this.Size.Width;
            int objectsYPosition = objectsToCenter[0].Location.Y;
            int totalWidth = (objectsToCenter.Length - 1) * GROUP_OBJECT_PADDING;

            // Yes this is the naive way, but it's more readable than anything witty or creative
            foreach (Control obj in objectsToCenter)
                totalWidth += obj.Width;

            int initialPadding = (int)Math.Floor((formWidth - totalWidth) / 2.0);
            int currentObjectPadding = initialPadding;
            foreach (Control obj in objectsToCenter)
            {
                obj.Location = new Point(currentObjectPadding, objectsYPosition);
                currentObjectPadding += obj.Width + GROUP_OBJECT_PADDING;
            }

        }

        private void RepositionResetButton()
        {
            int formWidth = this.Size.Width;
            int resetButtonWidth = resetButton.Width;
            int resetButtonPadding = formWidth - RESET_BUTTON_RIGHT_PADDING - resetButtonWidth;

            resetButton.Location = new Point(resetButtonPadding, RESET_BUTTON_TOP_PADDING);

        }

        private void FormResize_RecalculatePositions(object? sender, EventArgs e)
        {
            if (difficultyDropdown.Visible)
                CenterGroupObjects([difficultyLabel, difficultyDropdown]);

            if (scoreLabel.Visible)
                CenterGroupObjects([scoreStaticLabel, scoreLabel]);

            if (resetButton.Visible)
                RepositionResetButton();

            if (octavesLabel.Visible)
                CenterGroupObjects([octavesLabel, octavesDropdownLow, octavesDropdownHigh]);

            foreach (Control obj in CenterableObjects)
            {
                if (obj.Visible)
                    CenterObject(obj);
            }
        }

        private void CreateErrorPopup(string message)
        {
            Size errorModalSize = new Size(ERROR_MODAL_WIDTH, ERROR_MODAL_HEIGHT);

            Form errorModal = new Form();
            errorModal.Size = errorModalSize;
            errorModal.MaximumSize = errorModalSize;
            errorModal.MinimumSize = errorModalSize;

            errorModal.Shown += DisableElements;
            errorModal.FormClosed += EnableElements; 

            Label errorMessageLabel = new Label();
            errorMessageLabel.Text = message;
            errorMessageLabel.Size = TextRenderer.MeasureText(message, errorMessageLabel.Font);
            int errorMessageLabelXPosition = (int)Math.Floor((errorModal.Width - errorMessageLabel.Width) / 2.0);
            errorMessageLabel.Location = new Point(errorMessageLabelXPosition, ERROR_MESSAGE_Y_POSITION);


            errorModal.Controls.Add(errorMessageLabel);
            errorMessageLabel.Show();
            errorModal.Show();

        }


        #endregion UI Element Positioning

        #region Helper Functions
        private void SetChoiceButtonActivation(bool activation)
        {
            firstOptionButton.Enabled = activation;
            secondOptionButton.Enabled = activation;
            thirdOptionButton.Enabled = activation;
            fourthOptionButton.Enabled = activation;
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
            secondOptionButton.Text = Possibles.Pop();
            thirdOptionButton.Text = Possibles.Pop();
            fourthOptionButton.Text = Possibles.Pop();
            SetChoiceButtonActivation(true);
            CorrectNote = tempNotes[Random.Shared.Next(0, 3)];
            CorrectSound = new Sound(CorrectNote);
        }

        private List<Control> GetVisibleElements()
        {
            List<Control> visibleElements = new List<Control>();
            List<Control> controls = Controls.OfType<Control>().Cast<Control>().ToList();
            foreach (Control control in controls)
                if (control.Visible == true)
                    visibleElements.Add(control);

            return visibleElements;
            
        }

        #endregion Helper Functions


    }
}
