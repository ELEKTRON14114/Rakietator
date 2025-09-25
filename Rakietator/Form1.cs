using ScottPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rakietator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           double[] data = new double[35000];
           double[] time = new double[35000];
           string path = @"D:\cisnienie.txt";

            PLOT_PRESURE.Plot.FigureBackground.Color = ScottPlot.Color.FromHex("#181818");
            PLOT_PRESURE.Plot.DataBackground.Color = ScottPlot.Color.FromHex("#1f1f1f");

            PLOT_TEMP.Plot.FigureBackground.Color = ScottPlot.Color.FromHex("#181818");
            PLOT_TEMP.Plot.DataBackground.Color = ScottPlot.Color.FromHex("#1f1f1f");

            PLOT_3.Plot.FigureBackground.Color = ScottPlot.Color.FromHex("#181818");
            PLOT_3.Plot.DataBackground.Color = ScottPlot.Color.FromHex("#1f1f1f");



            // change axis and grid colors
            PLOT_PRESURE.Plot.Axes.Color(ScottPlot.Color.FromHex("#d7d7d7"));
            PLOT_PRESURE.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#404040");

            PLOT_TEMP.Plot.Axes.Color(ScottPlot.Color.FromHex("#d7d7d7"));
            PLOT_TEMP.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#404040");

            PLOT_3.Plot.Axes.Color(ScottPlot.Color.FromHex("#d7d7d7"));
            PLOT_3.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#404040");




            // change legend colors
            PLOT_PRESURE.Plot.Legend.BackgroundColor = ScottPlot.Color.FromHex("#404040");
            PLOT_PRESURE.Plot.Legend.FontColor = ScottPlot.Color.FromHex("#d7d7d7");
            PLOT_PRESURE.Plot.Legend.OutlineColor = ScottPlot.Color.FromHex("#d7d7d7");

            PLOT_TEMP.Plot.Legend.BackgroundColor = ScottPlot.Color.FromHex("#404040");
            PLOT_TEMP.Plot.Legend.FontColor = ScottPlot.Color.FromHex("#d7d7d7");
            PLOT_TEMP.Plot.Legend.OutlineColor = ScottPlot.Color.FromHex("#d7d7d7");

            PLOT_3.Plot.Legend.BackgroundColor = ScottPlot.Color.FromHex("#404040");
            PLOT_3.Plot.Legend.FontColor = ScottPlot.Color.FromHex("#d7d7d7");
            PLOT_3.Plot.Legend.OutlineColor = ScottPlot.Color.FromHex("#d7d7d7");

            using (StreamReader file = new StreamReader(path))
            {
                string line;
                int i=0;

                while ((line = file.ReadLine()) != null)
                {

                    data[i] = Convert.ToDouble(line);
                    time[i] = Convert.ToDouble(i);
                    i++;

                }

                file.Close();
            }

            //  formsPlot1.Plot.Add.ScatterLine(time, data);

            var sp1 = PLOT_PRESURE.Plot.Add.ScatterLine(time, data);
            sp1.LegendText = "Presure";
            sp1.LineWidth = 3;
            sp1.Color = Colors.Yellow;
            sp1.MarkerSize = 1;
         //   PLOT_PRESURE.Plot.Title ("Presure");

            var sp2 = PLOT_TEMP.Plot.Add.ScatterLine(time, data);
            sp2.LegendText = "Temp. 1";
            sp2.LineWidth = 3;
            sp2.Color = Colors.Lime;
            sp2.MarkerSize = 1;

            var sp3 = PLOT_3.Plot.Add.ScatterLine(time, data);
            sp3.LegendText = "Mois.";
            sp3.LineWidth = 3;
            sp3.Color = Colors.Blue;
            sp3.MarkerSize = 1;


            PLOT_PRESURE.Refresh();
            PLOT_TEMP.Refresh();
            PLOT_3.Refresh();
        }
    }
}
