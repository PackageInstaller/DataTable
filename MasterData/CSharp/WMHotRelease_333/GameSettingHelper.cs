using System.Collections.Generic;
using UnityEngine;

public class GameSettingHelper
{
	public static WMResolution CurResolution;

	public static bool IsFullScreen;

	public static bool IsAttackShow
	{
		get
		{
			string value = Cookie.GetPublic("IsAttackShow");
			if (string.IsNullOrEmpty(value))
			{
				return true;
			}
			return bool.Parse(value);
		}
		set
		{
			Cookie.SetPublic("IsAttackShow", value.ToString());
		}
	}

	public static void InitPCResolutionSetting()
	{
		Resolution currentResolution = Screen.currentResolution;
		int width = currentResolution.width;
		int height = currentResolution.height;
		CurResolution = new WMResolution(width, height);
		IsFullScreen = Screen.fullScreen;
	}

	public static List<WMResolution> GetPCClientResolutions()
	{
		Resolution currentResolution = Screen.currentResolution;
		int width = currentResolution.width;
		int height = currentResolution.height;
		string[] array = LogicCache.DicCommonConfig.get_Item("pc_client_resolutions").get_Item("value").Split(';');
		List<WMResolution> list = new List<WMResolution>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('*');
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			if (num <= width && num2 <= height)
			{
				WMResolution item = new WMResolution(num, num2);
				list.Add(item);
			}
		}
		return list;
	}
}
