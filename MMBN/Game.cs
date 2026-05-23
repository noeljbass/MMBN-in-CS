using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MMBN
{

    public partial class Game : Form
    {
        public int player1Select;        
        public int player2Select;
        int player1HP;
        int player2HP;
        int player1Position;
        int player2Position;
        bool player1Special = false;
        int player1SpecPP = 5;
        bool player2Special = false;
        int player2SpecPP = 5;
        int player1MedSpec = 100;
        int player2MedSpec = 100;
        int player1BlockPosition;
        int player2BlockPosition;


        System.Media.SoundPlayer player = new System.Media.SoundPlayer();


        public Game()
        {
            InitializeComponent();
            Renew();
        }


        public void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            //PLAYER 1 Megaman
            //From Position 1
            if (player1Position == 1 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1a.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1a.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4a.png");
                player1Position = 4;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2a.png");
                player1Position = 2;
            }

            //From Position 2
            if (player1Position == 2 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2a.png");
                player1Position = 2;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1a.png");
                player1Position = 1;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5a.png");
                player1Position = 5;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3a.png");
                player1Position = 3;
            }

            //From Position 3
            if (player1Position == 3 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3a.png");
                player1Position = 3;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2a.png");
                player1Position = 2;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6a.png");
                player1Position = 6;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3a.png");
                player1Position = 3;
            }

            //From Position 4
            if (player1Position == 4 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1a.png");
                player1Position = 1;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4a.png");
                player1Position = 4;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7a.png");
                player1Position = 7;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5a.png");
                player1Position = 5;
            }


            //From Position 5
            if (player1Position == 5 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2a.png");
                player1Position = 2;
            }
                
            else if (player1Position == 5 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4a.png");
                player1Position = 4;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8a.png");
                player1Position = 8;
            }
                
            else if (player1Position == 5 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6a.png");
                player1Position = 6;
            }

            //From Position 6
            if (player1Position == 6 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3a.png");
                player1Position = 3;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5a.png");
                player1Position = 5;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9a.png");
                player1Position = 9;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6a.png");
                player1Position = 6;
            }

            //From Position 7
            if (player1Position == 7 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4a.png");
                player1Position = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7a.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7a.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8a.png");
                player1Position = 8;
            }

            //From Position 8
            if (player1Position == 8 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5a.png");
                player1Position = 5;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7a.png");
                player1Position = 7;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8a.png");
                player1Position = 8;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9a.png");
                player1Position = 9;
            }

            //From Position 9
            if (player1Position == 9 && e.KeyCode.ToString() == "W" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6a.png");
                player1Position = 6;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "A" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8a.png");
                player1Position = 8;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "S" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9a.png");
                player1Position = 9;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "D" && player1Select == 1)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9a.png");
                player1Position = 9;
            }

            //Shooting Graphics P1
            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3 )
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1BusterAttack();
                }

            }
            /////////////////
            /////////////
            //P1 Megaman HeatGuts
            if (player1Select == 1 && e.KeyCode.ToString() == "V" && player1Special == false && player1SpecPP > 0)
            {
                player1Special = true;
                player1Position = 5;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5.png");
            }
            if (player1Select == 1 && e.KeyCode.ToString() == "V" && player1Special == true)
            {
                player1Special = true;
                player1Position = 5;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5.png");
            }

            if (player1Position == 1 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG1.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG1.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG4.png");
                player1Position = 4;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG2.png");
                player1Position = 2;
            }

            //From Position 2
            if (player1Position == 2 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG2.png");
                player1Position = 2;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG1.png");
                player1Position = 1;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5.png");
                player1Position = 5;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG3.png");
                player1Position = 3;
            }

            //From Position 3
            if (player1Position == 3 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG3.png");
                player1Position = 3;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG2.png");
                player1Position = 2;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG6.png");
                player1Position = 6;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG3.png");
                player1Position = 3;
            }

            //From Position 4
            if (player1Position == 4 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG1.png");
                player1Position = 1;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG4.png");
                player1Position = 4;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG7.png");
                player1Position = 7;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5.png");
                player1Position = 5;
            }


            //From Position 5
            if (player1Position == 5 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG2.png");
                player1Position = 2;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG4.png");
                player1Position = 4;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG8.png");
                player1Position = 8;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG6.png");
                player1Position = 6;
            }

            //From Position 6
            if (player1Position == 6 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG3.png");
                player1Position = 3;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5.png");
                player1Position = 5;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG9.png");
                player1Position = 9;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG6.png");
                player1Position = 6;
            }

            //From Position 7
            if (player1Position == 7 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG4.png");
                player1Position = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG7.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG7.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG8.png");
                player1Position = 8;
            }

            //From Position 8
            if (player1Position == 8 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5.png");
                player1Position = 5;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG7.png");
                player1Position = 7;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG8.png");
                player1Position = 8;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG9.png");
                player1Position = 9;
            }

            //From Position 9
            if (player1Position == 9 && e.KeyCode.ToString() == "W" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG6.png");
                player1Position = 6;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "A" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG8.png");
                player1Position = 8;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "S" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG9.png");
                player1Position = 9;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "D" && player1Select == 1 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG9.png");
                player1Position = 9;
            }


            //Special Flamethower Graphics P1
            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG1x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG2x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG3x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG4x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG5x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG6x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6 )
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG7x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG8x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1HeatGutsAttack();
                }

            }
            if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 1 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HG9x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/HeatGuts.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1HeatGutsAttack();
                }

            }






            //////////////////////
            ///


            //PLAYER 1 Protoman
            //From Position 1
            if (player1Position == 1 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4.png");
                player1Position = 4;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2.png");
                player1Position = 2;
            }

            //From Position 2
            if (player1Position == 2 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2.png");
                player1Position = 2;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1.png");
                player1Position = 1;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5.png");
                player1Position = 5;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3.png");
                player1Position = 3;
            }

            //From Position 3
            if (player1Position == 3 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3.png");
                player1Position = 3;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2.png");
                player1Position = 2;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6.png");
                player1Position = 6;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3.png");
                player1Position = 3;
            }

            //From Position 4
            if (player1Position == 4 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1.png");
                player1Position = 1;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4.png");
                player1Position = 4;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7.png");
                player1Position = 7;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5.png");
                player1Position = 5;
            }


            //From Position 5
            if (player1Position == 5 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2.png");
                player1Position = 2;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4.png");
                player1Position = 4;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8.png");
                player1Position = 8;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6.png");
                player1Position = 6;
            }

            //From Position 6
            if (player1Position == 6 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3.png");
                player1Position = 3;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5.png");
                player1Position = 5;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9.png");
                player1Position = 9;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6.png");
                player1Position = 6;
            }

            //From Position 7
            if (player1Position == 7 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4.png");
                player1Position = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8.png");
                player1Position = 8;
            }

            //From Position 8
            if (player1Position == 8 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5.png");
                player1Position = 5;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7.png");
                player1Position = 7;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8.png");
                player1Position = 8;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9.png");
                player1Position = 9;
            }

            //From Position 9
            if (player1Position == 9 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6.png");
                player1Position = 6;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8.png");
                player1Position = 8;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9.png");
                player1Position = 9;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9.png");
                player1Position = 9;
            }


            //Sword Graphics P1
            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto2x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto3x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3 && player1Special == false)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto4x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 4)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto5x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto6x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto7x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 7)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto8x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto9x.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1SwordAttack();
                }

            }

            ////////////////////////////////////////
            ////////////////////////////////////////
            ///PROTOMAN P1 Special
            

            //Initial Special
            if (player1Select == 2 && e.KeyCode.ToString() == "V" && player1Special == false && player1SpecPP > 0)
            {
                player1Special = true;
            }
            if (player1Select == 2 && e.KeyCode.ToString() == "V" && player1Special == true)
            {
                player1Special = true;
            }


            if (player1Position == 1 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1s.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1s.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4s.png");
                player1Position = 4;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2s.png");
                player1Position = 2;
            }

            //From Position 2
            if (player1Position == 2 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2s.png");
                player1Position = 2;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1s.png");
                player1Position = 1;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5s.png");
                player1Position = 5;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3s.png");
                player1Position = 3;
            }

            //From Position 3
            if (player1Position == 3 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3s.png");
                player1Position = 3;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2s.png");
                player1Position = 2;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6s.png");
                player1Position = 6;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3s.png");
                player1Position = 3;
            }

            //From Position 4
            if (player1Position == 4 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1s.png");
                player1Position = 1;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4s.png");
                player1Position = 4;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7s.png");
                player1Position = 7;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5s.png");
                player1Position = 5;
            }


            //From Position 5
            if (player1Position == 5 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2s.png");
                player1Position = 2;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4s.png");
                player1Position = 4;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8s.png");
                player1Position = 8;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6s.png");
                player1Position = 6;
            }

            //From Position 6
            if (player1Position == 6 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3s.png");
                player1Position = 3;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5s.png");
                player1Position = 5;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9s.png");
                player1Position = 9;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6s.png");
                player1Position = 6;
            }

            //From Position 7
            if (player1Position == 7 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4s.png");
                player1Position = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7s.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7s.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8s.png");
                player1Position = 8;
            }

            //From Position 8
            if (player1Position == 8 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5s.png");
                player1Position = 5;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7s.png");
                player1Position = 7;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8s.png");
                player1Position = 8;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9s.png");
                player1Position = 9;
            }

            //From Position 9
            if (player1Position == 9 && e.KeyCode.ToString() == "W" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6s.png");
                player1Position = 6;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "A" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8s.png");
                player1Position = 8;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "S" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9s.png");
                player1Position = 9;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "D" && player1Select == 2 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9s.png");
                player1Position = 9;
            }


            //Special Sword Graphics P1
            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 4 || player2Position == 5 || player2Position == 6 || player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto2sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 4 || player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto3sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3 || player2Position == 4 || player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto4sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3 || player2Position == 4 || player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto5sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3 || player2Position == 4 || player2Position == 5 || player2Position == 7)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto6sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 4 || player2Position == 5 || player2Position == 6 || player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto7sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 4 || player2Position == 5 || player2Position == 6 || player2Position == 7)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto8sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 4 || player2Position == 5 || player2Position == 6 || player2Position == 7 || player2Position == 8)
                {
                    P1SwordAttack();
                }

            }
            if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 2 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto9sx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 4 || player2Position == 5 || player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1SwordAttack();
                }

            }

            ////////////////////////////////////
            ///P1 Meddy
            ///

            if (player1Position == 1 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1a.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1a.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4a.png");
                player1Position = 4;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2a.png");
                player1Position = 2;
            }

            //From Position 2
            if (player1Position == 2 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2a.png");
                player1Position = 2;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1a.png");
                player1Position = 1;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5a.png");
                player1Position = 5;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3a.png");
                player1Position = 3;
            }

            //From Position 3
            if (player1Position == 3 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3a.png");
                player1Position = 3;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2a.png");
                player1Position = 2;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6a.png");
                player1Position = 6;
            }
            else if (player1Position == 3 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3a.png");
                player1Position = 3;
            }

            //From Position 4
            if (player1Position == 4 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1a.png");
                player1Position = 1;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4a.png");
                player1Position = 4;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7a.png");
                player1Position = 7;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5a.png");
                player1Position = 5;
            }


            //From Position 5
            if (player1Position == 5 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2a.png");
                player1Position = 2;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4a.png");
                player1Position = 4;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8a.png");
                player1Position = 8;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6a.png");
                player1Position = 6;
            }

            //From Position 6
            if (player1Position == 6 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3a.png");
                player1Position = 3;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5a.png");
                player1Position = 5;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9a.png");
                player1Position = 9;
            }

            else if (player1Position == 6 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6a.png");
                player1Position = 6;
            }

            //From Position 7
            if (player1Position == 7 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4a.png");
                player1Position = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7a.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7a.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8a.png");
                player1Position = 8;
            }

            //From Position 8
            if (player1Position == 8 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5a.png");
                player1Position = 5;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7a.png");
                player1Position = 7;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8a.png");
                player1Position = 8;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9a.png");
                player1Position = 9;
            }

            //From Position 9
            if (player1Position == 9 && e.KeyCode.ToString() == "W" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6a.png");
                player1Position = 6;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "A" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8a.png");
                player1Position = 8;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "S" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9a.png");
                player1Position = 9;
            }

            else if (player1Position == 9 && e.KeyCode.ToString() == "D" && player1Select == 3)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9a.png");
                player1Position = 9;
            }

            //Shooting Graphics P1 Meddy
            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3 && player1Special == false)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1BusterAttack();
                }

            }
            if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == false)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1BusterAttack();
                }

            }

            ////////////////////////
            ////////////////////////////
            ///P1 Meddy Special
            ///

            if (player1Select == 3 && e.KeyCode.ToString() == "V" && player1Special == false && player1MedSpec > 0)
            {
                player1Special = true;
            }
            if (player1Select == 3 && e.KeyCode.ToString() == "V" && player1Special == true)
            {
                player1Special = true;
            }

            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3s.png");
                P1MeddySpecial();
            }

            else if (player1Position == 3 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 6 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }

            if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec > 0)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9s.png");
                P1MeddySpecial();
            }
            else if (player1Position == 9 && e.KeyCode.ToString() == "B" && player1Select == 3 && player1Special == true && player1MedSpec <= 0)
            {
                player1Special = false;
            }


            //////////////////////////////////////
            ////////////////////////////
            ///P1  Gateman
            ///

            if (player1Position == 1 && e.KeyCode.ToString() == "W" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate1a.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "A" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate1a.png");
                player1Position = 1;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "S" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate4a.png");
                player1Position = 4;
            }
            else if (player1Position == 1 && e.KeyCode.ToString() == "D" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2a.png");
                player1Position = 2;
            }

            //From Position 2
            if (player1Position == 2 && e.KeyCode.ToString() == "W" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2a.png");
                player1Position = 2;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "A" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate1a.png");
                player1Position = 1;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "S" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5a.png");
                player1Position = 5;
            }
            else if (player1Position == 2 && e.KeyCode.ToString() == "D" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2a.png");
                player1Position = 2;
            }


            //From Position 4
            if (player1Position == 4 && e.KeyCode.ToString() == "W" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate1a.png");
                player1Position = 1;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "A" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate4a.png");
                player1Position = 4;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "S" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate7a.png");
                player1Position = 7;
            }
            else if (player1Position == 4 && e.KeyCode.ToString() == "D" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5a.png");
                player1Position = 5;
            }


            //From Position 5
            if (player1Position == 5 && e.KeyCode.ToString() == "W" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2a.png");
                player1Position = 2;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "A" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate4a.png");
                player1Position = 4;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "S" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8a.png");
                player1Position = 8;
            }

            else if (player1Position == 5 && e.KeyCode.ToString() == "D" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5a.png");
                player1Position = 5;
            }


            //From Position 7
            if (player1Position == 7 && e.KeyCode.ToString() == "W" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate4a.png");
                player1Position = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate7a.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "S" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate7a.png");
                player1Position = 7;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "D" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8a.png");
                player1Position = 8;
            }

            //From Position 8
            if (player1Position == 8 && e.KeyCode.ToString() == "W" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5a.png");
                player1Position = 5;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "A" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate7a.png");
                player1Position = 7;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "S" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8a.png");
                player1Position = 8;
            }

            else if (player1Position == 8 && e.KeyCode.ToString() == "D" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8a.png");
                player1Position = 8;
            }



            //Shooting Graphics P1 Gateman
            if (player1Position == 1 && e.KeyCode.ToString() == "B" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate1ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1GateCannon();
                }

            }
            if (player1Position == 2 && e.KeyCode.ToString() == "B" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1GateCannon();
                }

            }
            if (player1Position == 4 && e.KeyCode.ToString() == "B" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate4ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1GateCannon();
                }

            }
            if (player1Position == 5 && e.KeyCode.ToString() == "B" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1GateCannon();
                }

            }
            if (player1Position == 7 && e.KeyCode.ToString() == "B" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate7ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1GateCannon();
                }

            }
            if (player1Position == 8 && e.KeyCode.ToString() == "B" && player1Select == 4)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8ax.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1GateCannon();
                }

            }

            /////////////////////////////////////
            ///P1Gateman Special
            ///

            if (player1Select == 4 && e.KeyCode.ToString() == "V" && player1Special == false && player1SpecPP > 0)
            {
                player1Special = true;
                player1BlockPosition = 5;
                //I make Gateman invincible while Special is on by making his position "0"
                player1Position = 0;
            }
            if (player1Select == 4 && e.KeyCode.ToString() == "V" && player1Special == true)
            {
                player1Special = true;
            }
            if (player1Select == 4 && player1SpecPP == 0)
            {
                player1Special = false;
                player1BlockPosition = 0;
            }
            if (player1Select == 4 && player1Special == false && player1SpecPP == 0 && e.KeyCode.ToString() == "V")
            {
                player1Position = 5;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5a.png");
            }

            ///////Weird Solution to preventing damage to gateman while special is on////
            ///

            if (player1BlockPosition == 1 && e.KeyCode.ToString() == "W" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate1as.png");
                player1BlockPosition = 1;
            }
            else if (player1BlockPosition == 1 && e.KeyCode.ToString() == "A" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate1as.png");
                player1BlockPosition = 1;
            }
            else if (player1BlockPosition == 1 && e.KeyCode.ToString() == "S" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate4as.png");
                player1BlockPosition = 4;
            }
            else if (player1BlockPosition == 1 && e.KeyCode.ToString() == "D" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2as.png");
                player1BlockPosition = 2;
            }

            //From Position 2
            if (player1BlockPosition == 2 && e.KeyCode.ToString() == "W" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2as.png");
                player1BlockPosition = 2;
            }
            else if (player1BlockPosition == 2 && e.KeyCode.ToString() == "A" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate1as.png");
                player1BlockPosition = 1;
            }
            else if (player1BlockPosition == 2 && e.KeyCode.ToString() == "S" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5as.png");
                player1BlockPosition = 5;
            }
            else if (player1BlockPosition == 2 && e.KeyCode.ToString() == "D" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2as.png");
                player1BlockPosition = 2;
            }

            //From Position 4
            if (player1BlockPosition == 4 && e.KeyCode.ToString() == "W" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate1as.png");
                player1BlockPosition = 1;
            }
            else if (player1BlockPosition == 4 && e.KeyCode.ToString() == "A" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate4as.png");
                player1BlockPosition = 4;
            }
            else if (player1BlockPosition == 4 && e.KeyCode.ToString() == "S" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate7as.png");
                player1BlockPosition = 7;
            }
            else if (player1BlockPosition == 4 && e.KeyCode.ToString() == "D" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5as.png");
                player1BlockPosition = 5;
            }


            //From Position 5
            if (player1BlockPosition == 5 && e.KeyCode.ToString() == "W" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2as.png");
                player1BlockPosition = 2;
            }

            else if (player1BlockPosition == 5 && e.KeyCode.ToString() == "A" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate4as.png");
                player1BlockPosition = 4;
            }

            else if (player1BlockPosition == 5 && e.KeyCode.ToString() == "S" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8as.png");
                player1BlockPosition = 8;
            }

            else if (player1BlockPosition == 5 && e.KeyCode.ToString() == "D" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5as.png");
                player1BlockPosition = 5;
            }

            //From Position 7
            if (player1BlockPosition == 7 && e.KeyCode.ToString() == "W" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate4as.png");
                player1BlockPosition = 4;
            }

            else if (player1Position == 7 && e.KeyCode.ToString() == "A" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate7as.png");
                player1BlockPosition = 7;
            }

            else if (player1BlockPosition == 7 && e.KeyCode.ToString() == "S" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate7as.png");
                player1BlockPosition = 7;
            }

            else if (player1BlockPosition == 7 && e.KeyCode.ToString() == "D" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8as.png");
                player1BlockPosition = 8;
            }

            //From Position 8
            if (player1BlockPosition == 8 && e.KeyCode.ToString() == "W" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5as.png");
                player1BlockPosition = 5;
            }

            else if (player1BlockPosition == 8 && e.KeyCode.ToString() == "A" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate7as.png");
                player1BlockPosition = 7;
            }

            else if (player1BlockPosition == 8 && e.KeyCode.ToString() == "S" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8as.png");
                player1BlockPosition = 8;
            }

            else if (player1BlockPosition == 8 && e.KeyCode.ToString() == "D" && player1Select == 4 && player1Special == true)
            {
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8as.png");
                player1BlockPosition = 8;
            }


            //Special Gate P1 Gateman
            if (player1BlockPosition == 1 && e.KeyCode.ToString() == "B" && player1Select == 4 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate1asx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1GateCannon();
                }

            }
            if (player1BlockPosition == 2 && e.KeyCode.ToString() == "B" && player1Select == 4 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2asx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 1 || player2Position == 2 || player2Position == 3)
                {
                    P1GateCannon();
                }

            }

            if (player1BlockPosition == 4 && e.KeyCode.ToString() == "B" && player1Select == 4 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate4asx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1GateCannon();
                }
            }
            if (player1BlockPosition == 5 && e.KeyCode.ToString() == "B" && player1Select == 4 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5asx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 4 || player2Position == 5 || player2Position == 6)
                {
                    P1GateCannon();
                }
            }

            if (player1BlockPosition == 7 && e.KeyCode.ToString() == "B" && player1Select == 4 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate7asx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1GateCannon();
                }
            }
            if (player1BlockPosition == 8 && e.KeyCode.ToString() == "B" && player1Select == 4 && player1Special == true)
            {
                player1SpecPP = player1SpecPP - 1;
                if (player1SpecPP <= 0)
                {
                    player1Special = false;
                }
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8asx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player2Position == 7 || player2Position == 8 || player2Position == 9)
                {
                    P1GateCannon();
                }
            }

            ///////////////////////////////////
            ///







            //PLAYER 2 Megaman
            //From Position 1
            if (player2Position == 1 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1b.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1b.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4b.png");
                player2Position = 4;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2b.png");
                player2Position = 2;
            }

            //From Position 2
            if (player2Position == 2 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2b.png");
                player2Position = 2;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1b.png");
                player2Position = 1;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5b.png");
                player2Position = 5;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3b.png");
                player2Position = 3;
            }

            //From Position 3
            if (player2Position == 3 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3b.png");
                player2Position = 3;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2b.png");
                player2Position = 2;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6b.png");
                player2Position = 6;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3b.png");
                player2Position = 3;
            }

            //From Position 4
            if (player2Position == 4 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1b.png");
                player2Position = 1;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4b.png");
                player2Position = 4;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7b.png");
                player2Position = 7;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5b.png");
                player2Position = 5;
            }


            //From Position 5
            if (player2Position == 5 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2b.png");
                player2Position = 2;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4b.png");
                player2Position = 4;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8b.png");
                player2Position = 8;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6b.png");
                player2Position = 6;
            }

            //From Position 6
            if (player2Position == 6 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3b.png");
                player2Position = 2;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5b.png");
                player2Position = 5;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9b.png");
                player2Position = 9;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6b.png");
                player2Position = 6;
            }

            //From Position 7
            if (player2Position == 7 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4b.png");
                player2Position = 4;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7b.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7b.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8b.png");
                player2Position = 8;
            }

            //From Position 8
            if (player2Position == 8 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5b.png");
                player2Position = 5;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7b.png");
                player2Position = 7;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8b.png");
                player2Position = 8;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9b.png");
                player2Position = 9;
            }

            //From Position 9
            if (player2Position == 9 && e.KeyCode.ToString() == "I" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6b.png");
                player2Position = 6;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "J" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8b.png");
                player2Position = 8;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "K" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9b.png");
                player2Position = 9;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "L" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9b.png");
                player2Position = 9;

            }

            //Shooting Graphics P1
            if (player2Position == 1 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/2bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/3bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 4 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/6bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 7 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/8bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/9bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2BusterAttack();
                }

            }

            //P2 Sword Graphics
            if (player2Position == 1 && e.KeyCode.ToString() == "O" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/1bv2.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3 || player1Position == 6)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 4 && e.KeyCode.ToString() == "O" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/4bv2.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3 || player1Position == 6 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 7 && e.KeyCode.ToString() == "O" && player2Select == 1)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/7bv2.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 6 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }


            ///////////////////////////
            //////////////////////////
            ///Protoman P2
            ///

            if (player2Position == 1 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1b.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1b.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4b.png");
                player2Position = 4;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2b.png");
                player2Position = 2;
            }

            //From Position 2
            if (player2Position == 2 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2b.png");
                player2Position = 2;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1b.png");
                player2Position = 1;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5b.png");
                player2Position = 5;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3b.png");
                player2Position = 3;
            }

            //From Position 3
            if (player2Position == 3 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3b.png");
                player2Position = 3;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2b.png");
                player2Position = 2;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6b.png");
                player2Position = 6;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3b.png");
                player2Position = 3;
            }

            //From Position 4
            if (player2Position == 4 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1b.png");
                player2Position = 1;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4b.png");
                player2Position = 4;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7b.png");
                player2Position = 7;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5b.png");
                player2Position = 5;
            }


            //From Position 5
            if (player2Position == 5 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2b.png");
                player2Position = 2;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4b.png");
                player2Position = 4;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8b.png");
                player2Position = 8;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6b.png");
                player2Position = 6;
            }

            //From Position 6
            if (player2Position == 6 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3b.png");
                player2Position = 3;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5b.png");
                player2Position = 5;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9b.png");
                player2Position = 9;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6b.png");
                player2Position = 6;
            }

            //From Position 7
            if (player2Position == 7 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4b.png");
                player2Position = 4;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7b.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7b.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8b.png");
                player2Position = 8;
            }

            //From Position 8
            if (player2Position == 8 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5b.png");
                player2Position = 5;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7b.png");
                player2Position = 7;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8b.png");
                player2Position = 8;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9b.png");
                player2Position = 9;
            }

            //From Position 9
            if (player2Position == 9 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6b.png");
                player2Position = 6;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8b.png");
                player2Position = 8;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9b.png");
                player2Position = 9;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9b.png");
                player2Position = 9;
            }


            //Protoman Sword Graphics P2
            if (player2Position == 1 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto2bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 2 || player1Position == 3)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto3bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 4 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto4bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto5bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 5 || player1Position == 6)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto6bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 6)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 7 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto7bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto8bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto9bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 9)
                {
                    P2SwordAttack();
                }

            }

            ////////////////////////////////////////
            ////////////////////////////////////////
            ///PROTOMAN P2 Special


            //Initial Special
            if (player2Select == 2 && e.KeyCode.ToString() == "O" && player2Special == false && player2SpecPP > 0)
            {
                player2Special = true;
            }
            if (player2Select == 2 && e.KeyCode.ToString() == "O" && player2Special == true)
            {
                player2Special = true;
            }


            if (player2Position == 1 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1bs.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1bs.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4bs.png");
                player2Position = 4;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2bs.png");
                player2Position = 2;
            }

            //From Position 2
            if (player2Position == 2 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2bs.png");
                player2Position = 2;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1bs.png");
                player2Position = 1;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5bs.png");
                player2Position = 5;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3bs.png");
                player2Position = 3;
            }

            //From Position 3
            if (player2Position == 3 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3bs.png");
                player2Position = 3;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2bs.png");
                player2Position = 2;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6bs.png");
                player2Position = 6;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3bs.png");
                player2Position = 3;
            }

            //From Position 4
            if (player2Position == 4 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto1bs.png");
                player2Position = 1;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4bs.png");
                player2Position = 4;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7bs.png");
                player2Position = 7;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5bs.png");
                player2Position = 5;
            }


            //From Position 5
            if (player2Position == 5 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto2bs.png");
                player2Position = 2;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4bs.png");
                player2Position = 4;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8bs.png");
                player2Position = 8;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6bs.png");
                player2Position = 6;
            }

            //From Position 6
            if (player2Position == 6 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto3bs.png");
                player2Position = 3;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5bs.png");
                player2Position = 5;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9bs.png");
                player2Position = 9;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6bs.png");
                player2Position = 6;
            }

            //From Position 7
            if (player2Position == 7 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto4bs.png");
                player2Position = 4;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7bs.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7bs.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8bs.png");
                player2Position = 8;
            }

            //From Position 8
            if (player2Position == 8 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5bs.png");
                player2Position = 5;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto7bs.png");
                player2Position = 7;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8bs.png");
                player2Position = 8;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9bs.png");
                player2Position = 9;
            }

            //From Position 9
            if (player2Position == 9 && e.KeyCode.ToString() == "I" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto6bs.png");
                player2Position = 6;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "J" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto8bs.png");
                player2Position = 8;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "K" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9bs.png");
                player2Position = 9;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "L" && player2Select == 2 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto9bs.png");
                player2Position = 9;
            }


            //Special Sword Graphics P2 Protoman
            if (player2Position == 1 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto1bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3 || player1Position == 6 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto2bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player2Position == 2 || player2Position == 3 || player2Position == 6 || player2Position == 8 || player2Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto3bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3 || player1Position == 4 || player1Position == 5 || player1Position == 6 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 4 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto4bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3 || player1Position == 4 || player1Position == 5 || player1Position == 6 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto5bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3 || player1Position == 5 || player1Position == 6 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto6bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3 || player1Position == 6 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 7 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto7bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3 || player1Position == 5 || player1Position == 6 || player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto8bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 3 || player1Position == 4 || player1Position == 5 || player1Position == 6 || player1Position == 8 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }
            if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 2 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/proto9bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/sword.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3 || player1Position == 5 || player1Position == 6 || player1Position == 9)
                {
                    P2SwordAttack();
                }

            }

            ////////////////////
            ///////////////////////
            ///P2 Meddy
            ///

            if (player2Position == 1 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1b.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1b.png");
                player2Position = 1;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4b.png");
                player2Position = 4;
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2b.png");
                player2Position = 2;
            }

            //From Position 2
            if (player2Position == 2 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2b.png");
                player2Position = 2;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1b.png");
                player2Position = 1;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5b.png");
                player2Position = 5;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3b.png");
                player2Position = 3;
            }

            //From Position 3
            if (player2Position == 3 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3b.png");
                player2Position = 3;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2b.png");
                player2Position = 2;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6b.png");
                player2Position = 6;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3b.png");
                player2Position = 3;
            }

            //From Position 4
            if (player2Position == 4 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1b.png");
                player2Position = 1;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4b.png");
                player2Position = 4;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7b.png");
                player2Position = 7;
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5b.png");
                player2Position = 5;
            }


            //From Position 5
            if (player2Position == 5 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2b.png");
                player2Position = 2;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4b.png");
                player2Position = 4;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8b.png");
                player2Position = 8;
            }

            else if (player2Position == 5 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6b.png");
                player2Position = 6;
            }

            //From Position 6
            if (player2Position == 6 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3b.png");
                player2Position = 2;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5b.png");
                player2Position = 5;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9b.png");
                player2Position = 9;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6b.png");
                player2Position = 6;
            }

            //From Position 7
            if (player2Position == 7 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4b.png");
                player2Position = 4;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7b.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7b.png");
                player2Position = 7;
            }

            else if (player2Position == 7 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8b.png");
                player2Position = 8;
            }

            //From Position 8
            if (player2Position == 8 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5b.png");
                player2Position = 5;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7b.png");
                player2Position = 7;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8b.png");
                player2Position = 8;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9b.png");
                player2Position = 9;
            }

            //From Position 9
            if (player2Position == 9 && e.KeyCode.ToString() == "I" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6b.png");
                player2Position = 6;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "J" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8b.png");
                player2Position = 8;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "K" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9b.png");
                player2Position = 9;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "L" && player2Select == 3)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9b.png");
                player2Position = 9;

            }

            //Shooting Graphics P1
            if (player2Position == 1 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3 && player2Special == false)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 4 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 7 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2BusterAttack();
                }

            }
            if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == false)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/buster.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2BusterAttack();
                }

            }

            /////P2 Meddy Special
            ///
            if (player2Select == 3 && e.KeyCode.ToString() == "O" && player2Special == false && player2MedSpec > 0)
            {
                player2Special = true;
            }
            if (player2Select == 3 && e.KeyCode.ToString() == "O" && player2Special == true)
            {
                player2Special = true;
            }

            if (player2Position == 1 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med1bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 1 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med2bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med3bs.png");
                P2MeddySpecial();
            }

            else if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 4 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med4bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 4 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med6bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 7 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med7bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 7 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med8bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec > 0)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med9bs.png");
                P2MeddySpecial();
            }
            else if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 3 && player2Special == true && player2MedSpec <= 0)
            {
                player2Special = false;
            }

            ////////////////////////
            /////P2 Gateman
            ///

            if (player2Position == 2 && e.KeyCode.ToString() == "I" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2b.png");
                player2Position = 2;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "J" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2b.png");
                player2Position = 2;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "K" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5b.png");
                player2Position = 5;
            }
            else if (player2Position == 2 && e.KeyCode.ToString() == "L" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate3b.png");
                player2Position = 3;
            }

            //From Position 3
            if (player2Position == 3 && e.KeyCode.ToString() == "I" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate3b.png");
                player2Position = 3;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "J" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2b.png");
                player2Position = 2;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "K" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate6b.png");
                player2Position = 6;
            }
            else if (player2Position == 3 && e.KeyCode.ToString() == "L" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate3b.png");
                player2Position = 3;
            }


            //From Position 5
            if (player2Position == 5 && e.KeyCode.ToString() == "I" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2b.png");
                player2Position = 2;
            }
            else if (player2Position == 5 && e.KeyCode.ToString() == "J" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5b.png");
                player2Position = 5;
            }
            else if (player2Position == 5 && e.KeyCode.ToString() == "K" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8b.png");
                player2Position = 8;
            }
            else if (player2Position == 5 && e.KeyCode.ToString() == "L" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate6b.png");
                player2Position = 6;
            }


            //From Position 6
            if (player2Position == 6 && e.KeyCode.ToString() == "I" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate3b.png");
                player2Position = 3;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "J" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5b.png");
                player2Position = 5;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "K" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate9b.png");
                player2Position = 9;
            }

            else if (player2Position == 6 && e.KeyCode.ToString() == "L" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate6b.png");
                player2Position = 6;
            }


            //From Position 8
            if (player2Position == 8 && e.KeyCode.ToString() == "I" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5b.png");
                player2Position = 5;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "J" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8b.png");
                player2Position = 8;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "K" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8b.png");
                player2Position = 8;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "L" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate9b.png");
                player2Position = 9;
            }

            //From Position 9
            if (player2Position == 9 && e.KeyCode.ToString() == "I" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate6b.png");
                player2Position = 6;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "J" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8b.png");
                player2Position = 8;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "K" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate9b.png");
                player2Position = 9;
            }

            else if (player2Position == 9 && e.KeyCode.ToString() == "L" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate9b.png");
                player2Position = 9;
            }



            //Shooting Graphics P2 Gateman
            if (player2Position == 2 && e.KeyCode.ToString() == "P" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate2bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2GateCannon();
                }

            }
            if (player2Position == 3 && e.KeyCode.ToString() == "P" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate3bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2GateCannon();
                }

            }
            if (player2Position == 5 && e.KeyCode.ToString() == "P" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate5bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2GateCannon();
                }

            }
            if (player2Position == 6 && e.KeyCode.ToString() == "P" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate6bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2GateCannon();
                }

            }
            if (player2Position == 8 && e.KeyCode.ToString() == "P" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate8bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2GateCannon();
                }

            }
            if (player2Position == 9 && e.KeyCode.ToString() == "P" && player2Select == 4)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Gate9bx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2GateCannon();
                }

            }

            /////////////////////////////////////
            ///P2 Gateman Special
            ///

            if (player2Select == 4 && e.KeyCode.ToString() == "O" && player2Special == false && player2SpecPP > 0)
            {
                player2Special = true;
                player2BlockPosition = 5;
                //I make Gateman invincible while Special is on by making his position "0"
                player2Position = 0;
            }
            if (player2Select == 4 && e.KeyCode.ToString() == "O" && player2Special == true)
            {
                player2Special = true;
            }
            if (player2Select == 4 && player2SpecPP == 0)
            {
                player2Special = false;
                player2BlockPosition = 0;
            }
            if (player2Select == 4 && player2Special == false && player2SpecPP == 0 && e.KeyCode.ToString() == "O")
            {
                player2Position = 5;
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5b.png");
            }

            ///////Weird Solution to preventing damage to gateman while special is on////
            ///

            if (player2BlockPosition == 2 && e.KeyCode.ToString() == "I" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2bs.png");
                player2BlockPosition = 2;
            }
            else if (player2BlockPosition == 2 && e.KeyCode.ToString() == "J" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2bs.png");
                player2BlockPosition = 2;
            }
            else if (player2BlockPosition == 2 && e.KeyCode.ToString() == "K" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5bs.png");
                player2BlockPosition = 5;
            }
            else if (player2BlockPosition == 2 && e.KeyCode.ToString() == "L" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate3bs.png");
                player2BlockPosition = 3;
            }

            //From Position 3
            if (player2BlockPosition == 3 && e.KeyCode.ToString() == "I" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate3bs.png");
                player2BlockPosition = 3;
            }
            else if (player2BlockPosition == 3 && e.KeyCode.ToString() == "J" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2bs.png");
                player2BlockPosition = 2;
            }
            else if (player2BlockPosition == 3 && e.KeyCode.ToString() == "K" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate6bs.png");
                player2BlockPosition = 6;
            }
            else if (player2BlockPosition == 3 && e.KeyCode.ToString() == "L" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate3bs.png");
                player2BlockPosition = 3;
            }

            //From Position 5
            if (player2BlockPosition == 5 && e.KeyCode.ToString() == "I" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2bs.png");
                player2BlockPosition = 2;
            }
            else if (player2BlockPosition == 5 && e.KeyCode.ToString() == "J" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5bs.png");
                player2BlockPosition = 5;
            }
            else if (player2BlockPosition == 5 && e.KeyCode.ToString() == "K" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8bs.png");
                player2BlockPosition = 8;
            }
            else if (player2BlockPosition == 5 && e.KeyCode.ToString() == "L" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate6bs.png");
                player2BlockPosition = 6;
            }


            //From Position 6
            if (player2BlockPosition == 6 && e.KeyCode.ToString() == "I" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate3bs.png");
                player2BlockPosition = 3;
            }

            else if (player2BlockPosition == 6 && e.KeyCode.ToString() == "J" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5bs.png");
                player2BlockPosition = 5;
            }

            else if (player2BlockPosition == 6 && e.KeyCode.ToString() == "K" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate9bs.png");
                player2BlockPosition = 9;
            }

            else if (player2BlockPosition == 6 && e.KeyCode.ToString() == "L" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate6bs.png");
                player2BlockPosition = 6;
            }

            //From Position 8
            if (player2BlockPosition == 8 && e.KeyCode.ToString() == "I" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5bs.png");
                player2BlockPosition = 5;
            }

            else if (player2Position == 8 && e.KeyCode.ToString() == "J" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8bs.png");
                player2BlockPosition = 8;
            }

            else if (player2BlockPosition == 8 && e.KeyCode.ToString() == "K" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8bs.png");
                player2BlockPosition = 8;
            }

            else if (player2BlockPosition == 8 && e.KeyCode.ToString() == "L" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate9bs.png");
                player2BlockPosition = 9;
            }

            //From Position 9
            if (player2BlockPosition == 9 && e.KeyCode.ToString() == "I" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate6bs.png");
                player2BlockPosition = 6;
            }

            else if (player2BlockPosition == 9 && e.KeyCode.ToString() == "J" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8bs.png");
                player2BlockPosition = 8;
            }

            else if (player2BlockPosition == 9 && e.KeyCode.ToString() == "K" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate9bs.png");
                player2BlockPosition = 9;
            }

            else if (player2BlockPosition == 9 && e.KeyCode.ToString() == "L" && player2Select == 4 && player2Special == true)
            {
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate9bs.png");
                player2BlockPosition = 9;
            }


            //Special Gate P1 Gateman
            if (player2BlockPosition == 2 && e.KeyCode.ToString() == "P" && player2Select == 4 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate2bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2GateCannon();
                }

            }
            if (player2BlockPosition == 3 && e.KeyCode.ToString() == "P" && player2Select == 4 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate3bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 1 || player1Position == 2 || player1Position == 3)
                {
                    P2GateCannon();
                }

            }

            if (player2BlockPosition == 5 && e.KeyCode.ToString() == "P" && player2Select == 4 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2GateCannon();
                }
            }
            if (player2BlockPosition == 6 && e.KeyCode.ToString() == "P" && player2Select == 4 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate6bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 4 || player1Position == 5 || player1Position == 6)
                {
                    P2GateCannon();
                }
            }

            if (player2BlockPosition == 8 && e.KeyCode.ToString() == "P" && player2Select == 4 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate8bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2GateCannon();
                }
            }
            if (player2BlockPosition == 9 && e.KeyCode.ToString() == "P" && player2Select == 4 && player2Special == true)
            {
                player2SpecPP = player2SpecPP - 1;
                if (player2SpecPP <= 0)
                {
                    player2Special = false;
                }
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate9bsx.png");
                player.SoundLocation = "C:/Users/noelj/source/repos/MMBN/MMBN/Resources/GateCannon.wav";
                player.Play();
                if (player1Position == 7 || player1Position == 8 || player1Position == 9)
                {
                    P2GateCannon();
                }
            }
            /////////////////////////
            /////////////////
            ///





        }

        private void rb1mega_CheckedChanged(object sender, EventArgs e)
        {
            if (rb1mega.Checked)
            {
                player1Select = 1;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5a.png");
                Renew();
            }
        }

        private void rb1proto_CheckedChanged(object sender, EventArgs e)
        {
            if (rb1proto.Checked)
            {
                player1Select = 2;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5.png");
                Renew();
            }
        }

        private void rb2mega_CheckedChanged(object sender, EventArgs e)
        {
            if (rb2mega.Checked)
            {
                player2Select = 1;
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/5b.png");
                Renew();
            }
        }

        private void rb2proto_CheckedChanged(object sender, EventArgs e)
        {
            if (rb2proto.Checked)
            {
                player2Select = 2;
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Proto5b.png");
                Renew();
            }
        }

        public void Renew()
        {
            player1Position = 5;
            player2Position = 5;
            player1HP = 500;
            player2HP = 500;
            player1SpecPP = 5;
            player2SpecPP = 5;
            p1Hp.Text = player1HP.ToString();
            p2Hp.Text = player2HP.ToString();
            player1MedSpec = 100;
            player2MedSpec = 100;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Game Created by Noel Bass ©2020");
        }

        private void rb1Med_CheckedChanged(object sender, EventArgs e)
        {
            if (rb1Med.Checked)
            {
                player1Select = 3;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5a.png");
                Renew();
            }
        }

        private void rb2Med_CheckedChanged(object sender, EventArgs e)
        {
            if (rb2Med.Checked)
            {
                player2Select = 3;
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/Med5b.png");
                Renew();
            }
        }

        private void rb1Gate_CheckedChanged(object sender, EventArgs e)
        {
            if (rb1Gate.Checked)
            {
                player1Select = 4;
                pb1.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5a.png");
                Renew();
            }
        }

        private void rb2Gate_CheckedChanged(object sender, EventArgs e)
        {
            if (rb2Gate.Checked)
            {
                player2Select = 4;
                pb2.Image = Image.FromFile("C:/Users/noelj/source/repos/MMBN/MMBN/Resources/gate5b.png");
                Renew();
            }
        }

        public void P1BusterAttack()
        {
            player2HP -= 40;
            p2Hp.Text = player2HP.ToString();
            if (player2HP <= 0)
            {
                MessageBox.Show("P2 DELETED");
                Renew();
            }
        }

        public void P1SwordAttack()
        {
            player2HP -= 80;
            p2Hp.Text = player2HP.ToString();
            if (player2HP <= 0)
            {
                MessageBox.Show("P2 DELETED");
                Renew();
            }
        }

        public void P2BusterAttack()
        {
            player1HP -= 40;
            p1Hp.Text = player1HP.ToString();
            if (player1HP <= 0)
            {
                MessageBox.Show("P1 DELETED");
                Renew();
            }
        }

        public void P2SwordAttack()
        {
            player1HP -= 80;
            p1Hp.Text = player1HP.ToString();
            if (player1HP <= 0)
            {
                MessageBox.Show("P1 DELETED");
                Renew();
            }
        }

        public void P1MeddySpecial()
        {
            player1MedSpec = player1MedSpec - 10;
            player1HP += 10;
            player2HP -= 10;
            p1Hp.Text = player1HP.ToString();
            p2Hp.Text = player2HP.ToString();
            if (player2HP <= 0)
            {
                MessageBox.Show("P2 DELETED");
                Renew();
            }
        }

        public void P2MeddySpecial()
        {
            player2MedSpec = player2MedSpec - 10;
            player2HP += 10;
            player1HP -= 10;
            p1Hp.Text = player1HP.ToString();
            p2Hp.Text = player2HP.ToString();
            if (player1HP <= 0)
            {
                MessageBox.Show("P1 DELETED");
                Renew();
            }
        }

        public void P1GateCannon()
        {
            player2HP -= 70;
            p2Hp.Text = player2HP.ToString();
            if (player2HP <= 0)
            {
                MessageBox.Show("P2 DELETED");
                Renew();
            }
        }

        public void P2GateCannon()
        {
            player1HP -= 70;
            p1Hp.Text = player1HP.ToString();
            if (player1HP <= 0)
            {
                MessageBox.Show("P1 DELETED");
                Renew();
            }
        }

        private void megamanControlsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MegamanControls mc = new MegamanControls();
            mc.Show();
        }

        public void P1HeatGutsAttack()
        {
            player2HP -= 100;
            p2Hp.Text = player2HP.ToString();
            if (player2HP <= 0)
            {
                MessageBox.Show("P2 DELETED");
                Renew();
            }
        }

        private void protomanControlsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProtomanControls pc = new ProtomanControls();
            pc.Show();
        }

        private void meddyControlsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MeddyControls medc = new MeddyControls();
            medc.Show();
        }

        private void gatemanControlsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GatemanControls gc = new GatemanControls();
            gc.Show();
        }
    }
}

