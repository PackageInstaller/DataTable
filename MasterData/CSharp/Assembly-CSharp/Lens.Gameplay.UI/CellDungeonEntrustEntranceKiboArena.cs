using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceKiboArena : CellDungeonEntrustEntrance
{
	protected override void _OnClickLock()
	{
		if (!(config == null))
		{
			if (StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(config.systemUnLockId))
			{
				base._OnClickLock();
			}
			else
			{
				AzurWorld.KiboArenaSystemMgr.OnClick_kiboLock();
			}
		}
	}

	protected override void Enter(Action<bool> onOpened)
	{
		if (config == null)
		{
			onOpened?.Invoke(obj: false);
			return;
		}
		StoreManager.GetStore<MultiTeamStore>().TryStopMatch();
		UIManager.Open("pageKiboDuelPVPEntrance", null, onOpened);
	}
}
