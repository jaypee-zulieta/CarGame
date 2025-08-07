using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarGame
{
    public partial class Form1 : Form
    {

        private const int MoveStep = 20;
        private int[] laneX = { 85, 140, 180 };
        private Random rnd = new Random();
        private List<int> activeLanes = new List<int>();
        

        public Form1()
        {
            InitializeComponent();
        }

        private void MoveCar(PictureBox car)
        {
            int speed = 10;
            car.Top += speed;

            if (car.Top > this.ClientSize.Height)
            {
                car.Top = -car.Height;

                int lane;
                int attempts = 0;

                do
                {
                    lane = laneX[rnd.Next(laneX.Length)];
                    attempts++;
                }
                while (activeLanes.Contains(lane) && attempts < 10);
                activeLanes.Add(lane);
                car.Left = lane;
            }
        }
    
        private void timer_Tick(object sender, EventArgs e)
        {
          
            activeLanes.Clear();
            MoveCar(pictureBox2);
            MoveCar(pictureBox3);
            MoveCar(pictureBox4);

           

            CheckCollision();
           
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                if (pictureBox1.Left - MoveStep >= 0)
                    pictureBox1.Left -= MoveStep;
                else pictureBox1.Left = 0;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                if (pictureBox1.Left + pictureBox1.Width + MoveStep <= this.ClientSize.Width)
                    pictureBox1.Left += MoveStep;
                else
                    pictureBox1.Left = this.ClientSize.Width - pictureBox1.Width;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CheckCollision()
        {
            if(pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds) || 
                pictureBox1.Bounds.IntersectsWith(pictureBox3.Bounds) ||
                pictureBox1.Bounds.IntersectsWith(pictureBox4.Bounds))
            {
                timer.Stop();
                MessageBox.Show("Game Over!", "Collision Detected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

        }

       
        
       
    }
}
