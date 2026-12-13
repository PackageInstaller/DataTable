using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Battle;

public static class BattleUtility
{
	public static bool IsBuffLifeTimeInfinite(int _1)
	{
		if (_1 < 999)
		{
			return _1 < 0;
		}
		return true;
	}

	public static bool CanShowPerformance(BattleActorInfo _1, ConfigDataSkillInfo _1 = null)
	{
		if (BattleStaticVar.isInCutSceneState || BattleStaticVar.isPerformanceBattle || BattleStaticVar.isCutsceneExcuting)
		{
			return true;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_OldRegionTeam)
		{
			return false;
		}
		bool flag = true;
		switch ((CombatAniMode)BattleStaticVar.CombatAniMode)
		{
		case CombatAniMode.Close:
			flag = false;
			break;
		case CombatAniMode.Open:
			flag = true;
			break;
		case CombatAniMode.Mine:
			if (_1 != null)
			{
				flag = TeamUtility.IsFriendTeamActorId(_1.ActorId);
			}
			break;
		}
		if (!flag && _1 != null && _1.IsFadeCamera == 2)
		{
			switch ((CombatAniMode)BattleStaticVar.CombatSpeAniMode)
			{
			case CombatAniMode.Close:
				flag = false;
				break;
			case CombatAniMode.Open:
				flag = true;
				break;
			case CombatAniMode.Mine:
				if (_1 != null)
				{
					flag = TeamUtility.IsFriendTeamActorId(_1.ActorId);
				}
				break;
			}
		}
		return flag;
	}

	public static void UpdateShieldLifeTime(GameObject _1, Text _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			if (_1 != null)
			{
				if (_1 != null)
				{
					_1.SetActiveSafely(_1: true);
				}
				if (_1 > 0)
				{
					_1.SetActiveSafely(_1: true);
					_1.text = _1.ToString();
				}
				else if (_1 == 0)
				{
					_1.SetActiveSafely(_1: false);
				}
				else
				{
					_1.SetActiveSafely(_1: false);
				}
			}
		}
		else if (_1 != null)
		{
			_1.SetActiveSafely(_1: false);
		}
	}
}
