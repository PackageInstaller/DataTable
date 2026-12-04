using System.Collections.Generic;
using System.Linq;
using Com.CSnapHotfix.Subpackage;

namespace CSnap.Client;

public abstract class SubpackageUtils
{
	public static string AutoConvertSize(float size)
	{
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		int num = 0;
		while (size >= 1024f && num < array.Length - 1)
		{
			size /= 1024f;
			num++;
		}
		return $"{size:F2} {array[num]}";
	}

	public static string GetAssetsPackageSize(List<string> listTags)
	{
		return AutoConvertSize(listTags.Aggregate(0f, (float current, string t) => current + (float)SubpackageService.Instance.GetChunkSize(t)));
	}
}
