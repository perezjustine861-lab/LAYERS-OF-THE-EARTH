using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Drawing.Point;

namespace LAYERS_OF_THE_EARTH
{
    public partial class ScimulationLOTA : Form
    {
        //
        // GLOBAL VARIABLES
        //
        bool isActive = false;
        bool isSimActive = false;
        bool isSimulating = false;

        //
        // INITIALIZATION
        // 
        public ScimulationLOTA()
        {
            InitializeComponent();
        }

        //
        // SINGLE INITIALIZATION
        //
        private void Scimulation_Load(object sender, EventArgs e)
        {
            // set order to ToolsBox
            ThermoBtn.Parent = ToolsBox;
            BaroBtn.Parent = ToolsBox;
            SamplerBtn.Parent = ToolsBox;
            AgeBtn.Parent = ToolsBox;
            DensityBtn.Parent = ToolsBox;

            // set order to SimBox
            DrillDeepBtn.Parent = SimBox;
            DrillPressureBtn.Parent = SimBox;

            // set to invisible
            ToolsBox.Visible = false;
            SimBox.Visible = false;
            SimExitBtn.Visible = false;
            ThermoUsableA.Visible = false;
            ThermoUsableB.Visible = false;
            BaroUsableA.Visible = false;
            BaroUsableB.Visible = false;
            SamplerUsable.Visible = false;
            AgeUsable.Visible = false;
            DensityUsable.Visible = false;
            SimDeepBox.Visible = false;
            SimPressureBox.Visible = false;
            SimPlayBtn.Visible = false;
            SpecialSimExitBtn.Visible = false;

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //
        // ACTIONS
        //
        // First-order clicks
        //toolsbtn-key
        private void ToolsBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                ToolsBox.Visible = true;

                SimBtn.Enabled = false;
                SimBtn.BackColor = Color.Gray;

                isActive = true;
            }
            else
            {
                ToolsBox.Visible = false;

                SimBtn.Enabled = true;
                SimBtn.BackColor = Color.Gold;

                isActive = false;
            }
        }
        private void ToolsBtn_MouseHover(object sender, EventArgs e)
        {
            ToolsBtn.BackColor = Color.Black;
        }
        private void ToolsBtn_MouseLeave(object sender, EventArgs e)
        {
            ToolsBtn.BackColor = Color.Yellow;
        }
        private void ToolsBtn_MouseDown(object sender, MouseEventArgs e)
        {
            Point preLocation = ToolsBtn.Location;
            Size preSize = ToolsBtn.Size;

            ToolsBtn.Size = new Size(preSize.Width, preSize.Height - 6);
            ToolsBtn.Location = new Point(preLocation.X, preLocation.Y + 6);

        }
        private void ToolsBtn_MouseUp(object sender, MouseEventArgs e)
        {
            Point preLocation = ToolsBtn.Location;
            Size preSize = ToolsBtn.Size;

            ToolsBtn.Size = new Size(preSize.Width, preSize.Height + 6);
            ToolsBtn.Location = new Point(preLocation.X, preLocation.Y - 6);
        }

        //simbtn-key
        private void SimBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                SimBox.Visible = true;

