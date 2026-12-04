using System.Collections.Generic;
using System.IO;
using System.Text;
using Entitas.Utils;
using UnityEngine;

namespace CSnap.Performance;

public static class QualityUtils
{
	internal static string emulatorPath = "";

	private static HashSet<string> ignoreMemberNames = new HashSet<string> { "name" };

	public static string[][] ParseCsv(string content)
	{
		string[] array = content.Split("\r\n");
		List<string[]> list = new List<string[]>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] item = array[i].Split(',');
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public static void BuildCsv(string[][] data, string filePath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			for (int j = 0; j < data[i].Length; j++)
			{
				stringBuilder.Append(data[i][j]);
				if (j < data[i].Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("\r\n");
		}
		File.WriteAllText(filePath, stringBuilder.ToString());
	}

	internal static bool CanUnityUseASTC()
	{
		if (SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_4x4) && SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_5x5) && SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_6x6) && SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_8x8) && SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_10x10))
		{
			return SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_12x12);
		}
		return false;
	}

	internal static bool CanUnityUseETC2()
	{
		if (SystemInfo.SupportsTextureFormat(TextureFormat.ETC2_RGB) && SystemInfo.SupportsTextureFormat(TextureFormat.ETC2_RGBA1))
		{
			return SystemInfo.SupportsTextureFormat(TextureFormat.ETC2_RGBA8);
		}
		return false;
	}

	internal static bool IsRunningOnEmulator()
	{
		bool num = SystemInfo.processorType.Contains("x86") || SystemInfo.processorType.Contains("Intel");
		string text = SystemInfo.deviceModel.ToLower();
		string text2 = SystemInfo.deviceName.ToLower();
		bool flag = text.Contains("sdk") || text.Contains("emulator") || text.Contains("google_sdk") || text2.Contains("emulator");
		return num | flag;
	}

	internal static bool IsEmulator(string cpuInfo)
	{
		if (IsCPUInvalid(cpuInfo.ToLowerInvariant().Trim()))
		{
			emulatorPath = "CPUInvalid";
			return true;
		}
		return false;
	}

	private static bool IsCPUInvalid(string cpuInfo)
	{
		cpuInfo = cpuInfo.Trim().ToLowerInvariant();
		if (cpuInfo.Contains("placeholder"))
		{
			return true;
		}
		if (cpuInfo.Contains("omap4pandaboard"))
		{
			return true;
		}
		return false;
	}

	public static void CopyPublicMemberValues(this object source, object target)
	{
		List<PublicMemberInfo> publicMemberInfos = source.GetType().GetPublicMemberInfos();
		for (int i = 0; i < publicMemberInfos.Count; i++)
		{
			PublicMemberInfo publicMemberInfo = publicMemberInfos.get_Item(i);
			if (!ignoreMemberNames.Contains(publicMemberInfo.name))
			{
				publicMemberInfo.SetValue(target, publicMemberInfo.GetValue(source));
			}
		}
	}

	internal static void Log(object message)
	{
		Debug.Log($"[Quality] {message}");
	}

	internal static void LogWarning(object message)
	{
		Debug.LogWarning($"[Quality] {message}");
	}

	internal static void LogError(object message)
	{
		Debug.LogError($"[Quality] {message}");
	}
}
