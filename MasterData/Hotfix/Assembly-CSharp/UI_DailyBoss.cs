using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

public class UI_DailyBoss : UIBase
{
	[Header("魂迹Boss章节")]
	public UIComponent_DailyBossDungeon[] arrComp_dailyDungeon = new UIComponent_DailyBossDungeon[5];

	private Ctrl_DailyDungeon _ctrlDailyDungeon;

	private int _playIndex;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_RefreshDatas>(CallBack_RefreshDatas);
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_RefreshDungeonExtraDrop>(CallBack_RefreshDungeonExtraDrop);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_DailyBoss_New>(CallBack_RefreshNewRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_DialyBoss_EnterType>(CallBack_EnterType);
		_ctrlDailyDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>();
		_ctrlDailyDungeon.RP_RefreshBossData();
		_playIndex = 0;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_RefreshDatas>(CallBack_RefreshDatas);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_RefreshDungeonExtraDrop>(CallBack_RefreshDungeonExtraDrop);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_DailyBoss_New>(CallBack_RefreshNewRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DialyBoss_EnterType>(CallBack_EnterType);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_FunctionNameText25", PrefabName);
	}

	public void CB_GotoTask()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Task });
	}

	public void CB_GotoTaskPath()
	{
	}

	private void CallBack_RefreshDatas(GameData_Dungeon[] basedatagroups, GameData_DungeonGeneral[] dungeondatagroups)
	{
		if (basedatagroups == null || dungeondatagroups == null)
		{
			return;
		}
		for (int i = 0; i < basedatagroups.Length; i++)
		{
			if (basedatagroups[i] != null)
			{
				arrComp_dailyDungeon[i].Init(basedatagroups[i], dungeondatagroups[i], 0, dungeondatagroups[i].type, typeDungeonHasNew: false);
			}
		}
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

	private void CallBack_EnterType(int type)
	{
		for (int i = 0; i < arrComp_dailyDungeon.Length; i++)
		{
			if (arrComp_dailyDungeon[i] != null && arrComp_dailyDungeon[i].Type == type)
			{
				arrComp_dailyDungeon[i].DoClick();
			}
		}
	}

	private void CallBack_RefreshDungeonDrop(int times)
	{
		for (int i = 0; i < arrComp_dailyDungeon.Length; i++)
		{
			arrComp_dailyDungeon[i].RefreshDungeonDrop(times);
		}
	}

	private void CallBack_RefreshDungeonExtraDrop(bool isExtra)
	{
		for (int i = 0; i < arrComp_dailyDungeon.Length; i++)
		{
			arrComp_dailyDungeon[i].RefreshExtraDrop(isExtra);
		}
	}
}
