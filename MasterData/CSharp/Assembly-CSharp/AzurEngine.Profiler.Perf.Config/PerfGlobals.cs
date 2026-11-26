using System;
using System.IO;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Config;

public static class PerfGlobals
{
	public static Func<string> LogsDirProvider { get; set; }

	public static Func<string> TextLogPathProvider { get; set; }

	public static Func<string> TracePathProvider { get; set; }

	public static string ResolveTextLogPathOrDefault()
	{
		string text = TextLogPathProvider?.Invoke();
		if (!string.IsNullOrEmpty(text))
		{
			return EnsureDirAndReturn(text);
		}
		string text2 = LogsDirProvider?.Invoke();
		if (string.IsNullOrEmpty(text2))
		{
			text2 = DefaultLogsDir();
		}
		Directory.CreateDirectory(text2);
		return PathUtil.TextLogPath(PerfConfigIO.LoadOrDefault().rotateLogPerSession, text2);
	}

	public static string ResolveTracePathOrDefault()
	{
		string text = TracePathProvider?.Invoke();
		if (!string.IsNullOrEmpty(text))
		{
			return EnsureDirAndReturn(text);
		}
		string text2 = LogsDirProvider?.Invoke();
		if (string.IsNullOrEmpty(text2))
		{
			text2 = DefaultLogsDir();
		}
		Directory.CreateDirectory(text2);
		return PathUtil.TracePath(PerfConfigIO.LoadOrDefault().rotateLogPerSession, text2);
	}

	private static string DefaultLogsDir()
	{
		string text = Path.Combine(Application.persistentDataPath, "Perf", "Logs");
		Directory.CreateDirectory(text);
		return text;
	}

	private static string EnsureDirAndReturn(string fullPath)
	{
		string directoryName = Path.GetDirectoryName(fullPath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		return fullPath;
	}
}
