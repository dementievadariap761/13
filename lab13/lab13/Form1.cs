using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab13
{
    public partial class Form1 : Form
    {
        private ConstructionController controller;
        public Form1()
        {
            InitializeComponent();
            controller = new ConstructionController();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            controller.NextStep();
            UpdateList();

            if (controller.AllFinished())
            {
                timer1.Stop();
                MessageBox.Show("Місто побудовано");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddHouse_Click(object sender, EventArgs e)
        {
            controller.events.Subscribe( new House());
            UpdateList();
        }

        private void btnAddSchool_Click(object sender, EventArgs e)
        {
            controller.events.Subscribe( new School());
            UpdateList();
        }

        private void UpdateList()
        {
            listBoxStatus.Items.Clear();

            foreach (var b in controller.events.GetListeners())
                listBoxStatus.Items.Add(b.GetStatus());
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Interval = 2000;
            if (!controller.HasBuildings())
            {
                MessageBox.Show("додайте будівлі");
                return;
            }

            timer1.Start();
        }

        private void btnAddHospital_Click(object sender, EventArgs e)
        {
            controller.events.Subscribe( new Hospital());
            UpdateList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            MessageBox.Show("Будівництво зупинено");

        }
    }
}
