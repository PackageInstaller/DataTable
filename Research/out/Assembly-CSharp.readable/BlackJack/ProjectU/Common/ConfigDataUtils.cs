using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ConfigDataUtils
{
	public static string _0024Shb(string p1)
	{
		if (ConfigDataHelper.StringTableProvider == null)
		{
			return null;
		}
		return ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(p1);
	}

	public static string _0024thb(StringTableId p1)
	{
		if (ConfigDataHelper.ConfigDataLoader != null)
		{
			ConfigDataStringTable configDataStringTable = ConfigDataHelper.ConfigDataLoader.GetConfigDataStringTable((int)p1);
			if (configDataStringTable != null)
			{
				return _0024Shb(configDataStringTable.ValueStrKey);
			}
		}
		return "";
	}

	public static string _0024Thb(int p1)
	{
		if (p1 == 0)
		{
			return "Ok";
		}
		ConfigDataErrorCodeStringTable configDataErrorCodeStringTable = ConfigDataLoader.Instance.GetConfigDataErrorCodeStringTable(p1);
		if (configDataErrorCodeStringTable == null)
		{
			DebugUtility._0024WDb("配置表中不存在描述信息，ErrorCode: " + p1);
			return "Unknow ErrorCode: " + p1;
		}
		return _0024Shb(configDataErrorCodeStringTable.ContentStrKey);
	}

	public static string _0024uhb(ConfigableConstId p1, string p2 = "")
	{
		if (ConfigDataLoader.Instance != null)
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst((int)p1);
			if (configDataConfigableConst != null)
			{
				p2 = configDataConfigableConst.StringValue;
			}
		}
		return p2;
	}

	public static int _0024Uhb(ConfigableConstId p1)
	{
		if (ConfigDataLoader.Instance != null)
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst((int)p1);
			if (configDataConfigableConst != null)
			{
				return configDataConfigableConst.Value;
			}
		}
		return 0;
	}
}
