using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Innocalc4
{
	/// <summary>
	/// An empty window that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class GeneratorWindow : Window
	{
		private Dictionary<string, string> data;
		public GeneratorWindow(Dictionary<string, string> data)
		{
			InitializeComponent();
			AppWindow.Resize(new Windows.Graphics.SizeInt32(750, 400));
			AppWindow.TitleBar.PreferredTheme = Microsoft.UI.Windowing.TitleBarTheme.UseDefaultAppMode;
			var window = this;
			window.ExtendsContentIntoTitleBar = true;
			window.SetTitleBar(AppTitlebar);
			this.data = data;

			OverlappedPresenter presenter = OverlappedPresenter.Create();

			presenter.IsMaximizable = false;
			presenter.IsMinimizable = true;
			presenter.IsResizable = false;
			presenter.SetBorderAndTitleBar(true, true);

			AppWindow.SetPresenter(presenter);
		}
		private async Task CheckLatex()
		{
			Process process = new Process();
			process.StartInfo.FileName = "xelatex";
			process.StartInfo.Arguments = "--version";
			process.StartInfo.RedirectStandardError = true;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.CreateNoWindow = true;
			try
			{
				process.Start();
			}
			catch (Exception ex)
			{
				File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "log.txt"),ex.Message);
				LatexAvail.Severity = InfoBarSeverity.Error;
				LatexAvail.Title = "Latex не обнаружен";
				CompileBtn.IsEnabled = false;
				LatexAvail.IsOpen = true;
			}
			
			if (!process.StandardOutput.ReadToEnd().Contains("TeX Live"))
			{
				LatexAvail.Severity = InfoBarSeverity.Error;
				LatexAvail.Title = "Latex не обнаружен";
				CompileBtn.IsEnabled = false;
			}



			LatexAvail.IsOpen = true;
		}

		private async void StackPanel_Loaded(object sender, WindowActivatedEventArgs e)
		{
			await CheckLatex();
		}

		private async void CompileBtn_Click(object sender, RoutedEventArgs e)
		{
			// Добавление того, что требуется в начале
			string Must = (bool)IsMust.IsChecked ? "обязательное" : "справочное";
			BarProg.Visibility = Visibility.Visible;
			CompileBtn.IsEnabled = false;
			SaveBtn.IsEnabled = false;
			TexGenerator.TexGenerator.CheckRepositionTitle(TitlePos.Value);
			if (!data.ContainsKey("<<app_index>>"))
			{
				data.Add("<<app_index>>", AppIndex.Text);
				data.Add("<<DeviceName>>", DeviceName.Text);
				data.Add("<<must>>", Must);
				data.Add("<<page_num>>", StartPageNum.Value.ToString("F0"));
			}
			else
			{
				data["<<app_index>>"] = AppIndex.Text;
				data["<<DeviceName>>"] = DeviceName.Text;
				data["<<must>>"] = Must;
				data["<<page_num>>"] =  StartPageNum.Value.ToString("F0");
			}
			
			
			await TexGenerator.TexGenerator.CreateTex(data);
			try
			{
				await TexGenerator.TexGenerator.CompilePdf();
				Process process = new Process();
				process.StartInfo.FileName = ".\\document.pdf";
				process.StartInfo.UseShellExecute = true;
				process.StartInfo.WorkingDirectory = Path.Combine(AppContext.BaseDirectory, "TexGenerator");
				process.Start();
				SaveBtn.IsEnabled = true;
			}
			catch (Exception error)
			{
				ContentDialog dialog = new ContentDialog();
				dialog.XamlRoot = CompileBtn.XamlRoot;
				dialog.Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style;
				dialog.Title = "Error";
				dialog.CloseButtonText = "OK";
				dialog.DefaultButton = ContentDialogButton.Primary;
				dialog.Content = "Произошла ошибка компиляции";
				BarProg.Visibility = Visibility.Collapsed;
				CompileBtn.IsEnabled = true;
				var result = await dialog.ShowAsync();

			}
			BarProg.Visibility = Visibility.Collapsed;
			CompileBtn.IsEnabled = true;
		}

		private async void SaveBtn_Click(object sender, RoutedEventArgs e)
		{
			SaveBtn.IsEnabled = false;
			FileSavePicker savePicker = new FileSavePicker((sender as Button).XamlRoot.ContentIslandEnvironment.AppWindowId);
			savePicker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
			savePicker.FileTypeChoices.Add("Документы PDF", new List<string>() { ".pdf" });
			savePicker.SuggestedFileName = "document";
			var result = await savePicker.PickSaveFileAsync();
			if(result != null)
			{
				File.Copy(Path.Combine(AppContext.BaseDirectory, "TexGenerator", "document.pdf"), result.Path,true);
			}
			SaveBtn.IsEnabled = true;
		}
	}
}
