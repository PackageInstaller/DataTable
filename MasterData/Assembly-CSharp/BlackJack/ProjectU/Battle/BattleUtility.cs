using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Battle;

public static class BattleUtility
{
	public static bool IsBuffLifeTimeInfinite(int p1)
	{
		if (p1 < 999)
		{
			return p1 < 0;
		}
		return true;
	}

	public static bool CanShowPerformance(BattleActorInfo p1, ConfigDataSkillInfo p2 = null)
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
			if (p1 != null)
			{
				flag = TeamUtility.IsFriendTeamActorId(p1.ActorId);
			}
			break;
		}
		if (!flag && p2 != null && p2.IsFadeCamera == 2)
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
				if (p1 != null)
				{
					flag = TeamUtility.IsFriendTeamActorId(p1.ActorId);
				}
				break;
			}
		}
		return flag;
	}

	public static void UpdateShieldLifeTime(GameObject p1, Text p2, int p3, int p4)
	{
		if (p3 > 0)
		{
			if (p2 != null)
			{
				if (p1 != null)
				{
					p1.SetActiveSafely(p2: true);
				}
				if (p4 > 0)
				{
					p2.SetActiveSafely(p2: true);
					p2.text = p4.ToString();
				}
				else if (p4 == 0)
				{
					p2.SetActiveSafely(p2: false);
				}
				else
				{
					p2.SetActiveSafely(p2: false);
				}
			}
		}
		else if (p1 != null)
		{
			p1.SetActiveSafely(p2: false);
		}
	}
}
