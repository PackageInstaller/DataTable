using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_winDifferentReaction : TaskProgress
{
	public TaskProgress_winDifferentReaction()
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
		DungeonContext_battleStatisticListener__elementReaction dungeonContext_battleStatisticListener__elementReaction = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext()?.GetElementReactionStatistic();
		if (dungeonContext_battleStatisticListener__elementReaction == null)
		{
			return;
		}
		int differentReactionTriggerCount = dungeonContext_battleStatisticListener__elementReaction.GetDifferentReactionTriggerCount();
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && differentReactionTriggerCount >= value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
