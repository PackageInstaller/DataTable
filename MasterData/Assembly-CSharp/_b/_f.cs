using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace _0024b;

internal static class _0024f
{
	public static string _0024DSc(string _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Empty;
		}
		_0024eSc(_1, out var _, out var _3);
		switch (_1)
		{
		case "CN":
		{
			ConfigDataST_CN configDataST_CN = ConfigDataHelper.ConfigDataLoader.GetConfigDataST_CN(_3);
			if (configDataST_CN != null)
			{
				return configDataST_CN.Value;
			}
			break;
		}
		case "EN":
		{
			ConfigDataST_EN configDataST_EN = ConfigDataHelper.ConfigDataLoader.GetConfigDataST_EN(_3);
			if (configDataST_EN != null)
			{
				return configDataST_EN.Value;
			}
			break;
		}
		case "TW":
		{
			ConfigDataST_TW configDataST_TW = ConfigDataHelper.ConfigDataLoader.GetConfigDataST_TW(_3);
			if (configDataST_TW != null)
			{
				return configDataST_TW.Value;
			}
			break;
		}
		}
		return string.Empty;
	}

	private static void _0024eSc(string _1, out string _1, out int _1)
	{
		string[] array = _1.Split(':');
		if (array.Length != 2)
		{
			_1 = "";
			_1 = 0;
		}
		else
		{
			_1 = array[0];
			_1 = int.Parse(array[1]);
		}
	}
}
