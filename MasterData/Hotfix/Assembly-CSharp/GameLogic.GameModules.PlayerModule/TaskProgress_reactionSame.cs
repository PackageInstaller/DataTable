using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_reactionSame : TaskProgress
{
	public TaskProgress_reactionSame()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__sameElementReaction>(CallBack_SameElementReaction);
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__differentElementReaction>(CallBack_DiffElementReaction);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__sameElementReaction>(CallBack_SameElementReaction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__differentElementReaction>(CallBack_DiffElementReaction);
	}

	private void CallBack_SameElementReaction(int count)
	{
		if (!(_trait.y == "1"))
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && count >= value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}

	private void CallBack_DiffElementReaction(int count)
	{
		if (!(_trait.y == "2"))
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && count >= value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
