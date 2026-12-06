using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_reactionInSec : TaskProgress
{
	private List<float> _listReactionInfo = new List<float>();

	private int _interval = -1;

	public int Interval
	{
		get
		{
			if (_interval == -1)
			{
				return _trait.y.ToInt();
			}
			return _interval;
		}
	}

	public TaskProgress_reactionInSec()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
	}

	private void CallBack_ElementMerge(DCombater combater, int oldElementType, int newElementType, int elementReactionId)
	{
		float frameTime = GLMisc.GetFrameTime();
		for (int num = _listReactionInfo.Count - 1; num >= 0; num--)
		{
			float num2 = _listReactionInfo.get_Item(num);
			if (frameTime - num2 > (float)Interval)
			{
				_listReactionInfo.RemoveAt(num);
			}
		}
		_listReactionInfo.Add(frameTime);
		CheckUpdateProgress(_listReactionInfo.Count);
	}

	private void CheckUpdateProgress(int newCount)
	{
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && newCount >= value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
