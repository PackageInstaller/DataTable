using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace _0024B;

internal static class _0024i
{
	public static string _0024UXc(string p1, string p2)
	{
		if (string.IsNullOrEmpty(p2))
		{
			return string.Empty;
		}
		_0024vXc(p2, out var _, out var p4);
		switch (p1)
		{
		case "CN":
		{
			ConfigDataST_CN configDataST_CN = ConfigDataHelper.ConfigDataLoader.GetConfigDataST_CN(p4);
			if (configDataST_CN != null)
			{
				return configDataST_CN.Value;
			}
			break;
		}
		case "EN":
		{
			ConfigDataST_EN configDataST_EN = ConfigDataHelper.ConfigDataLoader.GetConfigDataST_EN(p4);
			if (configDataST_EN != null)
			{
				return configDataST_EN.Value;
			}
			break;
		}
		case "TW":
		{
			ConfigDataST_TW configDataST_TW = ConfigDataHelper.ConfigDataLoader.GetConfigDataST_TW(p4);
			if (configDataST_TW != null)
			{
				return configDataST_TW.Value;
			}
			break;
		}
		}
		return string.Empty;
	}

	private static void _0024vXc(string p1, out string p2, out int p3)
	{
		string[] array = p1.Split(':');
		if (array.Length != 2)
		{
			p2 = "";
			p3 = 0;
		}
		else
		{
			p2 = array[0];
			p3 = int.Parse(array[1]);
		}
	}
}
