using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SouShenHelper
{
	public static int _0024EMb(int p1)
	{
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(p1);
		if (configDataSouShenEffectInfo == null)
		{
			return 0;
		}
		if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
		{
			return configDataSouShenEffectInfo.P1;
		}
		return 0;
	}

	public static bool _0024fMb(int p1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1);
		if (configDataSouShenSpellCardInfo == null || configDataSouShenSpellCardInfo.UseCardSelectCond)
		{
			return false;
		}
		return _0024FMb(configDataSouShenSpellCardInfo.CardEffects);
	}

	public static bool _0024FMb(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo != null && configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataSouShenEffectInfo.P1);
				if (configDataSkillInfo != null && configDataSkillInfo.CastAreaFormType != SkillFormType.SkillFormType_SingleGridOrSelf && configDataSkillInfo.CastAreaFormType != SkillFormType.SkillFormType_All)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static List<ConfigDataSouShenCardInfo> _0024gMb(Predicate<ConfigDataSouShenCardInfo> p1)
	{
		List<ConfigDataSouShenCardInfo> list = new List<ConfigDataSouShenCardInfo>();
		foreach (KeyValuePair<int, ConfigDataSouShenCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenCardInfo())
		{
			ConfigDataSouShenCardInfo value = item.Value;
			if (!value.IsNPCOnly && !value.IsDisabled && p1(value))
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSouShenCardInfo configDataSouShenCardInfo, ConfigDataSouShenCardInfo configDataSouShenCardInfo2) => configDataSouShenCardInfo.ID.CompareTo(configDataSouShenCardInfo2.ID));
		return list;
	}
}
