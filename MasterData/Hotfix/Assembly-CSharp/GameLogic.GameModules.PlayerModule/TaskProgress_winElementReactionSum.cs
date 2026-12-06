using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.WorldModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_winElementReactionSum : TaskProgress
{
	public TaskProgress_winElementReactionSum()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndConditionResult>(CallBack_EndConditionResult);
	}

	private void CallBack_EndConditionResult(bool win, int conditionFlag)
	{
		if (!win || !MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			return;
		}
		DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		if (dungeonContext == null)
		{
			return;
		}
		DungeonContext_battleStatisticListener__elementReaction elementReactionStatistic = dungeonContext.GetElementReactionStatistic();
		if (elementReactionStatistic == null)
		{
			return;
		}
		int num = ((!(_trait.y == "0")) ? elementReactionStatistic.GetElementReactionCount(_trait.y) : elementReactionStatistic.GetAllCount());
		if (num <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal)
			{
				proto_Task_updateProgress(item.Key, Mathf.Min(value.Progress + num, value.Goal));
			}
		}
	}
}