                ToolsBtn.Enabled = false;
                ToolsBtn.BackColor = Color.Gray;
                isActive = true;
            }
            else
            {
                SimBox.Visible = false;

                ToolsBtn.Enabled = true;
                ToolsBtn.BackColor = Color.Yellow;
                isActive = false;
            }
        }
        private void SimBtn_MouseHover(object sender, EventArgs e)
        {
            SimBtn.BackColor = Color.Black;
        }

        private void SimBtn_MouseLeave(object sender, EventArgs e)
        {
            SimBtn.BackColor = Color.Gold;
        }
        private void SimBtn_MouseDown(object sender, MouseEventArgs e)
        {
            Point preLocation = SimBtn.Location;
            Size preSize = SimBtn.Size;

            SimBtn.Size = new Size(preSize.Width, preSize.Height - 6);
            SimBtn.Location = new Point(preLocation.X, preLocation.Y + 6);
        }

        private void SimBtn_MouseUp(object sender, MouseEventArgs e)
        {
            Point preLocation = SimBtn.Location;
            Size preSize = SimBtn.Size;

            SimBtn.Size = new Size(preSize.Width, preSize.Height + 6);
            SimBtn.Location = new Point(preLocation.X, preLocation.Y - 6);
        }

        // Second-order clicks
        //thermobtn-key
        private void ThermoBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                BaroBtn.Enabled = false;
                SamplerBtn.Enabled = false;
                AgeBtn.Enabled = false;
                DensityBtn.Enabled = false;

                BaroBtn.BackColor = Color.Gray;
                SamplerBtn.BackColor = Color.Gray;
                AgeBtn.BackColor = Color.Gray;
                DensityBtn.BackColor = Color.Gray;

                ThermoUsableA.Visible = true;
                ThermoUsableB.Visible = true;

                isActive = true;
            }
            else
            {
                BaroBtn.Enabled = true;
                SamplerBtn.Enabled = true;
                AgeBtn.Enabled = true;
                DensityBtn.Enabled = true;

                BaroBtn.BackColor = Color.Salmon;
                SamplerBtn.BackColor = Color.SpringGreen;
                AgeBtn.BackColor = Color.Turquoise;
                DensityBtn.BackColor = Color.Indigo;

                ThermoUsableA.Visible = false;
                ThermoUsableB.Visible = false;

                isActive = false;
            }
        }
        private void ThermoBtn_MouseHover(object sender, EventArgs e)
        {
            ThermoBtn.BackColor = Color.Black;
        }

        private void ThermoBtn_MouseLeave(object sender, EventArgs e)
        {
            ThermoBtn.BackColor = Color.RosyBrown;
        }

        //barobtn-key
        private void BaroBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                ThermoBtn.Enabled = false;
                SamplerBtn.Enabled = false;
                AgeBtn.Enabled = false;
                DensityBtn.Enabled = false;

                ThermoBtn.BackColor = Color.Gray;
                SamplerBtn.BackColor = Color.Gray;
                AgeBtn.BackColor = Color.Gray;
                DensityBtn.BackColor = Color.Gray;

                BaroUsableA.Visible = true;
                BaroUsableB.Visible = true;

                isActive = true;
            }
            else
            {
                ThermoBtn.Enabled = true;
                SamplerBtn.Enabled = true;
                AgeBtn.Enabled = true;
                DensityBtn.Enabled = true;

                ThermoBtn.BackColor = Color.RosyBrown;
                SamplerBtn.BackColor = Color.SpringGreen;
                AgeBtn.BackColor = Color.Turquoise;
                DensityBtn.BackColor = Color.Indigo;

                BaroUsableA.Visible = false;
                BaroUsableB.Visible = false;

                isActive = true;
            }
        }
        private void BaroBtn_MouseHover(object sender, EventArgs e)
        {
            BaroBtn.BackColor = Color.Black;
        }

        private void BaroBtn_MouseLeave(object sender, EventArgs e)
        {
            BaroBtn.BackColor = Color.Salmon;
        }

        //samplerbtn-key
        private void SamplerBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                ThermoBtn.Enabled = false;
                BaroBtn.Enabled = false;
                AgeBtn.Enabled = false;
                DensityBtn.Enabled = false;

                ThermoBtn.BackColor = Color.Gray;
                BaroBtn.BackColor = Color.Gray;
                AgeBtn.BackColor = Color.Gray;
                DensityBtn.BackColor = Color.Gray;

                SamplerUsable.Visible = true;

                isActive = true;
            }
            else
            {
                ThermoBtn.Enabled = true;
                BaroBtn.Enabled = true;
                AgeBtn.Enabled = true;
                DensityBtn.Enabled = true;

                ThermoBtn.BackColor = Color.RosyBrown;
                BaroBtn.BackColor = Color.Salmon;
                AgeBtn.BackColor = Color.Turquoise;
                DensityBtn.BackColor = Color.Indigo;

                SamplerUsable.Visible = false;

                isActive = false;
            }
        }
        private void SamplerBtn_MouseHover(object sender, EventArgs e)
        {
            SamplerBtn.BackColor = Color.Black;
        }

        private void SamplerBtn_MouseLeave(object sender, EventArgs e)
        {
            SamplerBtn.BackColor = Color.SpringGreen;
        }

        //agebtn-key
        private void AgeBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                ThermoBtn.Enabled = false;
                BaroBtn.Enabled = false;
                SamplerBtn.Enabled = false;
                DensityBtn.Enabled = false;

                ThermoBtn.BackColor = Color.Gray;
                BaroBtn.BackColor = Color.Gray;
                SamplerBtn.BackColor = Color.Gray;
                DensityBtn.BackColor = Color.Gray;

                AgeUsable.Visible = true;

                isActive = true;
            }
            else
            {
                ThermoBtn.Enabled = true;
                BaroBtn.Enabled = true;
                SamplerBtn.Enabled = true;
                DensityBtn.Enabled = true;

                ThermoBtn.BackColor = Color.RosyBrown;
                BaroBtn.BackColor = Color.Salmon;
                SamplerBtn.BackColor = Color.SpringGreen;
                DensityBtn.BackColor = Color.Indigo;

                AgeUsable.Visible = false;

                isActive = false;
            }
        }
        private void AgeBtn_MouseHover(object sender, EventArgs e)
        {
            AgeBtn.BackColor = Color.Black;
        }

        private void AgeBtn_MouseLeave(object sender, EventArgs e)
        {
            AgeBtn.BackColor = Color.Turquoise;
        }

        //densitybtn-key
        private void DensityBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                ThermoBtn.Enabled = false;
                BaroBtn.Enabled = false;
                SamplerBtn.Enabled = false;
                AgeBtn.Enabled = false;

                ThermoBtn.BackColor = Color.Gray;
                BaroBtn.BackColor = Color.Gray;
                SamplerBtn.BackColor = Color.Gray;
                AgeBtn.BackColor = Color.Gray;

                DensityUsable.Visible = true;

                isActive = true;
            }
            else
            {
                ThermoBtn.Enabled = true;
                BaroBtn.Enabled = true;
                SamplerBtn.Enabled = true;
                AgeBtn.Enabled = true;

                ThermoBtn.BackColor = Color.RosyBrown;
                BaroBtn.BackColor = Color.Salmon;
                SamplerBtn.BackColor = Color.SpringGreen;
                AgeBtn.BackColor = Color.Turquoise;

                DensityUsable.Visible = false;

                isActive = false;
            }
        }
        private void DensityBtn_MouseHover(object sender, EventArgs e)
        {
            DensityBtn.BackColor = Color.Black;
        }

        private void DensityBtn_MouseLeave(object sender, EventArgs e)
        {
            DensityBtn.BackColor = Color.Indigo;
        }

        //drilldeepbtn-key
        private void DrillDeepBtn_Click(object sender, EventArgs e)
        {
            if (!isActive)
            {
                SimDeepBox.Visible = true;
                SimPlayBtn.Visible = true;
                SimExitBtn.Visible = true;
                ToolsBtn.Visible = false;
                SimBtn.Visible = false;
                SimBox.Visible = false;
                ExitBtn.Visible = false;

                isActive = true;
            }
            else
            {
                SimDeepBox.Visible = false;
                SimPlayBtn.Visible = false;
                SimExitBtn.Visible = false;
                ToolsBtn.Visible = true;
                SimBtn.Visible = true;
                SimBox.Visible = true;
                ExitBtn.Visible = true;

                isActive = false;
            }
        }

        private void DrillDeepBtn_MouseHover(object sender, EventArgs e)
        {
            DrillDeepBtn.BackColor = Color.Black;
        }

        private void DrillDeepBtn_MouseLeave(object sender, EventArgs e)
        {
            DrillDeepBtn.BackColor = Color.Magenta;
        }

        //drillpressurebtn-key
        private void DrillPressureBtn_Click(object sender, EventArgs e)
        {
            if (!isSimActive)
            {
                SimPressureBox.Visible = true;
                SimPlayBtn.Visible = true;
                SimExitBtn.Visible = true;
                ToolsBtn.Visible = false;
                SimBtn.Visible = false;
                SimBox.Visible = false;
                ExitBtn.Visible = false;

                isSimActive = true;
            }
            else
            {
                SimPressureBox.Visible = false;
                SimPlayBtn.Visible = false;
                SimExitBtn.Visible = false;
                ToolsBtn.Visible = true;
                SimBtn.Visible = true;
                SimBox.Visible = true;
                ExitBtn.Visible = true;

                isSimActive = false;
            }
        }
        private void DrillPressureBtn_MouseHover(object sender, EventArgs e)
        {
            DrillPressureBtn.BackColor = Color.Black;
        }
        private void DrillPressureBtn_MouseLeave(object sender, EventArgs e)
        {
            DrillPressureBtn.BackColor = Color.DeepSkyBlue;
        }

        // Third-order clicks
        //simplaybtn-key
        private void SimPlayBtn_Click(object sender, EventArgs e)
        {

        }

        //simplaybtn-key
        private void SimExitBtn_Click(object sender, EventArgs e)
        {
            SimExitBtn.Visible = false;
            SimDeepBox.Visible = false;
            SimPressureBox.Visible = false;
            SimPlayBtn.Visible = false;
            isSimulating = false;

            DrillDeepBtn.BackColor = Color.Magenta;
            DrillPressureBtn.BackColor = Color.DeepSkyBlue;

            DrillDeepBtn.Enabled = true;
            DrillPressureBtn.Enabled = true;

            ExitBtn.Visible = true;
            SimBtn.Visible = true;
            SimBox.Visible = true;
            ToolsBtn.Visible = true;

        }
    }
}
