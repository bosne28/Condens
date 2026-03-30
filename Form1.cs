using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Series;

namespace Condens
{
    public partial class Form1 : Form
    {

        public static LineSeries GenerateHalfSineWave(double x1, double y1,double x2, double y2, int numberOfPoints)
        {
            if (numberOfPoints <= 1)
            {
                throw new ArgumentException("Number of points must be greater than 1.");
            }

            var points = new LineSeries
            {
                Title = "Ps",
                MarkerType = MarkerType.None,
                MarkerSize = 4,
                MarkerStroke = OxyColors.Black,
                MarkerFill = OxyColors.Blue,
                Color = OxyColors.Red,
                TrackerFormatString = "{0}\nPs: {4:0.00}",
                CanTrackerInterpolatePoints = false
            };

            double cx1 = x1 + 0.33 * (x2 - x1);
            double cy1 = y1;
            double cx2 = x1 + 0.67 * (x2 - x1);
            double cy2 = y2;

            for (int i = 0; i < numberOfPoints; i++)
            {
                double t = i / (double)(numberOfPoints - 1);

                double x = (1 - t) * (1 - t) * (1 - t) * x1 + 3 * (1 - t) * (1 - t) * t * cx1 + 3 * (1 - t) * t * t * cx2 + t * t * t * x2;
                double y = (1 - t) * (1 - t) * (1 - t) * y1 + 3 * (1 - t) * (1 - t) * t * cy1 + 3 * (1 - t) * t * t * cy2 + t * t * t * y2;

                points.Points.Add(new DataPoint(x, y));
            }


            return points;
        }

    
        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;


        }

