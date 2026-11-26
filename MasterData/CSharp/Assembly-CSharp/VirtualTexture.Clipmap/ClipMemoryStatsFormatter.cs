using System.Text;

namespace VirtualTexture.Clipmap;

public static class ClipMemoryStatsFormatter
{
	public static string FormatToString(ClipMemoryStats stats)
	{
		if (stats == null)
		{
			return "No Clipmap memory stats available.";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== Clipmap Memory Stats ===");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- CPU Memory ---");
		foreach (ClipMemoryEntry entry in stats.Entries)
		{
			if (entry.Category.StartsWith("CPU"))
			{
				stringBuilder.AppendLine(FormatEntry(entry));
			}
		}
		stringBuilder.AppendLine($"  CPU Subtotal: {FormatBytes(stats.TotalCPU)}");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- GPU Memory ---");
		foreach (ClipMemoryEntry entry2 in stats.Entries)
		{
			if (entry2.Category.StartsWith("GPU"))
			{
				stringBuilder.AppendLine(FormatEntry(entry2));
			}
		}
		stringBuilder.AppendLine($"  GPU Subtotal: {FormatBytes(stats.TotalGPU)}");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine($"--- Total: {FormatBytes(stats.Total)} ---");
		return stringBuilder.ToString();
	}

	private static string FormatEntry(ClipMemoryEntry entry)
	{
		string text = entry.Name.PadRight(24);
		string text2 = entry.Category.PadRight(20);
		string text3 = entry.SizeBytes.ToString("N0").PadLeft(12) + " B";
		string text4 = (string.IsNullOrEmpty(entry.Description) ? "" : $"  ({entry.Description})");
		return $"{text}{text2}{text3}{text4}";
	}

	public static string FormatBytes(long bytes)
	{
		if (bytes < 1024)
		{
			return $"{bytes} B";
		}
		if (bytes < 1048576)
		{
			return $"{(double)bytes / 1024.0:F1} KB";
		}
		if (bytes < 1073741824)
		{
			return $"{(double)bytes / 1048576.0:F2} MB";
		}
		return $"{(double)bytes / 1073741824.0:F2} GB";
	}
}
