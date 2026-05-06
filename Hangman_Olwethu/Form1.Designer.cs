namespace Hangman_Olwethu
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
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btn_Quit = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            button1 = new Button();
            Scoreboard = new ListBox();
            lbl_score = new Label();
            lbl_highScore = new Label();
            lbl_value = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(36, 91);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(475, 156);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label2.Location = new Point(345, 116);
            label2.Name = "label2";
            label2.Size = new Size(114, 26);
            label2.TabIndex = 1;
            label2.Text = "Lives left: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Small", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(6, 116);
            label1.Name = "label1";
            label1.Size = new Size(185, 26);
            label1.TabIndex = 0;
            label1.Text = "Incorrect guesses:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LightGray;
            groupBox2.Controls.Add(btn_Quit);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Location = new Point(30, 306);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(481, 80);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // btn_Quit
            // 
            btn_Quit.BackColor = Color.RosyBrown;
            btn_Quit.Location = new Point(351, 29);
            btn_Quit.Name = "btn_Quit";
            btn_Quit.Size = new Size(112, 34);
            btn_Quit.TabIndex = 3;
            btn_Quit.Text = "End Game";
            btn_Quit.UseVisualStyleBackColor = false;
            btn_Quit.Click += btn_Quit_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(127, 32);
            textBox1.MaxLength = 1;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(38, 31);
            textBox1.TabIndex = 2;
            // 
            // button2
            // 
            button2.BackColor = Color.RosyBrown;
            button2.Location = new Point(228, 29);
            button2.Name = "button2";
            button2.Size = new Size(106, 34);
            button2.TabIndex = 1;
            button2.Text = "Start";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.RosyBrown;
            button1.Location = new Point(6, 30);
            button1.Name = "button1";
            button1.Size = new Size(106, 34);
            button1.TabIndex = 0;
            button1.Text = "Guess";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Scoreboard
            // 
            Scoreboard.BackColor = Color.LightGray;
            Scoreboard.FormattingEnabled = true;
            Scoreboard.ItemHeight = 25;
            Scoreboard.Location = new Point(593, 118);
            Scoreboard.Name = "Scoreboard";
            Scoreboard.Size = new Size(180, 129);
            Scoreboard.TabIndex = 2;
            // 
            // lbl_score
            // 
            lbl_score.AutoSize = true;
            lbl_score.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_score.Location = new Point(609, 170);
            lbl_score.Name = "lbl_score";
            lbl_score.Size = new Size(64, 25);
            lbl_score.TabIndex = 3;
            lbl_score.Text = "Score:";
            // 
            // lbl_highScore
            // 
            lbl_highScore.AutoSize = true;
            lbl_highScore.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_highScore.Location = new Point(609, 129);
            lbl_highScore.Name = "lbl_highScore";
            lbl_highScore.Size = new Size(108, 25);
            lbl_highScore.TabIndex = 4;
            lbl_highScore.Text = "High score:";
            // 
            // lbl_value
            // 
            lbl_value.AutoSize = true;
            lbl_value.Location = new Point(705, 129);
            lbl_value.Name = "lbl_value";
            lbl_value.Size = new Size(22, 25);
            lbl_value.TabIndex = 5;
            lbl_value.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            BackgroundImage = Properties.Resources.art_black_and_white_black_and_white_castle_wallpaper_preview;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_value);
            Controls.Add(lbl_highScore);
            Controls.Add(lbl_score);
            Controls.Add(Scoreboard);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form1";
            Text = "Hangman - Olwethu ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox textBox1;
        private Button button2;
        private Button button1;
        private Label label2;
        private Label label1;
        private ListBox Scoreboard;
        private Label lbl_score;
        private Label lbl_highScore;
        private Label lbl_value;
        private Button btn_Quit;
    }
}