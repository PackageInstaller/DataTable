using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public static class TargetSelectUtil
{
	public static void GetAllTargetsByRelation(IUnit self, ETargetRelation relation, List<IUnit> target, bool selectDead = false)
	{
		int teamIndex = self.teamIndex;
		if (relation == ETargetRelation.None)
		{
			relation = (ETargetRelation)(-1);
		}
		if ((relation & ETargetRelation.Friend) > ETargetRelation.None)
		{
			int targetTeamIndex = BattleTeam.GetTargetTeamIndex(teamIndex, ETargetRelation.Friend);
			foreach (IUnit unit3 in self.GetUnits(targetTeamIndex))
			{
				if ((selectDead || !unit3.IsDead(waitDead: true)) && unit3.unitType != EUnitType.Totem && unit3 != self && !ForbidSelectAction(unit3))
				{
					target.Add(unit3);
				}
			}
		}
		if ((relation & ETargetRelation.Self) > ETargetRelation.None)
		{
			target.Add(self);
		}
		if ((relation & ETargetRelation.Enemy) <= ETargetRelation.None)
		{
			return;
		}
		int targetTeamIndex2 = BattleTeam.GetTargetTeamIndex(teamIndex, ETargetRelation.Enemy);
		foreach (IUnit unit4 in self.GetUnits(targetTeamIndex2))
		{
			if ((selectDead || !unit4.IsDead(waitDead: false)) && unit4.unitType != EUnitType.Totem && unit4 != self && !ForbidSelectAction(unit4))
			{
				target.Add(unit4);
			}
		}
	}

	public static bool ForbidSelectAction(IUnit rUnit)
	{
		if (rUnit != null)
		{
			return rUnit.GetCustomProperty<int>(ECustomProperty.ForbidSelect) > 0;
		}
		return false;
	}

	public static void FilterByRelation(IUnit self, ETargetRelation relation, List<IUnit> targets)
	{
		if (relation == ETargetRelation.None)
		{
			return;
		}
		for (int num = targets.Count - 1; num >= 0; num--)
		{
			IUnit unit = targets.get_Item(num);
			if (unit == null || (relation & BattleUtil.CheckRelation(self, unit)) == 0)
			{
				targets.RemoveAt(num);
			}
		}
	}
}
