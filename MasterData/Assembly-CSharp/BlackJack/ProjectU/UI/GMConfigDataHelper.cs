using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class GMConfigDataHelper
{
	public static string SaveDirPath;

	public static string CaptureDir => $"{Application.persistentDataPath}/ConfigDataCapture";

	public static void Save(GMConfigCapture _1)
	{
		if (SaveDirPath == null)
		{
			SaveDirPath = DateTime.Now.ToString("yyyy_MMdd_HHmm_ss");
		}
		string contents = JsonUtility.ToJson(_1);
		string text = $"{CaptureDir}/{SaveDirPath}/{_1.m_time}.json";
		string directoryName = Path.GetDirectoryName(text);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		Debug.Log($"persistentDataPath {Application.persistentDataPath}  filePath {text}");
		File.WriteAllText(text, contents);
		Debug.Log("Save GMConfigCapture succ");
	}

	public static List<GMCaptureFileInfo> GetCaptureFileInfoList()
	{
		List<GMCaptureFileInfo> list = new List<GMCaptureFileInfo>();
		if (!Directory.Exists(CaptureDir))
		{
			Debug.Log("CaptureDir 不存在");
			return list;
		}
		List<string> list2 = Directory.GetDirectories(CaptureDir).ToList();
		if (list2.Count == 0)
		{
			return list;
		}
		list2.Reverse();
		foreach (string item in list2)
		{
			List<string> list3 = Directory.GetFiles(item).ToList();
			if (list3.Count == 0)
			{
				continue;
			}
			list3.Reverse();
			foreach (string item2 in list3)
			{
				string text = item.Replace('\\', '/').Split('/').Last();
				list.Add(new GMCaptureFileInfo
				{
					DirName = text,
					FileName = item2.Replace('\\', '/').Split('/').Last(),
					IsCurrentGame = (text == SaveDirPath)
				});
			}
		}
		return list;
	}

	public static void ClearCaptureFile()
	{
		if (!Directory.Exists(CaptureDir))
		{
			Debug.Log("CaptureDir 不存在");
			return;
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(CaptureDir);
		FileInfo[] files = directoryInfo.GetFiles();
		for (int i = 0; i < files.Length; i++)
		{
			files[i].Delete();
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		for (int i = 0; i < directories.Length; i++)
		{
			directories[i].Delete(recursive: true);
		}
	}

	public static void DeleteCaptureFile(GMCaptureFileInfo _1)
	{
		Debug.Log("DeleteCaptureFile");
		try
		{
			string captureFilePath = _1.GetCaptureFilePath();
			if (File.Exists(captureFilePath))
			{
				File.Delete(captureFilePath);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public static string GetCaptureFilePath(this GMCaptureFileInfo _1)
	{
		return $"{CaptureDir}/{_1.DirName}/{_1.FileName}";
	}

	public static GMConfigCapture LoadConfigCapture(this GMCaptureFileInfo _1)
	{
		string captureFilePath = _1.GetCaptureFilePath();
		Debug.Log("LoadConfigCapture filepath: " + captureFilePath);
		if (!File.Exists(captureFilePath))
		{
			return null;
		}
		Debug.Log("file exist");
		return JsonUtility.FromJson<GMConfigCapture>(File.ReadAllText(captureFilePath));
	}

	public static List<GMCompareConfigInfo> GetCompareConfigInfoList(List<GMCaptureFileInfo> _1)
	{
		List<GMCompareConfigInfo> list = new List<GMCompareConfigInfo>();
		if (_1 == null || _1.Count != 2)
		{
			return list;
		}
		GMConfigCapture gMConfigCapture = _1.get_Item(0).LoadConfigCapture();
		GMConfigCapture gMConfigCapture2 = _1.get_Item(1).LoadConfigCapture();
		if (gMConfigCapture == null || gMConfigCapture2 == null)
		{
			Debug.LogError("oldCapture==null || newCapture==null");
			return list;
		}
		List<ConfigDataLoadInfo> source = gMConfigCapture.ToLoadInfoList();
		foreach (ConfigDataLoadInfo newCaptureLoadInfo in gMConfigCapture2.ToLoadInfoList())
		{
			ConfigDataLoadInfo configDataLoadInfo = source.FirstOrDefault((ConfigDataLoadInfo configDataLoadInfo2) => configDataLoadInfo2.ConfigName == newCaptureLoadInfo.ConfigName);
			if (configDataLoadInfo == null)
			{
				list.Add(new GMCompareConfigInfo
				{
					OldInfo = null,
					NewInfo = newCaptureLoadInfo
				});
			}
			else if (configDataLoadInfo.AllConfigNum != newCaptureLoadInfo.AllConfigNum || configDataLoadInfo.AllLoadedConfigNum != newCaptureLoadInfo.AllLoadedConfigNum || configDataLoadInfo.UsedConfigNum != newCaptureLoadInfo.UsedConfigNum || configDataLoadInfo.AllAssetNum != newCaptureLoadInfo.AllAssetNum || configDataLoadInfo.LoadedAssetNum != newCaptureLoadInfo.LoadedAssetNum)
			{
				list.Add(new GMCompareConfigInfo
				{
					OldInfo = configDataLoadInfo,
					NewInfo = newCaptureLoadInfo
				});
			}
		}
		return list;
	}
}
