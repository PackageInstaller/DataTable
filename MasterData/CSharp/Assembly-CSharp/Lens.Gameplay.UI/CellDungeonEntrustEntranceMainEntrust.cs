using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceMainEntrust : CellDungeonEntrustEntrance
{
	private const string DUNGEON_ENTRUST_MAIN_PROGRESS = "dungeon_entrust_main_progress";

	private const string DUNGEON_ENTRUST_MAIN_ALL_COMPLETE = "dungeon_entrust_main_complete";

	public override void BindComponent()
	{
		base.BindComponent();
	}

	protected override void SetExtraInfo()
	{
		TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(AzurWorld.DungeonEntrustManager.GetLastCompleteDungeonEntrustId());
		if (!(data == null))
		{
			if (data.id == TDDungeonEntrustTable.GetLastEntrustId())
			{
				progressVal = TDWordsTable.GetData("dungeon_entrust_main_complete").words?.value ?? string.Empty;
				return;
			}
			progressDesc = TDWordsTable.GetData("dungeon_entrust_main_progress").words?.value ?? string.Empty;
			progressVal = data.subName;
		}
	}

	protected override void Enter(Action<bool> onOpened)
	{
		if (config == null)
		{
			onOpened?.Invoke(obj: false);
		}
		else
		{
			UIManager.Open<PageMainEntrust>(null, onOpened);
		}
	}

	protected override void BindRed()
	{
		base.BindRed();
		if (config != null)
		{
			string id = "MainStoryEntrustChapterUnlockRedName";
			AzurWorld.RedDotMgr.BindRedDotRenderer(id, tranNewRedDot.gameObject);
		}
	}

	public override void OnClose()
	{
		if (config != null)
		{
			string name = "MainStoryEntrustChapterUnlockRedName";
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(name);
		}
		base.OnClose();
	}

	protected override void _RefreshDoubleDrop()
	{
		if (moduleRewardUp != null)
		{
			moduleRewardUp.SetDungeonEntrust(EGameEvent.DoubleDrop, EDungeonEntrustEntranceType.MainEntrust);
		}
	}
}
