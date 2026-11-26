using System;
using System.Collections.Generic;
using Unity.Profiling;

namespace AzurEngine.Profiler.Perf;

internal class TPerfTag<TEnum> where TEnum : Enum
{
	internal static readonly Dictionary<TEnum, PerfTag> samples;

	static TPerfTag()
	{
		samples = new Dictionary<TEnum, PerfTag>();
		string[] names = Enum.GetNames(typeof(TEnum));
		Array values = Enum.GetValues(typeof(TEnum));
		string name = typeof(TEnum).Name;
		for (int i = 0; i < names.Length; i++)
		{
			PerfTag value = new PerfTag(name + "." + names[i], ProfilerCategory.Scripts);
			samples.Add((TEnum)values.GetValue(i), value);
		}
	}

	public static PerfTag Get(TEnum key)
	{
		samples.TryGetValue(key, out PerfTag value);
		return value;
	}
}
