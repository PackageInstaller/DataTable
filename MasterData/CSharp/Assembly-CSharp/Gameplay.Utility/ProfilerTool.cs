using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Profiling;

namespace Gameplay.Utility;

public class ProfilerTool
{
	public static Dictionary<string, ProfilerMarker> s_ProfilerMarkerDict;

	public static ProfilerNames s_ProfilerNames = new ProfilerNames();

	public static bool m_enable = false;

	public static ProfilerMarker GetProfilerMarker(string markerName)
	{
		if (s_ProfilerMarkerDict == null)
		{
			s_ProfilerMarkerDict = new Dictionary<string, ProfilerMarker>();
		}
		if (!s_ProfilerMarkerDict.TryGetValue(markerName, out var value))
		{
			value = new ProfilerMarker(markerName);
			s_ProfilerMarkerDict.Add(markerName, value);
		}
		return value;
	}

	private void Start()
	{
	}

	public static void Open()
	{
		m_enable = true;
		ProfilerScopeName.Open();
	}

	public static void Close()
	{
		m_enable = false;
		ProfilerScopeName.Close();
	}

	[Conditional("ENABLE_PROFILER")]
	[IgnoredByDeepProfiler]
	public static void BeginSample(string str)
	{
		_ = m_enable;
	}

	[Conditional("ENABLE_PROFILER")]
	[IgnoredByDeepProfiler]
	public static void BeginSample(Type type)
	{
		_ = m_enable;
	}

	[Conditional("ENABLE_PROFILER")]
	[IgnoredByDeepProfiler]
	public static void BeginSample(string format, Type type)
	{
		_ = m_enable;
	}

	[Conditional("ENABLE_PROFILER")]
	[IgnoredByDeepProfiler]
	public static void BeginSample(string format, Type enumType, long enumValue)
	{
		_ = m_enable;
	}

	[Conditional("ENABLE_PROFILER")]
	[IgnoredByDeepProfiler]
	public static void BeginSample<TEnum>(string format, TEnum t) where TEnum : Enum
	{
		if (m_enable)
		{
			ProfilerNames.TryParseEnumToLong(t, out var _);
		}
	}

	[Conditional("ENABLE_PROFILER")]
	[IgnoredByDeepProfiler]
	public static void EndSample()
	{
		_ = m_enable;
	}
}
