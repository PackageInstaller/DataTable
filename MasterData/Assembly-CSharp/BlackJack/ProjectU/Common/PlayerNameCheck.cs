using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class PlayerNameCheck
{
	public static bool _0024jdb(string _1, string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = -9;
			return false;
		}
		if (_1.IndexOf(" ") > -1)
		{
			_1 = 2001;
			return false;
		}
		_1 = _1.Trim();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_LowerLimitOfPlayerNameLength);
		if (_1.Length < configDataConfigableConstInt)
		{
			_1 = 2012;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_UpperLimitOfPlayerNameLength);
		if (_1.Length > configDataConfigableConstInt2)
		{
			_1 = 2013;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024ldb(_1, _1))
		{
			_1 = 2001;
			return false;
		}
		_1 = 0;
		return true;
	}
}
