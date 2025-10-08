using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;










namespace RPSLS
{
    public partial class Form1 : Form
    {
        public int rounds = 3; // 3 rounds per game
        public int timePerRound = 6; // 5 seconds per round
        string[] CPUChoices = { "Rock", "Paper", "Scissors", "Lizard", "Spock" };
        public int randomNumber;
        string command;
        Random rand = new Random();
        string playerChoice;
        int playerWins = 0;
        int CPUWins = 0;
        public Form1()
        {
            InitializeComponent(GetLabel1());
            timer1.Enabled = true;
            playerChoice = "none";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            timePerRound--; //reduce the time by 1 second
            label4.Text = Convert.ToString(timePerRound); //update the label
            if (timePerRound < 1) //if the time is less then one second 
            {
                timePerRound = 6; //reset the time back to 6 seconds
                randomNumber = rand.Next(0, 5); //generate a random number between 0 and 5
                command = CPUChoices[randomNumber]; //set the command to the random choice

                switch (command)
                {
                    case "Rock":
                        pictureBox2.Image = Properties.Resources.rock;
                        break;
                    case "Paper":
                        pictureBox2.Image = Properties.Resources.paper;
                        break;
                    case "Scissors":
                        pictureBox2.Image = Properties.Resources.scissors;
                        break;
                    case "Lizard":
                        pictureBox2.Image = Properties.Resources.lizard;
                        break;
                    case "Spock":
                        pictureBox2.Image = Properties.Resources.spock;
                        break;
                    default:
                        break;

                }
                if (rounds > 1)
                {
                    checkGame();
                }
                else
                {
                    decisionEngine();
                }
            }

        }
            private void checkGame()
        {
            if ( playerChoice == "rock" && command == "paper")
            {
                MessageBox.Show("CPU Wins!");
                CPUWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "paper" && command == "scissors")
            {
                MessageBox.Show("CPU Wins!");
                CPUWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "scissors" && command == "rock")
            {
                MessageBox.Show("CPU Wins!");
                CPUWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "rock" && command == "spock")
            {
                MessageBox.Show("CPU Wins!");
                CPUWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "rock" && command == "lizard")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "paper" && command == "rock")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "paper" && command == "spock")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "scissors" && command == "paper")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "scissors" && command == "lizard")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "lizard" && command == "spock")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "lizard" && command == "paper")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "lizard" && command == "rock")
            {
                MessageBox.Show("CPU Wins!");
                CPUWins++;
                rounds--;
                nextRound();
            }
            else if (playerChoice == "spock" && command == "scissors")
            {
                MessageBox.Show(label1.Text + " Wins!");
                playerWins++;
                rounds--;
                nextRound();
            }
            else
            {
                MessageBox.Show("It's a Draw!");
                nextRound();
            }
        }
        private void decisionEngine() {
            if (playerWins > CPUWins) {
                label3.Text = label1.Text + " Wins! The Game";
            }
            else if (CPUWins > playerWins) {
                label3.Text = label1.Text + "CPU Wins! The Game";
            }
        }
        private void nextRound()
        {
            playerChoice = "none";
            pictureBox1.Image = Properties.Resources.question;
            timer1.Enabled = true;
            pictureBox2.Image = Properties.Resources.question;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            playerChoice = "Rock";
            pictureBox1.Image = Properties.Resources.rock;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            playerChoice = "Paper";
            pictureBox1.Image = Properties.Resources.paper;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            playerChoice = "Scissors";
            pictureBox1.Image = Properties.Resources.scissors;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            playerChoice = "Lizard";
            pictureBox1.Image = Properties.Resources.lizard;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            playerChoice = "Spock";
            pictureBox1.Image = Properties.Resources.spock;
        }
    }
}

