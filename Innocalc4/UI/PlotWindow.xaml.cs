using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Innocalc4
{
	/// <summary>
	/// An empty window that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class PlotWindow : Window
	{
		PlotVM vm;
		public double Root => vm.Root;
		public double qfnar => vm.q_fvn(vm.Root);
		public PlotWindow(double theta, double beta, double alpha, double Rz, double speed, double rho, double d_g, int t0, double siglam)
		{
			vm = new PlotVM(theta, beta, alpha, Rz, speed, rho, d_g, t0, siglam);
			AppWindow.TitleBar.PreferredTheme = Microsoft.UI.Windowing.TitleBarTheme.UseDefaultAppMode;
			InitializeComponent();
		}
	}
}
