using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI.BackFlow;

public class OperateLongTimeBackFlowUtil
{
	public static IEnumerable<IStaticActor> CharFilterArcaneSkill()
	{
		if (!CharFiltrateInfo.IsFiltrateTypeUnlock(typeof(ArcaneSkillCharFiltrateType)) || GameStaticVar.gamePlayer._0024wmD() < 65)
		{
			return Enumerable.Empty<IStaticActor>();
		}
		return (from p1 in GameStaticVar.gamePlayer._0024SnD()
			where p1._0024wKC() && p1._0024AKC() >= 3000 && !HasMaxArcaneSkill(p1)
			orderby p1._0024AKC() descending
			select p1).Take(5);
	}

	private static bool HasMaxArcaneSkill(IStaticActor p1)
	{
		HashSet<int> allSkills = new HashSet<int>(p1._0024IiC(p1: true));
		int charId = p1._0024IJC();
		return ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(charId)?.ArcaneSkills.Any((int num) =>
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(charId, num);
			return allSkills.Contains(num) && allSkills.Contains(configDataInnerForceArcaneSkillInfo.Skill1) && allSkills.Contains(configDataInnerForceArcaneSkillInfo.Skill2);
		}) ?? false;
	}

	public static IEnumerable<IStaticActor> CharFilterInnerForce()
	{
		if (!CharFiltrateInfo.IsFiltrateTypeUnlock(typeof(InnerForceCharFiltrateType)) || GameStaticVar.gamePlayer._0024wmD() < 65)
		{
			return Enumerable.Empty<IStaticActor>();
		}
		return (from p1 in GameStaticVar.gamePlayer._0024SnD()
			where p1._0024XMd(InnerPowerBranch.InnerPowerBranch_Main) >= 10 && !IsNextInnerForceUnlock(p1)
			orderby p1._0024AKC() descending
			select p1).Take(5);
	}

	private static bool IsNextInnerForceUnlock(IStaticActor p1)
	{
		int p2 = p1._0024IJC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p2);
		if (configDataInnerForceCharacterInfo == null)
		{
			return false;
		}
		ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(p2);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p2, mainLastUnit);
		if (CharacterInnerUIUtil.GetCurInnerLevel(p2, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(p2, mainLastUnit))
		{
			return p1._0024WgC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
		}
		return false;
	}

	public static IEnumerable<IStaticActor> CharFilterDivineWeapon()
	{
		if (!CharFiltrateInfo.IsFiltrateTypeUnlock(typeof(DivineWeaponCharFiltrateType)) || GameStaticVar.gamePlayer._0024wmD() < 60)
		{
			return Enumerable.Empty<IStaticActor>();
		}
		return (from p1 in GameStaticVar.gamePlayer._0024SnD()
			where p1._0024MjC() >= 65 && !IsNextInnerForceUnlock(p1)
			orderby p1._0024AKC() descending
			select p1).Take(5);
	}
}
