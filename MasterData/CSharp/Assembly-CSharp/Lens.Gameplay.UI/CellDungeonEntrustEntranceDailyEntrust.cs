using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceDailyEntrust : CellDungeonEntrustEntrance
{
	public override void OnClose()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("DungeonMaterialEntrance");
		base.OnClose();
	}

	protected override void BindRed()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer("DungeonMaterialEntrance", go_redDot);
	}

	protected override void Enter(Action<bool> onOpened)
	{
		StoreManager.GetStore<MultiTeamStore>().TryStopMatch();
		UIManager.Open<PageDungeonMaterial>(null, onOpened);
	}

	protected override void _RefreshDoubleDrop()
	{
		if (moduleRewardUp != null)
		{
			moduleRewardUp.SetDungeonEntrust(EGameEvent.DoubleDrop, EDungeonEntrustEntranceType.DailyEntrust);
		}
	}
}
