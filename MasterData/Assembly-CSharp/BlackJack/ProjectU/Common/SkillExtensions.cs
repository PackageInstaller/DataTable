using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SkillExtensions
{
	public static int _0024VGA(this ISkill _1)
	{
		if (!_1._0024BSC())
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024cSC()).AngerSkillIds.IndexOf(_1._0024XsC());
	}

	public static int _0024wGA(this ISkill _1)
	{
		if (!_1._0024BSC())
		{
			return 0;
		}
		return Math.Max(ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024cSC()).AngerSkillIds.Count - 1, 0);
	}

	public static int _0024WGA(this ISkill _1)
	{
		if (!_1._0024BSC())
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024cSC()).AngerNecessary;
	}

	public static int _0024xGA(this ISkill _1)
	{
		if (_1._0024BSC())
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024cSC());
			if (configDataSkillAngerSlotInfo != null && configDataSkillAngerSlotInfo.AngerSkillIds.Count > 0)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.get_Item(0);
			}
		}
		return _1._0024XsC();
	}
}
