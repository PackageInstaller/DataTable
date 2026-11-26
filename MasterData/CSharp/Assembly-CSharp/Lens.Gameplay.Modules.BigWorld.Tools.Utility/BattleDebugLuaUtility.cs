using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.Utility;

public class BattleDebugLuaUtility
{
	public static void SaveDebugLua(List<BattleEnemyConfigData> data, string file, string path)
	{
		ExportToLua("local config =  " + BattleLuaConvertor.Encode(data) + " \n return config", file, path);
	}

	public static bool IsLuaExists(string path)
	{
		return File.Exists(path);
	}

	public static void ExportToLua(string content, string fileName, string path)
	{
		try
		{
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			path += fileName;
			if (File.Exists(path))
			{
				FileAttributes attributes = File.GetAttributes(path);
				if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
				{
					attributes &= ~FileAttributes.ReadOnly;
					File.SetAttributes(path, attributes);
				}
				File.Delete(path);
			}
			byte[] bytes = Encoding.UTF8.GetBytes(content);
			using FileStream fileStream = new FileStream(path, FileMode.Create);
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Close();
			path = Path.GetFullPath(path);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}
}
