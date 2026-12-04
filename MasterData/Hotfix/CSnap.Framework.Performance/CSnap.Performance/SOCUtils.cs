using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace CSnap.Performance;

internal static class SOCUtils
{
	private const string MALI_G_PATTERN = "g(\\d+)";

	private const string MALI_T_PATTERN = "t(\\d+)";

	private const string MALI_MP_PATTERN = "mc|mp(\\d+)";

	private const string POWERVR_PATTERN = "([a-z]+)(\\d+)";

	internal static int GetSOCVersion(string socInfo, bool isQualcomm, int prefixEndIndex)
	{
		if (isQualcomm && socInfo.EndsWith("5G"))
		{
			socInfo = ReplaceLastOccurrence(socInfo, "5G", "");
		}
		return GetVersionNum(socInfo, prefixEndIndex);
	}

	private static int GetVersionNum(string code, int prefixEndIndex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = prefixEndIndex; i < code.Length; i++)
		{
			if (char.IsDigit(code.get_Chars(i)))
			{
				stringBuilder.Append(code.get_Chars(i));
				flag = true;
			}
			else if (flag)
			{
				break;
			}
		}
		if (int.TryParse(stringBuilder.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return int.MinValue;
	}

	private static string ReplaceLastOccurrence(string source, string Find, string Replace)
	{
		int num = source.LastIndexOf(Find, StringComparison.Ordinal);
		if (num == -1)
		{
			return source;
		}
		return source.Remove(num, Find.Length).Insert(num, Replace);
	}

	internal static int GetPrefixEndIndexQualcomm(string socLower)
	{
		if (socLower.Contains("apq"))
		{
			return socLower.IndexOf("apq", StringComparison.Ordinal) + 3;
		}
		if (socLower.Contains("msm"))
		{
			return socLower.IndexOf("msm", StringComparison.Ordinal) + 3;
		}
		if (socLower.Contains("sdm"))
		{
			return socLower.IndexOf("sdm", StringComparison.Ordinal) + 3;
		}
		if (socLower.Contains("sm"))
		{
			return socLower.IndexOf("sm", StringComparison.Ordinal) + 2;
		}
		if (socLower.Contains("qm"))
		{
			return socLower.IndexOf("qm", StringComparison.Ordinal) + 2;
		}
		return socLower.IndexOf("qualcomm", StringComparison.Ordinal) + 8;
	}

	internal static int GetPrefixEndIndexUnisoc(string socLower)
	{
		return socLower.IndexOf("t", StringComparison.Ordinal) + 1;
	}

	internal static int GetPrefixEndIndexMTK(string socLower)
	{
		return socLower.IndexOf("mt", StringComparison.Ordinal) + 2;
	}

	internal static int GetPrefixEndIndexExynos(string socLower)
	{
		if (socLower.Contains("exynos"))
		{
			return socLower.IndexOf("exynos", StringComparison.Ordinal) + 6;
		}
		return socLower.IndexOf("universal", StringComparison.Ordinal) + 9;
	}

	internal static bool GetGPUVersionOfMali(string gpuName, out string series, out int version, out int multiProcessor)
	{
		series = string.Empty;
		version = -1;
		multiProcessor = -1;
		if (gpuName.Contains("immortalis"))
		{
			series = "immortalis";
			Match match = Regex.Match(gpuName, "g(\\d+)");
			if (!match.Success || !int.TryParse(match.Groups.get_Item(1).Value, out version))
			{
				return false;
			}
			match = Regex.Match(gpuName, "mc|mp(\\d+)");
			if (match.Success)
			{
				int.TryParse(match.Groups.get_Item(1).Value, out multiProcessor);
			}
			return true;
		}
		if (gpuName.Contains("-g"))
		{
			series = "g";
			Match match2 = Regex.Match(gpuName, "g(\\d+)");
			if (!match2.Success || !int.TryParse(match2.Groups.get_Item(1).Value, out version))
			{
				return false;
			}
			match2 = Regex.Match(gpuName, "mc|mp(\\d+)");
			if (match2.Success)
			{
				int.TryParse(match2.Groups.get_Item(1).Value, out multiProcessor);
			}
			return true;
		}
		if (gpuName.Contains("-t"))
		{
			series = "t";
			Match match3 = Regex.Match(gpuName, "t(\\d+)");
			if (!match3.Success || !int.TryParse(match3.Groups.get_Item(1).Value, out version))
			{
				return false;
			}
			match3 = Regex.Match(gpuName, "mc|mp(\\d+)");
			if (match3.Success)
			{
				int.TryParse(match3.Groups.get_Item(1).Value, out multiProcessor);
			}
			return true;
		}
		return false;
	}

	internal static bool GetGPUVersionNormal(string gpuName, out int version)
	{
		version = -1;
		string value = Regex.Match(gpuName, "\\d+").Value;
		if (!string.IsNullOrEmpty(value) && int.TryParse(value, out version))
		{
			return true;
		}
		return false;
	}

	internal static bool GetGPUVersionOfPowerVR(string gpuName, out string series, out int version)
	{
		series = string.Empty;
		version = -1;
		Match match = Regex.Match(gpuName, "([a-z]+)(\\d+)");
		if (match.Success)
		{
			series = match.Groups.get_Item(1).Value;
			version = int.Parse(match.Groups.get_Item(2).Value);
			return true;
		}
		return false;
	}

	internal static GPUBrand GetGPUBrand(string gpuName)
	{
		if (gpuName.Contains("adreno") || gpuName.Contains("qualcomm"))
		{
			return GPUBrand.ADRENO;
		}
		if (gpuName.Contains("mali") || gpuName.Contains("arm"))
		{
			return GPUBrand.MALI;
		}
		if (gpuName.Contains("powervr"))
		{
			return GPUBrand.POWER_VR;
		}
		if (gpuName.Contains("maleoon"))
		{
			return GPUBrand.MALEOON;
		}
		if (gpuName.Contains("xclipse") || gpuName.Contains("samsung"))
		{
			return GPUBrand.XCLIPSE;
		}
		return GPUBrand.Unknown;
	}

	internal static (int, int) FetchHardwareInfoAndroid()
	{
		AndroidJavaObject androidJavaObject = null;
		AndroidJavaObject androidJavaObject2 = null;
		int num = 0;
		int num2 = 0;
		int item = 0;
		string text = "\r\n\r\n";
		try
		{
			string text2 = "/proc/cpuinfo";
			androidJavaObject = new AndroidJavaObject("java.io.FileReader", text2);
			androidJavaObject2 = new AndroidJavaObject("java.io.BufferedReader", androidJavaObject, 8192);
			if (androidJavaObject2 != null)
			{
				string text3 = null;
				while ((text3 = androidJavaObject2.Call<string>("readLine", Array.Empty<object>())) != null)
				{
					if (text3.Contains("processor"))
					{
						num++;
					}
				}
			}
			text = $"cpu core count is {num} \r\n";
			for (int i = 0; i < num; i++)
			{
				text += $"cpu {i} maxfreq ：\r\n";
				text2 = $"/sys/devices/system/cpu/cpu{i}/cpufreq/cpuinfo_max_freq";
				androidJavaObject = new AndroidJavaObject("java.io.FileReader", text2);
				androidJavaObject2 = new AndroidJavaObject("java.io.BufferedReader", androidJavaObject, 8192);
				if (androidJavaObject2 != null)
				{
					string text4 = null;
					while ((text4 = androidJavaObject2.Call<string>("readLine", Array.Empty<object>())) != null)
					{
						text = text + text4 + "\r\n";
						int result = 0;
						if (int.TryParse(text4, out result) && result > num2)
						{
							num2 = result;
							item = i;
						}
					}
				}
				else
				{
					text = "file read failed!!";
				}
				text += "\r\n";
			}
		}
		catch (Exception ex)
		{
			text = "file read failed!!" + ex.Message;
			Debug.LogError(ex);
		}
		finally
		{
			if (androidJavaObject2 != null)
			{
				androidJavaObject2.Call("close");
				androidJavaObject2.Dispose();
			}
			androidJavaObject?.Dispose();
		}
		return (num, item);
	}
}
