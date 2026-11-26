using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.AssetLoadTest;

public static class CsvExporter
{
	private static string CSV_HEADER => AssetsRecorder.GetHeader();

	public static bool ExportToCsv(List<AssetsWrapper> wrappers, string filePath = null)
	{
		if (wrappers == null || wrappers.Count == 0)
		{
			return false;
		}
		if (string.IsNullOrEmpty(filePath) && string.IsNullOrEmpty(filePath))
		{
			return false;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(filePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(CSV_HEADER);
			foreach (AssetsWrapper wrapper in wrappers)
			{
				string value = wrapper.Recorder.ToCsv();
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder.AppendLine(value);
				}
			}
			if (!filePath.EndsWith(".csv"))
			{
				filePath += "LoadTest.csv";
			}
			File.WriteAllText(filePath, stringBuilder.ToString(), Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			MJLog.LogError("Failed to export CSV: {0}", ex.Message, ELogModule.AssetLoadTest);
			return false;
		}
	}

	public static void ExportSummaryToCsv(List<AssetsWrapper> wrappers, string filePath = null)
	{
	}

	public static string EscapeCsvField(string field)
	{
		if (string.IsNullOrEmpty(field))
		{
			return "";
		}
		if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
		{
			return "\"" + field.Replace("\"", "\"\"") + "\"";
		}
		return field;
	}
}
