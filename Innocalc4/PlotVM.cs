using Innocalc2.Utility;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MathNet.Numerics.Integration;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Innocalc4.Utility;

namespace Innocalc4
{
	internal class PlotVM : BindHelper
	{
		private ISeries[] _series;
		public ISeries[] Series { get => _series; set { _series = value; OnPropertyChanged(nameof(Series)); } }
		public Axis[] XAxes = new Axis[]
			{
				new Axis
				{
					SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
					{
						StrokeThickness = 1
					}
				}
			};
		private int qtyX;
		private double t0;
		private double siglam;
		public double Root;
		public double theta_M, a_w, Rz;
		public double v, rho, d_g, beta;

		
		
		public double q_w(double x) => (theta_M - x) / ((1 / a_w) + Rz + siglam);
		public double q_fvn(double x) => beta * .88 * double.Sqrt((v * rho) / d_g) * double.Pow(1.157, 2.5) * double.Pow(x, 2.5);
		
		
		public PlotVM(double theta, double beta, double alpha, double Rz, double speed, double rho, double d_g, int t0, double siglam)
		{
			theta_M = theta;
			this.beta = beta;
			this.siglam = siglam;
			a_w = alpha;
			this.Rz = Rz;
			this.rho = rho;
			this.d_g = d_g;
			int t1 = (int)theta + 1;
			qtyX = (t1 - t0) * 2;
			v = speed;
			Func<double, double> f = x => q_fvn(x) - q_w(x);
			var x = (from i in Enumerable.Range(0, qtyX)
					 select this.t0 += 0.5).ToArray();
			this.t0 = t0;
			ObservablePoint[] points_q_w = (from i in x
											select new ObservablePoint(i, q_w(i))).ToArray();
			ObservablePoint[] points_q_fvn = (from i in x
											select new ObservablePoint(i, q_fvn(i))).ToArray();
			CSVexporter.WriteCSV(points_q_w, "plot1.dat");
			CSVexporter.WriteCSV(points_q_fvn, "plot2.dat");
			
			this.Root = MathNet.Numerics.FindRoots.OfFunction(f, t0, t1);
			CSVexporter.WriteCSV([new ObservablePoint(Root, q_fvn(Root))], "root.dat");
			Series = [
				new LineSeries<ObservablePoint>{
					Values = points_q_fvn,
					GeometryFill = null,
					GeometryStroke = null,
					Fill = null,
					Name = "q_f.нар(θ_a), Вт/м²"
					},
				new LineSeries<ObservablePoint>{
					Values = points_q_w,
					GeometryFill = null,
					GeometryStroke = null,
					Fill = null,
					Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 4},
					Name = "q_w(θ_a), Вт/м²"
				},
				new LineSeries<ObservablePoint>{
					Values = [new ObservablePoint(Root,q_fvn(Root))],
					XToolTipLabelFormatter = point => $"{point.Model.X:0.######}",
					IsVisibleAtLegend = false
				}
				];
		}
	}
}
