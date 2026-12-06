using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_winNotSameElementTypeTeamSum : TaskProgress
{
	public TaskProgress_winNotSameElementTypeTeamSum()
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
		List<Member> members = manualCombatTeam.Members;
		if (members.Count != 3 || members.get_Item(0) == null || members.get_Item(1) == null || members.get_Item(2) == null || !(members.get_Item(0).bindChar != null) || !(members.get_Item(1).bindChar != null) || !(members.get_Item(2).bindChar != null) || members.get_Item(0).bindChar.Data == null || members.get_Item(1).bindChar.Data == null || members.get_Item(2).bindChar.Data == null || !(members.get_Item(0).bindChar.Data.element_type != members.get_Item(1).bindChar.Data.element_type) || !(members.get_Item(0).bindChar.Data.element_type != members.get_Item(2).bindChar.Data.element_type) || !(members.get_Item(1).bindChar.Data.element_type != members.get_Item(2).bindChar.Data.element_type))
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal)
			{
				proto_Task_updateProgress(item.Key, Mathf.Min(value.Progress + 1, value.Goal));
			}
		}
	}
}
