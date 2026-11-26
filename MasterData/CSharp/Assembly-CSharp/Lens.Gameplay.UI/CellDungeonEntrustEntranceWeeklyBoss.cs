using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceWeeklyBoss : CellDungeonEntrustEntrance
{
	protected override void BindRed()
	{
		string id = "WeeklyBossEntrustChapterUnlockRedName";
		AzurWorld.RedDotMgr.BindRedDotRenderer(id, tranNewRedDot.gameObject);
	}

	public override void OnClose()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("WeeklyBossEntrustChapterUnlockRedName");
		base.OnClose();
	}

	protected override void SetExtraInfo()
	{
		int num = LuaShitManager.GetTable("L_PlayerStore").DoFunc<int, int>("getCurrencyNum", 104);
		int num2 = TDGameTable.QueryInt(ConstType.Weeklychallengetimes);
		progressDesc = TDWordsTable.GetValue("ui_dungeon_weekly_times_limit_simple");
		progressVal = $"{num}/{num2}";
	}

	protected override void Enter(Action<bool> onOpened)
	{
		if (config == null)
		{
			onOpened?.Invoke(obj: false);
			return;
		}
		StoreManager.GetStore<MultiTeamStore>().TryStopMatch();
		UIManager.Open<PageDungeonEntrustWeeklyBoss>(null, onOpened);
	}
}
