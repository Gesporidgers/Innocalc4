using CsvHelper;
using CsvHelper.Configuration;
using LiveChartsCore.Defaults;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innocalc4.Utility
{
	internal class CSVexporter
	{
		public static void WriteCSV(ObservablePoint[] points, string filename)
		{
			CsvConfiguration config;
			config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
			{
				Delimiter = ",",
			};
			string pathToFile = Path.Combine(AppContext.BaseDirectory, "TexGenerator", filename);
			File.Create(pathToFile).Close();
			using (StreamWriter sw = new StreamWriter(pathToFile))
				using (CsvWriter csv = new CsvWriter(sw, config))
				{
					csv.WriteRecords(points);
				}
		}
	}
}
