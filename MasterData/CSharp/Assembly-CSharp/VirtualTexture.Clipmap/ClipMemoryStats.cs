using System.Collections.Generic;

namespace VirtualTexture.Clipmap;

public class ClipMemoryStats
{
	public List<ClipMemoryEntry> Entries = new List<ClipMemoryEntry>();

	public long TotalCPU;

	public long TotalGPU;

	public long Total;

	public void Add(string name, string category, long sizeBytes, string desc = "")
	{
		Entries.Add(new ClipMemoryEntry
		{
			Name = name,
			Category = category,
			SizeBytes = sizeBytes,
			Description = desc
		});
		if (category.StartsWith("CPU"))
		{
			TotalCPU += sizeBytes;
		}
		else if (category.StartsWith("GPU"))
		{
			TotalGPU += sizeBytes;
		}
		Total += sizeBytes;
	}

	public void Add(string name, string category, long sizeBytes, string descFormat, params object[] descArgs)
	{
		string desc = string.Format(descFormat, descArgs);
		Add(name, category, sizeBytes, desc);
	}
}
