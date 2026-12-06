using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_elementReaction : TaskProgress
{
	public TaskProgress_elementReaction()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__elementReaction>(CallBack_ElementReaction);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__elementReaction>(CallBack_ElementReaction);
	}

	private void CallBack_ElementReaction(string elementAlias, int count, int all)
	{
		if (_trait.y == "0")
		{
			count = all;
			if (count <= 0)
			{
				return;
			}
		}
		else if (!elementAlias.Contains(_trait.y))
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
