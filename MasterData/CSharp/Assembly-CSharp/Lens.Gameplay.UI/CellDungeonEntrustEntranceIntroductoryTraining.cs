using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceIntroductoryTraining : CellDungeonEntrustEntrance
{
	protected override void Enter(Action<bool> onOpened)
	{
		if (config == null)
		{
			onOpened?.Invoke(obj: false);
		}
		else
		{
			UIManager.Open("PageEntrustTaskNew", null, onOpened);
		}
	}

	protected override void _RefreshNewRedDot()
	{
		base._RefreshNewRedDot();
		bool flag = StoreManager.GetStore<EntrustTaskNewStore>().HasAnyNewState();
		string entranceRedDotName = AzurWorld.DungeonEntrustManager.GetEntranceRedDotName(3);
		bool redDotState = AzurWorld.RedDotMgr.GetRedDotState(entranceRedDotName);
		if ((bool)tranNewRedDot)
		{
			tranNewRedDot.gameObject.SetActive(flag && !redDotState);
		}
	}
}
