using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

public class UI_DailyDungeon : UIBase
{
	[Header("Common")]
	public UIComponent_DailyDungeon[] arrComp_dailyDungeon = new UIComponent_DailyDungeon[5];

	private Ctrl_DailyDungeon _ctrlDailyDungeon;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshDatas>(CallBack_RefreshDatas);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_EnterActivity>(CallBack_EnterActivity);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_Refresh>(CallBack_Init);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshDungeonExtraDrop>(CallBack_RefreshDungeonExtraDrop);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_DailyDungeon_New>(CallBack_RefreshNewRed);
		_ctrlDailyDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlDailyDungeon.RP_InitData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshDatas>(CallBack_RefreshDatas);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_EnterActivity>(CallBack_EnterActivity);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_Refresh>(CallBack_Init);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshDungeonExtraDrop>(CallBack_RefreshDungeonExtraDrop);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_DailyDungeon_New>(CallBack_RefreshNewRed);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_DailyDungeonTitle", PrefabName);
	}

	private void CallBack_Init()
	{
		_ctrlDailyDungeon.RP_InitData();
	}

	private void CallBack_RefreshDatas(GameData_Dungeon[] baseDataGroups, GameData_DungeonGeneral[] dungeonDataGroups)
	{
		if (baseDataGroups == null || dungeonDataGroups == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (i < baseDataGroups.Length && i < dungeonDataGroups.Length)
			{
				GameData_Dungeon gameData_Dungeon = baseDataGroups[i];
				GameData_DungeonGeneral gameData_DungeonGeneral = dungeonDataGroups[i];
				if (gameData_DungeonGeneral != null && gameData_Dungeon != null && !(arrComp_dailyDungeon[i] == null))
				{
					arrComp_dailyDungeon[i].Init(gameData_Dungeon, gameData_DungeonGeneral, i + 1);
				}
			}
		}
	}

	private void CallBack_EnterActivity(int inIndex)
	{
		_ctrlDailyDungeon.RP_EnterActivity(inIndex);
	}

	private void CallBack_RefreshNewRed()
	{
		for (int i = 0; i < arrComp_dailyDungeon.Length; i++)
		{
			if (arrComp_dailyDungeon[i] != null)
			{
				arrComp_dailyDungeon[i].RefreshNewRed();
			}
		}
	}

	private void CallBack_RefreshDungeonDrop(int times)
	{
		for (int i = 0; i < arrComp_dailyDungeon.Length; i++)
		{
			if (arrComp_dailyDungeon[i] != null)
			{
				arrComp_dailyDungeon[i].RefreshDungeonDrop(times);
			}
		}
	}

	private void CallBack_RefreshDungeonExtraDrop(bool isExtra)
	{
		for (int i = 0; i < arrComp_dailyDungeon.Length; i++)
		{
			if (arrComp_dailyDungeon[i] != null)
			{
				arrComp_dailyDungeon[i].RefreshDungeonExtraDrop(isExtra);
			}
		}
	}
}
