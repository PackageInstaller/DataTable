using System;
using System.Collections.Generic;
using Cysharp.Text;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldAnimationConst
{
	private const string START_SUFFIX = "_start";

	private const string LOOP_SUFFIX = "_loop";

	private const string END_SUFFIX = "_end";

	private static readonly Dictionary<string, string> s_StartNameCache = new Dictionary<string, string>(64, StringComparer.Ordinal);

	private static readonly Dictionary<string, string> s_LoopNameCache = new Dictionary<string, string>(64, StringComparer.Ordinal);

	private static readonly Dictionary<string, string> s_EndNameCache = new Dictionary<string, string>(64, StringComparer.Ordinal);

	public static string GetStartName(string animName)
	{
		return GetSuffixedName(s_StartNameCache, animName, "_start");
	}

	public static string GetLoopName(string animName)
	{
		return GetSuffixedName(s_LoopNameCache, animName, "_loop");
	}

	public static string GetEndName(string animName)
	{
		return GetSuffixedName(s_EndNameCache, animName, "_end");
	}

	private static string GetSuffixedName(Dictionary<string, string> cache, string animName, string suffix)
	{
		if (string.IsNullOrEmpty(animName))
		{
			return animName;
		}
		if (!cache.TryGetValue(animName, out var value))
		{
			value = ZString.Concat(animName, suffix);
			cache.Add(animName, value);
		}
		return value;
	}

	public static void ManualGC()
	{
		s_StartNameCache.Clear();
		s_LoopNameCache.Clear();
		s_EndNameCache.Clear();
	}
}
