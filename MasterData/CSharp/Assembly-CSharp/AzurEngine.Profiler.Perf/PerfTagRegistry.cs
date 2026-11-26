using System;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;

namespace AzurEngine.Profiler.Perf;

public static class PerfTagRegistry
{
	private static readonly Dictionary<string, PerfTag> s_byKey = new Dictionary<string, PerfTag>(StringComparer.Ordinal);

	private static readonly List<PerfTag> s_tags = new List<PerfTag>(128);

	public static IReadOnlyList<PerfTag> All => s_tags;

	private static string Key(ProfilerCategory cat, string name)
	{
		return cat.ToString() + "::" + name;
	}

	internal static void Register(PerfTag tag)
	{
		string key = Key(tag.category, tag.name);
		if (s_byKey.TryAdd(key, tag))
		{
			s_tags.Add(tag);
		}
	}

	public static void Clear()
	{
		s_byKey.Clear();
		s_tags.Clear();
	}

	public static PerfTag GetOrCreate(string name, ProfilerCategory? category = null)
	{
		ProfilerCategory profilerCategory = category ?? ProfilerCategory.Scripts;
		string key = Key(profilerCategory, name);
		if (s_byKey.TryGetValue(key, out var value))
		{
			return value;
		}
		return new PerfTag(name, profilerCategory);
	}

	public static PerfTag GetOrCreate<TModule>(string localName, ProfilerCategory? category = null, bool includeNamespace = false)
	{
		string text = (includeNamespace ? typeof(TModule).FullName : typeof(TModule).Name);
		return GetOrCreate(string.IsNullOrEmpty(localName) ? text : (text + "." + localName), category);
	}

	public static void EnableRecordingAll(int capacity = 128)
	{
		for (int i = 0; i < s_tags.Count; i++)
		{
			s_tags.get_Item(i).EnableRecording(capacity);
		}
	}

	public static void DisableRecordingAll()
	{
		for (int i = 0; i < s_tags.Count; i++)
		{
			s_tags.get_Item(i).DisableRecording();
		}
	}

	public static List<PerfTag.TagStats> GetAllStats(bool full = true)
	{
		List<PerfTag.TagStats> list = new List<PerfTag.TagStats>(s_tags.Count);
		for (int i = 0; i < s_tags.Count; i++)
		{
			if (s_tags.get_Item(i).TryGetStats(out var stats, full))
			{
				list.Add(stats);
			}
		}
		return list;
	}

	public static void ExportCsv(string path, bool full = true)
	{
		List<PerfTag.TagStats> allStats = GetAllStats(full);
		using StreamWriter streamWriter = new StreamWriter(path);
		streamWriter.WriteLine("Name,Category,SampleCount,LastMs,AvgMs,MinMs,MaxMs");
		foreach (PerfTag.TagStats item in allStats)
		{
			streamWriter.WriteLine($"{item.Name},{item.Category.ToString()},{item.SampleCount},{item.LastMs:F4},{item.AvgMs:F4},{item.MinMs:F4},{item.MaxMs:F4}");
		}
	}
}
