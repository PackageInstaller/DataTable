using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CareerDungeon : UIBase
{
	private Ctrl_DailyDungeon _ctrlDailyDungeon;

	public Transform[] trans_newReds = new Transform[6];

	[Header("多倍掉落")]
	public GameObject[] uiObj_dungeonDrops = new GameObject[6];

	public UILabel[] uiLabel_dungeonDrops = new UILabel[6];

	[Header("额外掉落")]
	public GameObject[] uiObj_dungeonExtraDrops = new GameObject[6];

	public UILayoutTable[] uILayoutTables = new UILayoutTable[6];

	public GameObject uiObj_extraDrop;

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
		_ctrlDailyDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>();
		Singleton<SignalManager>.Get().Subscribe<Signal_CareerDungeon_EnterActivity>(CallBack_EnterActivity);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_CareerDungeon_New>(CallBack_RefreshNewRed);
		PlayAnim("UI_CareerDungeon_Loop", 1);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_CareerDungeon_EnterActivity>(CallBack_EnterActivity);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_CareerDungeon_New>(CallBack_RefreshNewRed);
	}

	public override void RequestData()
	{
		base.RequestData();
		CallBack_RefreshNewRed();
		RefreshDungeonDrop();
		RefreshExtraDrop();
		RepositionActivityDrop();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CareerDungeonTitle", PrefabName);
	}

	private void CallBack_EnterActivity(int inIndex)
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(inIndex);
	}

	public void Callback_ClickEntrance1()
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(1);
	}

	public void Callback_ClickEntrance2()
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(2);
	}

	public void Callback_ClickEntrance3()
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(3);
	}

	public void Callback_ClickEntrance4()
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(4);
	}

	public void Callback_ClickEntrance5()
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(5);
	}

	public void Callback_ClickEntrance6()
	{
		_ctrlDailyDungeon.RP_EnterCareerDungeon(6);
	}

	private void CallBack_RefreshNewRed()
	{
		for (int i = 0; i < trans_newReds.Length; i++)
		{
			List<int> intList = GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_CAREER_DUNGEON_ID_LIST + (i + 1));
			bool active = false;
			for (int j = 0; j < intList.Count; j++)
			{
				if (Singleton<RedManager>.Get().CheckDailyDungeonIsNew(intList.get_Item(j)))
				{
					active = true;
					break;
				}
			}
			GLMisc.SetNewRedPoint(trans_newReds[i], active, 155, 310);
		}
	}

	private void RefreshDungeonDrop()
	{
		int dungeonDropExtraTimes = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetDungeonDropExtraTimes(EnumActivitySubType.CareerDungeonDrop);
		if (dungeonDropExtraTimes > 0)
		{
			GLMisc.SetActive(uiObj_dungeonDrops, in_enable: true);
			for (int i = 0; i < uiLabel_dungeonDrops.Length; i++)
			{
				GLMisc.SetText(uiLabel_dungeonDrops[i], GLMisc.StringText("UI_AcitityDungeonDropTimes_" + dungeonDropExtraTimes));
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_dungeonDrops, in_enable: false);
		}
	}

	private void RefreshExtraDrop()
	{
		bool item = Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop;
		GLMisc.SetActive(uiObj_extraDrop, item);
		GLMisc.SetActive(uiObj_dungeonExtraDrops, item);
	}

	private void RepositionActivityDrop()
	{
		for (int i = 0; i < uILayoutTables.Length; i++)
		{
			if (uILayoutTables[i] != null)
			{
				uILayoutTables[i].Reposition();
			}
		}
	}
}
