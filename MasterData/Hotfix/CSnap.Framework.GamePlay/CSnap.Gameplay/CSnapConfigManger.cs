using System;
using System.IO;
using UnityEngine;

namespace CSnap.Gameplay;

public class CSnapConfigManger
{
	private const string ServerDSConfigName = "server_config.ini";

	private static CSnapConfig INIConfig { get; set; }

	public static CSnapConfig GetINIConfig()
	{
		return INIConfig;
	}

	public void InitializeDS()
	{
		INIConfig = new CSnapConfig();
		string dSConfigPath = GetDSConfigPath("server_config.ini");
		if (!string.IsNullOrEmpty(dSConfigPath) && File.Exists(dSConfigPath))
		{
			Debug.Log("[CSnapConfig]:Loading DS configuration from: " + dSConfigPath);
			INIConfig.Load(dSConfigPath);
		}
		else
		{
			Debug.LogWarning("[CSnapConfig]:DS configuration file not found at: " + dSConfigPath + ". Using default values.");
		}
	}

	private static string GetDSConfigPath(string configName)
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i] == "-ds_config" && i + 1 < commandLineArgs.Length)
			{
				return commandLineArgs[i + 1];
			}
		}
		string path = Path.GetDirectoryName(Application.dataPath);
		if (Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			path = Path.GetDirectoryName(Application.dataPath);
		}
		else if (Application.isEditor)
		{
			path = Application.dataPath;
		}
		string text = Path.Combine(path, configName);
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = Path.Combine(Path.Combine(path, "INI"), configName);
		if (File.Exists(text2))
		{
			return text2;
		}
		return text;
	}
}
