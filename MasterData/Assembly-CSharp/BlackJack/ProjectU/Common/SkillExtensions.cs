using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SkillExtensions
{
	public static int _0024YGA(this ISkill _1)
	{
		if (!_1._0024EoC())
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024foC()).AngerSkillIds.IndexOf(_1._0024AoC());
	}

	public static int _0024zGA(this ISkill _1)
	{
		if (!_1._0024EoC())
		{
			return 0;
		}
		return Math.Max(ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024foC()).AngerSkillIds.Count - 1, 0);
	}

	public static int _0024ZGA(this ISkill _1)
	{
		if (!_1._0024EoC())
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024foC()).AngerNecessary;
	}

	public static int _0024ahA(this ISkill _1)
	{
		if (_1._0024EoC())
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024foC());
			if (configDataSkillAngerSlotInfo != null && configDataSkillAngerSlotInfo.AngerSkillIds.Count > 0)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.get_Item(0);
			}
		}
		return _1._0024AoC();
	}
}
