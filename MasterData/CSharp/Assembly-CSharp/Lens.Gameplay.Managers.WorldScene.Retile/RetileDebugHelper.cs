using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Retile;

public static class RetileDebugHelper
{
	private const string ConfigFolter = "/retile/";

	private const string ConfigPath = "config";

	private static string _lastFileName = null;

	private static Dictionary<string, RetileConfigs> _configMap = new Dictionary<string, RetileConfigs>();

	public static string LastFileName
	{
		get
		{
			if (string.IsNullOrEmpty(_lastFileName))
			{
				return "config";
			}
			return _lastFileName;
		}
	}

	public static string Folder => Application.temporaryCachePath + "/retile/";

	public static RetileConfigs CreateNewConfig()
	{
		RetileConfigs retileConfigs = new RetileConfigs();
		WorldSceneManager.FillEmptyConfig(retileConfigs);
		return retileConfigs;
	}

	public static bool HasConfig(string fileName)
	{
		string text = Application.temporaryCachePath + "/retile/";
		if (string.IsNullOrEmpty(fileName))
		{
			fileName = "config";
		}
		if (!File.Exists(text + fileName))
		{
			return false;
		}
		return true;
	}

	public static void SaveConfig(string fileName, RetileConfigs c = null)
	{
		string text = Application.temporaryCachePath + "/retile/";
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return;
			}
		}
		if (c == null)
		{
			c = new RetileConfigs();
		}
		if (string.IsNullOrEmpty(fileName))
		{
			fileName = LastFileName;
		}
		string path = text + fileName;
		string value = JsonUtility.ToJson(c, prettyPrint: true);
		using FileStream fileStream = File.OpenWrite(path);
		fileStream.SetLength(0L);
		using StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.Write(value);
	}

	public static void DeleteConfig(string fileName)
	{
		string path = Folder + fileName;
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	public static List<string> GetValidFileNames()
	{
		List<string> list = new List<string>();
		string path = Application.temporaryCachePath + "/retile/";
		if (!Directory.Exists(path))
		{
			return list;
		}
		FileInfo[] files = new DirectoryInfo(path).GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			list.Add(fileInfo.Name);
		}
		return list;
	}

	public static string GetValidFileName(string fileName)
	{
		string text = Application.temporaryCachePath + "/retile/";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		if (!File.Exists(text + fileName))
		{
			return fileName;
		}
		for (int i = 1; i < 500; i++)
		{
			string text2 = fileName + i;
			if (!File.Exists(text + text2))
			{
				return text2;
			}
		}
		return null;
	}

	public static RetileConfigs LoadByFileName(string fileName)
	{
		if (_configMap.TryGetValue(fileName, out var value))
		{
			return value;
		}
		string path = Application.temporaryCachePath + "/retile/" + fileName;
		if (!File.Exists(path))
		{
			return null;
		}
		using FileStream stream = File.OpenRead(path);
		using StreamReader streamReader = new StreamReader(stream);
		value = JsonUtility.FromJson<RetileConfigs>(streamReader.ReadToEnd());
		_configMap.set_Item(fileName, value);
		return value;
	}

	public static void SetLimit(RetileConfigs c, int maxSize, int maxRange)
	{
		if (c != null)
		{
			c.Prefab?.SetLimit(maxSize, maxRange);
			c.Light?.SetLimit(maxSize, maxRange);
			c.Footstep?.SetLimit(maxSize, maxRange);
			c.Nav?.SetLimit(maxSize, maxRange);
			c.Plant?.SetLimit(maxSize, maxRange);
		}
	}
}
