using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ConfigDataUtils
{
	public static string _0024MGb(string _1)
	{
		if (ConfigDataHelper.StringTableProvider == null)
		{
			return null;
		}
		return ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(_1);
	}

	public static string _0024nGb(StringTableId _1)
	{
		if (ConfigDataHelper.ConfigDataLoader != null)
		{
			ConfigDataStringTable configDataStringTable = ConfigDataHelper.ConfigDataLoader.GetConfigDataStringTable((int)_1);
			if (configDataStringTable != null)
			{
				return _0024MGb(configDataStringTable.ValueStrKey);
			}
		}
		return "";
	}

	public static string _0024NGb(int _1)
	{
		if (_1 == 0)
		{
			return "Ok";
		}
		ConfigDataErrorCodeStringTable configDataErrorCodeStringTable = ConfigDataLoader.Instance.GetConfigDataErrorCodeStringTable(_1);
		if (configDataErrorCodeStringTable == null)
		{
			DebugUtility._0024rdb("配置表中不存在描述信息，ErrorCode: " + _1);
			return "Unknow ErrorCode: " + _1;
		}
		return _0024MGb(configDataErrorCodeStringTable.ContentStrKey);
	}

	public static string _0024oGb(ConfigableConstId _1, string _1 = "")
	{
		if (ConfigDataLoader.Instance != null)
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst((int)_1);
			if (configDataConfigableConst != null)
			{
				_1 = configDataConfigableConst.StringValue;
			}
		}
		return _1;
	}

	public static int _0024OGb(ConfigableConstId _1)
	{
		if (ConfigDataLoader.Instance != null)
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst((int)_1);
			if (configDataConfigableConst != null)
			{
				return configDataConfigableConst.Value;
			}
		}
		return 0;
	}
}
