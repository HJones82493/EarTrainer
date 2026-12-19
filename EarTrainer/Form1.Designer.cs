namespace EarTrainer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonTable = new TableLayoutPanel();
            firstOptionButton = new Button();
            secondOptionButton = new Button();
            thirdOptionButton = new Button();
            fourthOptionButton = new Button();
            startButton = new Button();
            difficultyDropdown = new ComboBox();
            difficultyLabel = new Label();
            playSoundButton = new Button();
            resetButton = new Button();
            scoreStaticLabel = new Label();
            scoreLabel = new Label();
            correctIncorrectLabel = new Label();
            octavesLabel = new Label();
            octavesDropdownLow = new ComboBox();
            octavesDropdownHigh = new ComboBox();
            buttonTable.SuspendLayout();
            SuspendLayout();
            // 
            // buttonTable
            // 
            buttonTable.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonTable.ColumnCount = 2;
            buttonTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonTable.Controls.Add(firstOptionButton, 0, 0);
            buttonTable.Controls.Add(secondOptionButton, 1, 0);
            buttonTable.Controls.Add(thirdOptionButton, 0, 1);
            buttonTable.Controls.Add(fourthOptionButton, 1, 1);
            buttonTable.Location = new Point(2, 263);
            buttonTable.Name = "buttonTable";
            buttonTable.RowCount = 2;
            buttonTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            buttonTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            buttonTable.Size = new Size(777, 178);
            buttonTable.TabIndex = 0;
            buttonTable.Visible = false;
            // 
            // firstOptionButton
            // 
            firstOptionButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            firstOptionButton.Location = new Point(3, 3);
            firstOptionButton.Name = "firstOptionButton";
            firstOptionButton.Size = new Size(382, 83);
            firstOptionButton.TabIndex = 0;
            firstOptionButton.UseVisualStyleBackColor = true;
            firstOptionButton.Click += nextSound_Click;
            // 
            // secondOptionButton
            // 
            secondOptionButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            secondOptionButton.Location = new Point(391, 3);
            secondOptionButton.Name = "secondOptionButton";
            secondOptionButton.Size = new Size(383, 83);
            secondOptionButton.TabIndex = 1;
            secondOptionButton.UseVisualStyleBackColor = true;
            secondOptionButton.Click += nextSound_Click;
            // 
            // thirdOptionButton
            // 
            thirdOptionButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            thirdOptionButton.Location = new Point(3, 92);
            thirdOptionButton.Name = "thirdOptionButton";
            thirdOptionButton.Size = new Size(382, 83);
            thirdOptionButton.TabIndex = 2;
            thirdOptionButton.UseVisualStyleBackColor = true;
            thirdOptionButton.Click += nextSound_Click;
            // 
            // fourthOptionButton
            // 
            fourthOptionButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            fourthOptionButton.Location = new Point(391, 92);
            fourthOptionButton.Name = "fourthOptionButton";
            fourthOptionButton.Size = new Size(383, 83);
            fourthOptionButton.TabIndex = 3;
            fourthOptionButton.UseVisualStyleBackColor = true;
            fourthOptionButton.Click += nextSound_Click;
            // 
            // startButton
            // 
            startButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            startButton.Location = new Point(300, 135);
            startButton.MaximumSize = new Size(200, 50);
            startButton.MinimumSize = new Size(200, 50);
            startButton.Name = "startButton";
            startButton.Size = new Size(200, 50);
            startButton.TabIndex = 1;
            startButton.Text = "Start";
            startButton.UseVisualStyleBackColor = true;
            startButton.Click += startButton_Click;
            // 
            // difficultyDropdown
            // 
            difficultyDropdown.Anchor = AnchorStyles.Top;
            difficultyDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
            difficultyDropdown.FormattingEnabled = true;
            difficultyDropdown.Items.AddRange(new object[] { "Easy (single octave, no accidentals)", "Medium (single octave, includes accidentals)", "Hard (multiple octaves, includes accidentals)" });
            difficultyDropdown.Location = new Point(239, 71);
            difficultyDropdown.MaximumSize = new Size(403, 0);
            difficultyDropdown.MinimumSize = new Size(403, 0);
            difficultyDropdown.Name = "difficultyDropdown";
            difficultyDropdown.Size = new Size(403, 28);
            difficultyDropdown.TabIndex = 3;
            difficultyDropdown.SelectedIndexChanged += difficultyDropdown_SelectedIndexChanged;
            // 
            // difficultyLabel
            // 
            difficultyLabel.Anchor = AnchorStyles.Top;
            difficultyLabel.AutoSize = true;
            difficultyLabel.Location = new Point(103, 71);
            difficultyLabel.Name = "difficultyLabel";
            difficultyLabel.Size = new Size(69, 20);
            difficultyLabel.TabIndex = 4;
            difficultyLabel.Text = "Difficulty";
            // 
            // playSoundButton
            // 
            playSoundButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            playSoundButton.Location = new Point(300, 135);
            playSoundButton.MaximumSize = new Size(200, 50);
            playSoundButton.MinimumSize = new Size(200, 50);
            playSoundButton.Name = "playSoundButton";
            playSoundButton.Size = new Size(200, 50);
            playSoundButton.TabIndex = 5;
            playSoundButton.Text = "Play Sound";
            playSoundButton.UseVisualStyleBackColor = true;
            playSoundButton.Visible = false;
            playSoundButton.Click += playSoundButton_Click;
            // 
            // resetButton
            // 
            resetButton.Location = new Point(680, 15);
            resetButton.MaximumSize = new Size(90, 29);
            resetButton.MinimumSize = new Size(90, 29);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(90, 29);
            resetButton.TabIndex = 6;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += resetButton_Click;
            // 
            // scoreStaticLabel
            // 
            scoreStaticLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scoreStaticLabel.AutoSize = true;
            scoreStaticLabel.Location = new Point(338, 212);
            scoreStaticLabel.Name = "scoreStaticLabel";
            scoreStaticLabel.Size = new Size(49, 20);
            scoreStaticLabel.TabIndex = 7;
            scoreStaticLabel.Text = "Score:";
            scoreStaticLabel.Visible = false;
            // 
            // scoreLabel
            // 
            scoreLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new Point(393, 212);
            scoreLabel.Name = "scoreLabel";
            scoreLabel.Size = new Size(0, 20);
            scoreLabel.TabIndex = 8;
            scoreLabel.Visible = false;
            // 
            // correctIncorrectLabel
            // 
            correctIncorrectLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            correctIncorrectLabel.AutoSize = true;
            correctIncorrectLabel.Location = new Point(369, 16);
            correctIncorrectLabel.Name = "correctIncorrectLabel";
            correctIncorrectLabel.Size = new Size(50, 20);
            correctIncorrectLabel.TabIndex = 9;
            correctIncorrectLabel.Text = "label1";
            correctIncorrectLabel.Visible = false;
            // 
            // octavesLabel
            // 
            octavesLabel.AutoSize = true;
            octavesLabel.Location = new Point(198, 15);
            octavesLabel.Name = "octavesLabel";
            octavesLabel.Size = new Size(61, 20);
            octavesLabel.TabIndex = 10;
            octavesLabel.Text = "Octaves";
            // 
            // octavesDropdownLow
            // 
            octavesDropdownLow.DropDownStyle = ComboBoxStyle.DropDownList;
            octavesDropdownLow.FormattingEnabled = true;
            octavesDropdownLow.Items.AddRange(new object[] { "0", "1", "2", "3", "4", "5", "6" });
            octavesDropdownLow.Location = new Point(300, 15);
            octavesDropdownLow.Name = "octavesDropdownLow";
            octavesDropdownLow.Size = new Size(80, 28);
            octavesDropdownLow.TabIndex = 11;
            octavesDropdownLow.SelectedIndexChanged += octavesDropdownLow_SelectedIndexChanged;
            // 
            // octavesDropdownHigh
            // 
            octavesDropdownHigh.DropDownStyle = ComboBoxStyle.DropDownList;
            octavesDropdownHigh.FormattingEnabled = true;
            octavesDropdownHigh.Items.AddRange(new object[] { "0", "1", "2", "3", "4", "5", "6", "7" });
            octavesDropdownHigh.Location = new Point(425, 15);
            octavesDropdownHigh.Name = "octavesDropdownHigh";
            octavesDropdownHigh.Size = new Size(80, 28);
            octavesDropdownHigh.TabIndex = 12;
            // 
            // Form1
            // 
            ClientSize = new Size(782, 453);
            Controls.Add(octavesDropdownHigh);
            Controls.Add(octavesDropdownLow);
            Controls.Add(octavesLabel);
            Controls.Add(correctIncorrectLabel);
            Controls.Add(scoreLabel);
            Controls.Add(scoreStaticLabel);
            Controls.Add(resetButton);
            Controls.Add(playSoundButton);
            Controls.Add(difficultyLabel);
            Controls.Add(difficultyDropdown);
            Controls.Add(startButton);
            Controls.Add(buttonTable);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            buttonTable.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel buttonTable;
        private Button firstOptionButton;
        private Button secondOptionButton;
        private Button thirdOptionButton;
        private Button fourthOptionButton;
        private Button startButton;
        private ComboBox difficultyDropdown;
        private Label difficultyLabel;
        private Button playSoundButton;
        private Button resetButton;
        private Label scoreStaticLabel;
        private Label scoreLabel;
        private Label correctIncorrectLabel;
        private Label octavesLabel;
        private ComboBox octavesDropdownLow;
        private ComboBox octavesDropdownHigh;
    }
}
