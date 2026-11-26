using System;
using System.IO;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Config;

public static class PerfConfigIO
{
	public static string GetBaseDir()
	{
		string text = Path.Combine(Application.persistentDataPath, "Perf");
		Directory.CreateDirectory(text);
		return text;
	}

	public static string GetConfigPath()
	{
		return Path.Combine(GetBaseDir(), "perf_config.json");
	}

	public static bool Exists()
	{
		return File.Exists(GetConfigPath());
	}

	public static (PerfConfig, bool) LoadOrDefault_2()
	{
		(PerfConfig, bool) result = (new PerfConfig(), false);
		try
		{
			string configPath = GetConfigPath();
			if (!File.Exists(configPath))
			{
				return result;
			}
			PerfConfig perfConfig = JsonUtility.FromJson<PerfConfig>(File.ReadAllText(configPath));
			if (perfConfig != null)
			{
				return (perfConfig, true);
			}
			return result;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			return result;
		}
	}

	public static PerfConfig LoadOrDefault()
	{
		return LoadOrDefault_2().Item1;
	}

	public static void Save(PerfConfig cfg)
	{
		try
		{
			string configPath = GetConfigPath();
			string contents = JsonUtility.ToJson(cfg, prettyPrint: true);
			File.WriteAllText(configPath, contents);
		}
		catch (Exception ex)
		{
			Debug.LogError("[PerfConfig] Save failed: " + ex.Message);
		}
	}
}
