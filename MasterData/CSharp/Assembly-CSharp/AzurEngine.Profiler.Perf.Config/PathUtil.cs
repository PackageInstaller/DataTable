using System;
using System.IO;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Config;

public static class PathUtil
{
	public static string LogsDir
	{
		get
		{
			string text = Path.Combine(Application.persistentDataPath, "Perf", "Logs");
			Directory.CreateDirectory(text);
			return text;
		}
	}

	public static string TextLogPath(bool rotatePerSession, string dir = "")
	{
		string path = (string.IsNullOrEmpty(dir) ? LogsDir : dir);
		if (rotatePerSession)
		{
			return Path.Combine(path, $"perf_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
		}
		return Path.Combine(path, "perf_log.txt");
	}

	public static string TracePath(bool rotatePerSession, string dir = "")
	{
		string path = (string.IsNullOrEmpty(dir) ? LogsDir : dir);
		if (rotatePerSession)
		{
			return Path.Combine(path, $"perf_trace_{DateTime.Now:yyyyMMdd_HHmmss}.json");
		}
		return Path.Combine(path, "perf_trace.json");
	}
}
