using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_suitGroup : TaskProgress
{
	public TaskProgress_suitGroup()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_GroupMaxCountChange>(sig_Flush_EquipUpgrade_GroupMaxCountChange);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_GroupMaxCountChange>(sig_Flush_EquipUpgrade_GroupMaxCountChange);
	}

	private void sig_Flush_EquipUpgrade_GroupMaxCountChange(int in_num)
	{
		int num = 1;
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && in_num >= 4 && num >= value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
