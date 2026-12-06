using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_timeStop : TaskProgress
{
	public TaskProgress_timeStop()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_EnvironmentEffect_timeStop>(CallBack_timeStop);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EnvironmentEffect_timeStop>(CallBack_timeStop);
	}

	private void CallBack_timeStop(bool isOn)
	{
		if (!isOn || Singleton<DCombatSetting>.Get().InAidedBattle)
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal)
			{
				value.Progress++;
				proto_Task_updateProgress(item.Key, value.Progress);
			}
		}
	}
}
