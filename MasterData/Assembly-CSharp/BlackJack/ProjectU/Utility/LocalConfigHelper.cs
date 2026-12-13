using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class LocalConfigHelper
{
	public static void ClearLocalConfigData()
	{
		try
		{
			List<string> list = new List<string> { "ChatHistory_", "RedPoint_" };
			FileSystemInfo[] fileSystemInfos = new DirectoryInfo(GetLocalDataPath()).GetFileSystemInfos();
			foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
			{
				if (list.FindIndex((string value) => fileSystemInfo.Name.StartsWith(value)) != -1)
				{
					fileSystemInfo.Delete();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"ClearLocalConfigData Error: {ex.Message}, StackTrace: {ex.StackTrace}");
		}
	}

	public static string GetLocalDataPath()
	{
		if (Application.platform == RuntimePlatform.WindowsEditor)
		{
			return Application.persistentDataPath + "/Config_Editor/";
		}
		return Application.persistentDataPath + "/Config/";
	}
}
