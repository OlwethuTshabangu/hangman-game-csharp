using System.Collections;

namespace Hangman_Olwethu
{
    public partial class Form1 : Form  //Programmer: Olwethu,Date: 5/07/2023
    {
        public Form1()
        {
            InitializeComponent();
            lbl_value.Text = Properties.Settings.Default.h_score;
        }
        string word = "";
        List<Label> labels = new List<Label>();
        int livesleft = 10;      //lives left must start from 10 and decrease to 0 everytime a wring letter has been guessed
        int score = 0;
        int number = 0;

        private void button2_Click(object sender, EventArgs e)  //everytime i click play it is going to generate a new word(start game all over). 
        {
            ResetGame();

        }
        private void ResetGame() // reset game or genarate new word when play is pressed. 
        {

            GetRandomWord();
            makeLabels();
            label2.Text = livesleft.ToString();
            label1.Text = "Incorrect guesses:";  // adding the letters that are not in the word, in the missed letters space. 
            textBox1.Text = "";
            label2.Text = "lives Left: 10";
            lbl_score.Text = "0";

            //

        }
        void makeLabels()
        {
            word = GetRandomWord();
            char[] chars = word.ToUpper().ToCharArray();           // converting string into character array.
            int between = 330 / chars.Length + 1;
            for (int i = 0; i < chars.Length; i++)
            {
                labels.Add(new Label());
                labels[i].Location = new Point((i * between) + 10, 80);
                labels[i].Text = "_";
                labels[i].Parent = groupBox1;
                labels[i].BringToFront();
                labels[i].CreateControl();
                int a = Int32.Parse(lbl_value.Text);
                if (score > a)  // keeping track of the high score, once a new hihgh score is reached, that number becomes the highscore. 
                {
                    lbl_value.Text = score.ToString();
                    Properties.Settings.Default.h_score = lbl_value.Text;
                    Properties.Settings.Default.Save();
                }
            }
        }
        string GetRandomWord()
        {
            ArrayList wordList = new ArrayList(); //Adding the words into an array. 

            string[] words = new string[20];
            words[0] = "avenue";
            words[1] = "buffalo";
            words[2] = "flower";
            words[3] = "phone";
            words[4] = "sunglasses";
            words[5] = "bubble";
            words[6] = "garage";
            words[7] = "sleep";
            words[8] = "laptop";
            words[9] = "crime";
            words[10] = "peace";
            words[11] = "pink";
            words[12] = "joyful";
            words[13] = "elephant";
            words[14] = "monkey";
            words[15] = "beach";
            words[16] = "family";
            words[17] = "doctor";
            words[18] = "london";
            words[19] = "red";

            Random ran = new Random();          // generates a new random word each time. 
            return words[ran.Next(0, words.Length - 1)];

        }

        private void button1_Click(object sender, EventArgs e) //guess/play button
        {

            char letter = Convert.ToChar(textBox1.Text.ToLower());    //gets the character that the user submitted
            if (!char.IsLetter(letter))        //check if user actually did submit letter
            {
                MessageBox.Show("You can only submit letters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);  // message the game will show if you dont enter letters. 
                return;
            }
            if (word.Contains(letter))
            {
                char[] letters = word.ToCharArray();   // character array of all the words that were generated 
                for (int i = 0; i < letters.Length; i++)   //go through each and every letter inside the word, and if that letter is equal to the letter that the user submitted go to label and change the text to what ever letter what submitted. 
                {
                    if (letters[i] == letter)       //checking if the letter is actually what the user submitted
                        labels[i].Text = letter.ToString();
                }
                score++;
                lbl_score.Text = "Score " + score;  //incrementing the core everytime you win. 
                foreach (Label l in labels)
                    if (l.Text == "_") return;

                MessageBox.Show("You have won!" + "Your score was: " + score, "Congrats!"); //message the game will show once you have won the game. 
                ResetGame();
            }
            else
            {
                MessageBox.Show("The letter you have guessed is not in the word.", "Sorry");   //message the game will show when you are out of lives. 
                label1.Text += " " + letter.ToString() + ",";
                label2.Text = "Lives Left: " + livesleft;
                livesleft--;
                label2.Text = livesleft.ToString();
                if (livesleft == 0)
                {
                    MessageBox.Show("Sorry but you lost! The word was: " + word);  // message it will show when tou loose. 
                    ResetGame();
                }
            }
        }

        private void btn_Quit_Click(object sender, EventArgs e) // once you press end game it exits the program/game. 
        {
            this.Close();
        }
    }
}
