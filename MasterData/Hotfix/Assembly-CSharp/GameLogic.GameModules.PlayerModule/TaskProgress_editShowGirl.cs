using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_editShowGirl : TaskProgress
{
	public TaskProgress_editShowGirl()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_Edited>(CallBack_ShowGirlEdited);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_Edited>(CallBack_ShowGirlEdited);
	}

	private void CallBack_ShowGirlEdited()
	{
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
