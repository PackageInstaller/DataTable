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
		if (!CharFiltrateInfo.IsFiltrateTypeUnlock(typeof(ArcaneSkillCharFiltrateType)) || GameStaticVar.gamePlayer._0024VgD() < 65)
		{
			return Enumerable.Empty<IStaticActor>();
		}
		return (from staticActor in GameStaticVar.gamePlayer._0024AhD()
			where staticActor._0024cFC() && staticActor._0024GfC() >= 3000 && !HasMaxArcaneSkill(staticActor)
			orderby staticActor._0024GfC() descending
			select staticActor).Take(5);
	}

	private static bool HasMaxArcaneSkill(IStaticActor _1)
	{
		HashSet<int> allSkills = new HashSet<int>(_1._0024rCC(_1: true));
		int charId = _1._0024QeC();
		return ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(charId)?.ArcaneSkills.Any((int num) =>
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(charId, num);
			return allSkills.Contains(num) && allSkills.Contains(configDataInnerForceArcaneSkillInfo.Skill1) && allSkills.Contains(configDataInnerForceArcaneSkillInfo.Skill2);
		}) ?? false;
	}

	public static IEnumerable<IStaticActor> CharFilterInnerForce()
	{
		if (!CharFiltrateInfo.IsFiltrateTypeUnlock(typeof(InnerForceCharFiltrateType)) || GameStaticVar.gamePlayer._0024VgD() < 65)
		{
			return Enumerable.Empty<IStaticActor>();
		}
		return (from staticActor in GameStaticVar.gamePlayer._0024AhD()
			where staticActor._0024thd(InnerPowerBranch.InnerPowerBranch_Main) >= 10 && !IsNextInnerForceUnlock(staticActor)
			orderby staticActor._0024GfC() descending
			select staticActor).Take(5);
	}

	private static bool IsNextInnerForceUnlock(IStaticActor _1)
	{
		int num = _1._0024QeC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
		if (configDataInnerForceCharacterInfo == null)
		{
			return false;
		}
		ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(num);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(num, mainLastUnit);
		if (CharacterInnerUIUtil.GetCurInnerLevel(num, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(num, mainLastUnit))
		{
			return _1._0024fbC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
		}
		return false;
	}

	public static IEnumerable<IStaticActor> CharFilterDivineWeapon()
	{
		if (!CharFiltrateInfo.IsFiltrateTypeUnlock(typeof(DivineWeaponCharFiltrateType)) || GameStaticVar.gamePlayer._0024VgD() < 60)
		{
			return Enumerable.Empty<IStaticActor>();
		}
		return (from staticActor in GameStaticVar.gamePlayer._0024AhD()
			where staticActor._0024vDC() >= 65 && !IsNextInnerForceUnlock(staticActor)
			orderby staticActor._0024GfC() descending
			select staticActor).Take(5);
	}
}
