using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_winAllTeamHpLowerThan : TaskProgress
{
	public TaskProgress_winAllTeamHpLowerThan()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	private void CallBack_EndConditionResult(bool win, int conditionFlag)
	{
		if (!win)
		{
			return;
		}
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam == null)
		{
			return;
		}
		List<DCombater> allAliveStandingCombater = manualCombatTeam.GetAllAliveStandingCombater();
		if (allAliveStandingCombater.Count != 3 || allAliveStandingCombater.get_Item(0) == null || allAliveStandingCombater.get_Item(1) == null || allAliveStandingCombater.get_Item(2) == null || allAliveStandingCombater.get_Item(0).Hp <= 0 || allAliveStandingCombater.get_Item(1).Hp <= 0 || allAliveStandingCombater.get_Item(2).Hp <= 0 || allAliveStandingCombater.get_Item(0).MaxHp <= 0 || allAliveStandingCombater.get_Item(1).MaxHp <= 0 || allAliveStandingCombater.get_Item(2).MaxHp <= 0)
		{
			return;
		}
		float a = (float)allAliveStandingCombater.get_Item(0).Hp / (float)allAliveStandingCombater.get_Item(0).MaxHp;
		a = Mathf.Min(a, (float)allAliveStandingCombater.get_Item(1).Hp / (float)allAliveStandingCombater.get_Item(1).MaxHp);
		a = Mathf.Min(a, (float)allAliveStandingCombater.get_Item(2).Hp / (float)allAliveStandingCombater.get_Item(2).MaxHp);
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (a < value.Goal.ToFloat10000() && value.Progress < value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
