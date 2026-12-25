using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SkillExtensions
{
	public static int _0024khA(this ISkill p1)
	{
		if (!p1._0024aTC())
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1._0024ATC()).AngerSkillIds.IndexOf(p1._0024wtC());
	}

	public static int _0024KhA(this ISkill p1)
	{
		if (!p1._0024aTC())
		{
			return 0;
		}
		return Math.Max(ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1._0024ATC()).AngerSkillIds.Count - 1, 0);
	}

	public static int _0024lhA(this ISkill p1)
	{
		if (!p1._0024aTC())
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1._0024ATC()).AngerNecessary;
	}

	public static int _0024LhA(this ISkill p1)
	{
		if (p1._0024aTC())
		{
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1._0024ATC());
			if (configDataSkillAngerSlotInfo != null && configDataSkillAngerSlotInfo.AngerSkillIds.Count > 0)
			{
				return configDataSkillAngerSlotInfo.AngerSkillIds.get_Item(0);
			}
		}
		return p1._0024wtC();
	}
}