        private void d_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (listl.Items.Count > 0 && listu.Items.Count>0)
            {
                listl.SelectedIndex = listd.SelectedIndex;
                listu.SelectedIndex = listd.SelectedIndex;
            }
        }
        private void listu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listl.Items.Count > 0 && listd.Items.Count > 0)
            {
                listd.SelectedIndex = listu.SelectedIndex;
                listl.SelectedIndex = listu.SelectedIndex;
            }
        }

        private void listl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listd.Items.Count > 0 && listu.Items.Count > 0)
            {
                listd.SelectedIndex = listd.SelectedIndex;
                listu.SelectedIndex = listl.SelectedIndex;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (double.TryParse(textBoxd.Text, out _) &&
                double.TryParse(textBoxu.Text, out _) &&
                double.TryParse(textBoxl.Text, out _))
            {
                listd.Items.Add(textBoxd.Text);
                listu.Items.Add(textBoxu.Text);
                listl.Items.Add(textBoxl.Text);
            }
            else
            {
                MessageBox.Show("Introduceti doar valori numerice!","Date eronate",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                int x = listl.SelectedIndex;
                listl.Items.Remove(listl.SelectedItem);
                listd.SelectedIndex = x;
                listd.Items.Remove(listd.SelectedItem);
                listu.SelectedIndex = x;
                listu.Items.Remove(listu.SelectedItem);
            
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listd.Items.Count <= 0) { MessageBox.Show("Introduceti datele complete!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            else
            {
                label17.Visible = true;
                label18.Visible = true;
                pictureBox1.Visible = true;
                listBoxP.Visible = true;
                listBoxPs.Visible = true;
                listBoxR.Visible = true;
                listBoxt.Visible = true;
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                textBoxl.Enabled = false;
                textBoxd.Enabled = false;
                textBoxfe.Enabled = false;
                textBoxfi.Enabled = false;
                textBoxu.Enabled = false;
                textBoxti.Enabled = false;
                textBoxte.Enabled = false;
                plotView1.Visible = true;
                comboBox1.Enabled = false;
                int i;
                int n;
                n = listl.Items.Count;
                double[] l = new double[n + 1];
                double[] d = new double[n + 1];
                double[] u = new double[n + 1];
                double[] Rv = new double[n + 1];
                double[] P = new double[n + 1];
                double[] R = new double[n + 1];
                double[] t = new double[n + 1];
                double[] Pst = new double[n + 1];
                Rv[0] = 0;
                double ti, fi, te, fe, SumCurrRv, SumCurrR;
                double Rsi = 0.125;
                double Rse = 0.042;
                R[0] = Rsi + Rse;
                double.TryParse(textBoxfi.Text, out fi);
                fi = fi / 100;
                double.TryParse(textBoxte.Text, out te);
                double.TryParse(textBoxfe.Text, out fe);
                fe = fe / 100;
                double.TryParse(textBoxti.Text, out ti);
                double Psti, Pste, Pstsi, Pstse;
                if (ti >= 0) Psti = 610.5 * Math.Pow(Math.E, (17.269 * ti / (237.3 + ti)));
                else Psti = 610.5 * Math.Pow(Math.E, (21.875 * ti / (265.5 - ti)));
                if (te >= 0) Pste = 610.5 * Math.Pow(Math.E, (17.269 * te / (237.3 + te)));
                else Pste = 610.5 * Math.Pow(Math.E, (21.875 * te / (265.5 + te)));
                double Pi = fi * Psti;
                double Pe = fe * Pste;
                listBoxP.Items.Add(" Pi = " + Pi.ToString("0.0000") + "Pa");
                listBoxPs.Items.Add(" Pₛᶿⁱ = " + Psti.ToString("0.0000") + "Pa");
                listBoxPs.Items.Add(" Pₛᶿᵉ = " + Pste.ToString("0.0000") + "Pa");
                for (i = 1; i <= n; i++)
                {
                    l[i] = double.Parse(listl.Items[i - 1].ToString());
                    d[i] = double.Parse(listd.Items[i - 1].ToString());
                    u[i] = double.Parse(listu.Items[i - 1].ToString());
                    Rv[i] = 50 * d[i]/100 * u[i];
                    Rv[0] += Rv[i];
                    R[i] = (d[i]/100) / l[i];
                    R[0] += R[i];
                    listBoxR.Items.Add("R" + i.ToString() + " = " + R[i].ToString("0.0000") + "x 10⁸ m²K / W");
                    listBoxR.Items.Add("Rv" + i.ToString() + " = " + (Rv[i] / 1000).ToString("0.000"));

                }
                listBoxR.Items.Add("Rₜ = " + R[0].ToString("0.0000") + "x 10⁸ m²K / W");
                for (i = 1; i < n; i++)
                {
                    SumCurrRv = 0;
                    for (int j = 1; j <= i; j++) SumCurrRv += Rv[j];
                    P[i] = Pi - (SumCurrRv / Rv[0] * (Pi - Pe));
                    listBoxP.Items.Add(" P" + i.ToString() + "= " + P[i].ToString("0.0000") + "Pa");
                    SumCurrR = 0;
                    for (int j = 1; j <= i; j++) SumCurrR += R[j];
                    t[i] = ti - ((SumCurrR + Rsi) / R[0] * (ti - te));
                    listBoxt.Items.Add("θ" + i.ToString() + " = " + t[i].ToString("0.0000") + "°C");
                    if (t[i] >= 0) Pst[i] = 610.5 * Math.Pow(Math.E, (17.269 * t[i] / (237.3 + t[i])));

                    else Pst[i] = 610.5 * Math.Pow(Math.E, (21.875 * t[i] / (265.5 + t[i])));
                    listBoxPs.Items.Add(" Pₛᶿ" + i.ToString() + " = " + Pst[i].ToString("0.0000") + "Pa");
                }

                double tsi, tse;
                tsi = ti - ((Rsi / R[0]) * (ti - te));
                double rsum = 0.125;
                for (i = 1; i <= listd.Items.Count; i++) rsum += R[i];
                listBoxt.Items.Add("θₛᵢ = " + tsi.ToString("0.00") + "°C");
                tse = ti - ((rsum / R[0]) * (ti - te));
                listBoxt.Items.Add("θₛₑ = " + tse.ToString("0.00") + "°C");
                if (tsi >= 0) Pstsi = 610.5 * Math.Pow(Math.E, (17.269 * tsi / (237.3 + tsi)));
                else Pstsi = 610.5 * Math.Pow(Math.E, (21.875 * tsi / (265.5 + tsi)));
                if (tse >= 0) Pstse = 610.5 * Math.Pow(Math.E, (17.269 * tse / (237.3 + tse)));
                else Pstse = 610.5 * Math.Pow(Math.E, (21.875 * tse / (265.5 + tse)));
                listBoxPs.Items.Add(" Pₛᶿˢⁱ" + " = " + Pstsi.ToString("0.0000") + "Pa");
                listBoxPs.Items.Add(" Pₛᶿˢᵉ" + " = " + Pstse.ToString("0.0000") + "Pa");
                //fill lists
                listBoxP.Items.Add(" Pe = " + Pe.ToString("0.0000") + "Pa");


                // Create a PlotModel
                var plotModel = new PlotModel
                {
                    Title = "                    .",
                };
                var Piline = new LineSeries
                {
                    Title = "P",
                    MarkerType = MarkerType.None,
                    MarkerSize = 4,
                    MarkerStroke = OxyColors.Black,
                    MarkerFill = OxyColors.Blue,
                    Color = OxyColors.Blue,
                    TrackerFormatString = "{0}\nP: {4:0.00}",
                    CanTrackerInterpolatePoints = false

                };
                Piline.Points.Add(new DataPoint(0 - d[1], Pi));
                Piline.Points.Add(new DataPoint(0, Pi));
                var stratextern = new LineSeries
                {
                    MarkerType = MarkerType.None,
                    MarkerSize = 4,
                    MarkerStroke = OxyColors.Black,
                    MarkerFill = OxyColors.Blue,
                    Color = OxyColors.Transparent,
                    TrackerFormatString = "",
                    CanTrackerInterpolatePoints = false

                };
                var stratextern2 = new LineSeries
                {

                    MarkerType = MarkerType.None,
                    MarkerSize = 4,
                    MarkerStroke = OxyColors.Black,
                    MarkerFill = OxyColors.Blue,
                    Color = OxyColors.Transparent,
                    TrackerFormatString = "",
                    CanTrackerInterpolatePoints = false


                };
                var stratextern3 = new LineSeries
                {

                    Title = "Suprafata",
                    MarkerType = MarkerType.None,
                    MarkerSize = 4,
                    MarkerStroke = OxyColors.Black,
                    MarkerFill = OxyColors.Red,
                    Color = OxyColors.Black,
                    TrackerFormatString = "",
                    CanTrackerInterpolatePoints = false


                };
                double x, y;
                x = 0 - d[1]; y = Pstsi + 0.1 * Pstsi;
                stratextern3.Points.Add(new DataPoint(0, y));
                stratextern.Points.Add(new DataPoint(0 - d[1], y));
                y = 0;
                stratextern.Points.Add(new DataPoint(0 - d[1], y));
                x = 0;
                stratextern3.Points.Add(new DataPoint(0, 0));
                plotModel.Series.Add(stratextern);
                plotModel.Series.Add(stratextern3);
                for (i = 1; i <= listd.Items.Count; i++)
                {
                    x += d[i];
                    y = Pstsi + 0.1 * Pstsi;
                    var stratnou = new LineSeries
                    {
                        Title = "Suprafata",
                        MarkerType = MarkerType.None,
                        MarkerSize = 4,
                        MarkerStroke = OxyColors.Black,
                        MarkerFill = OxyColors.Red,
                        Color = OxyColors.Black,
                        TrackerFormatString = "",
                        CanTrackerInterpolatePoints = false
                    };
                    stratnou.Points.Add(new DataPoint(x, y));
                    stratnou.Points.Add(new DataPoint(x, 0));
                    plotModel.Series.Add(stratnou);
                }

                y = Pstsi + 0.3 * Pstsi;
                stratextern2.Points.Add(new DataPoint(x + d[1] / 2, y));
                y = 0;
                stratextern2.Points.Add(new DataPoint(x + d[1] / 2, y));
                plotModel.Series.Add(stratextern2);
                plotModel.Series.Add(Piline);
                x = 0;
                y = Pi;
                for (i = 1; i < listd.Items.Count; i++)
                {
                    var PXline = new LineSeries
                    {
                        Title = "P",
                        MarkerType = MarkerType.None,
                        MarkerSize = 4,
                        MarkerStroke = OxyColors.Black,
                        MarkerFill = OxyColors.Blue,
                        Color = OxyColors.Blue,
                        TrackerFormatString = "{0}\nP: {4:0.00}",
                        CanTrackerInterpolatePoints = false

                    };
                    PXline.Points.Add(new DataPoint(x, y));
                    x += d[i];
                    y = P[i];
                    PXline.Points.Add(new DataPoint(x, y));
                    plotModel.Series.Add(PXline);

                }

                var PXeline = new LineSeries
                {
                    Title = "P",
                    MarkerType = MarkerType.None,
                    MarkerSize = 4,
                    MarkerStroke = OxyColors.Black,
                    MarkerFill = OxyColors.Blue,
                    Color = OxyColors.Blue,
                    TrackerFormatString = "{0}\nP: {4:0.00}",
                    CanTrackerInterpolatePoints = false

                };
                PXeline.Points.Add(new DataPoint(x, y));
                y = Pe;
                PXeline.Points.Add(new DataPoint(x + d[i], y));
                plotModel.Series.Add(PXeline);
                var Peline = new LineSeries
                {
                    Title = "P",
                    MarkerType = MarkerType.None,
                    MarkerSize = 4,
                    MarkerStroke = OxyColors.Black,
                    MarkerFill = OxyColors.Blue,
                    Color = OxyColors.Blue,
                    TrackerFormatString = "{0}\nP: {4:0.00}",
                    CanTrackerInterpolatePoints = false

                };
                Peline.Points.Add(new DataPoint(x + d[i], y));
                x += d[1] + d[i];
                y = Pe;
                Peline.Points.Add(new DataPoint(x, y));
                plotModel.Series.Add(Peline);
                plotView1.Model = plotModel;
                x = 0;
                y = Pstsi;
                plotModel.Series.Add(GenerateHalfSineWave(0 - d[1], Psti, x, y, 3000));
                double x2, y2;
                x2 = x;
                for (i = 1; i < listd.Items.Count; i++)
                {
                    x2 += d[i];
                    y2 = Pst[i];
                    plotModel.Series.Add(GenerateHalfSineWave(x, y, x2, y2, 3000));
                    x = x2;
                    y = y2;
                }
                plotModel.Series.Add(GenerateHalfSineWave(x, y, x2 + d[i], Pstse, 3000));
                plotModel.Series.Add(GenerateHalfSineWave(x2 + d[i], Pstse, x2 + d[i] + d[i], Pste, 3000));
            }
        }
        private void plotView1_Click(object sender, EventArgs e)
        {

        }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 1)
            {
                textBoxl.Text = "1,74";
                textBoxu.Text = "21,3";
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
            }
            if (comboBox1.SelectedIndex == 2)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,27";
                textBoxu.Text = "4,2";
            }
            if (comboBox1.SelectedIndex == 3)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,93";
                textBoxu.Text = "7,1";
            }
            if (comboBox1.SelectedIndex == 4)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,87";
                textBoxu.Text = "8,5";
            }
            if (comboBox1.SelectedIndex == 5)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,7";
                textBoxu.Text = "5,3";
            }
            if (comboBox1.SelectedIndex == 6)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,042";
                textBoxu.Text = "1,1";
            }
            if (comboBox1.SelectedIndex == 7)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "1,16";
                textBoxu.Text = "0";
            }
            if (comboBox1.SelectedIndex == 8)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,17";
                textBoxu.Text = "10,4";
            }
            if (comboBox1.SelectedIndex == 9)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,23";
                textBoxu.Text = "11,3";
            }
            if (comboBox1.SelectedIndex == 10)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,8";
                textBoxu.Text = "6,1";
            }
            if (comboBox1.SelectedIndex == 11)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,7";
                textBoxu.Text = "5";
            }
            if (comboBox1.SelectedIndex == 12)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,46";
                textBoxu.Text = "4,1";
            }
            if (comboBox1.SelectedIndex == 13)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,3";
                textBoxu.Text = "4,3";
            }
            if (comboBox1.SelectedIndex == 14)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "58";
                textBoxu.Text = "999999999999999";
            }
            if (comboBox1.SelectedIndex == 15)
            {
                textBoxl.Enabled = false;
                textBoxu.Enabled = false;
                textBoxl.Text = "0,044";
                textBoxu.Text = "30";
            }
            if (comboBox1.SelectedIndex == 0)
            {
                textBoxl.Enabled = true;
                textBoxu.Enabled = true;
                textBoxl.Clear();
                textBoxu.Clear();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Restart();
            Environment.Exit(0);
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listl.Items.Clear();
            listd.Items.Clear();
            listu.Items.Clear();
            textBoxfe.Clear();
            textBoxfi.Clear();
            textBoxte.Clear();
            textBoxti.Clear();
            textBoxfe.Text = "80";
            textBoxfi.Text = "60";
            textBoxte.Text = "-12";
            textBoxti.Text = "20";
            listd.Items.Add("12");
            listd.Items.Add("8");
            listd.Items.Add("8");
            listu.Items.Add("21.3");
            listu.Items.Add("1.1");
            listu.Items.Add("21.3");
            listl.Items.Add("1.74");
            listl.Items.Add("0.04");
            listl.Items.Add("1.74");

        }
    }
        
        
}
