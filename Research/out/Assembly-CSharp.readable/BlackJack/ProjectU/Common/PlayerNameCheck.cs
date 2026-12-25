using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class PlayerNameCheck
{
	public static bool _0024ODb(string p1, string p2, out int p3)
	{
		if (string.IsNullOrEmpty(p2))
		{
			p3 = -9;
			return false;
		}
		if (p2.IndexOf(" ") > -1)
		{
			p3 = 2001;
			return false;
		}
		p2 = p2.Trim();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_LowerLimitOfPlayerNameLength);
		if (p2.Length < configDataConfigableConstInt)
		{
			p3 = 2012;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_UpperLimitOfPlayerNameLength);
		if (p2.Length > configDataConfigableConstInt2)
		{
			p3 = 2013;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024QDb(p1, p2))
		{
			p3 = 2001;
			return false;
		}
		p3 = 0;
		return true;
	}
}
