using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_DailyDungeonEntrance : UIBase
{
	private static readonly int _NUMBER_DUNGEON_TYPE = 5;

	private Ctrl_DailyDungeonEntrance _ctrlDailyDungeon;

	private GameData_DungeonGeneral _dungeonGeneral;

	private GameData_Dungeon _dungeon;

	private int _starUnlock;

	[Header("Common")]
	public GameObject uiObj_normalBg;

	public GameObject uiObj_normalContent;

	public UICtrl_DailyDungeonEntrance UICtrlDailyDungeonEntrance;

	public GameObject[] arrObj_texBg = new GameObject[_NUMBER_DUNGEON_TYPE];

	public UITexture texture_careerBg;

	[Header("职业本")]
	public GameObject uiObj_careerDungeon;

	public UI2DSprite sprite_career;

	public GameObject uiObj_extraDrop;

	public UIInst_TRStamia uIInst_TRStamia;

	public GameObject uiObj_actCoin;

	public Component_Coin compCoin;

	public Transform trans_btn_left;

	public Transform trans_btn_right;

	private int _latestSecond;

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
		uIInst_TRStamia.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshChildData>(CallBack_RefreshChildData);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshChildState>(CallBack_RefreshChildState);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_ShowDetail>(CallBack_ShowDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_DailyDungeon_RefreshExtraDrop>(CallBack_RefreshExtraDrop);
		(bool drop, int actId) tuple = Singleton<ActivityCharacterManager>.Get().IsExtraDrop();
		bool item = tuple.drop;
		int item2 = tuple.actId;
		GameData_Item actCoin = Singleton<ActivityCharacterManager>.Get().GetActCoin(item2);
		if ((actCoin != null) & item)
		{
			compCoin.SetItemId(actCoin.ID);
			GLMisc.SetActive(uiObj_actCoin, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_actCoin, in_enable: false);
		}
		_ctrlDailyDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeonEntrance>();
		_ctrlDailyDungeon.RP_InitChildData();
	}

	public override void Term()
	{
		base.Term();
		uIInst_TRStamia.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshChildData>(CallBack_RefreshChildData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshChildState>(CallBack_RefreshChildState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_ShowDetail>(CallBack_ShowDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DailyDungeon_RefreshExtraDrop>(CallBack_RefreshExtraDrop);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(_ctrlDailyDungeon.GetDungeonTitle(), PrefabName);
	}

	public void Callback_SwitchLeft()
	{
		Ctrl_DailyDungeon controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>();
		Ctrl_DailyDungeonEntrance controller2 = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeonEntrance>();
		switch (controller.GetDailyDungeonType())
		{
		case 2:
			controller.RP_EnterActivity(1);
			controller2.RP_InitChildData();
			break;
		case 3:
			controller.RP_EnterActivity(2);
			controller2.RP_InitChildData();
			break;
		case 4:
		{
			int dailyDungeonCareer = controller.GetDailyDungeonCareer();
			if (dailyDungeonCareer > 1)
			{
				controller.RP_EnterCareerDungeon(dailyDungeonCareer - 1);
				controller2.RP_InitChildData();
			}
			break;
		}
		case 5:
			controller.RP_EnterActivity(3);
			controller2.RP_InitChildData();
			break;
		}
		ShowOverlayProcess();
	}

	public void Callback_SwitchRight()
	{
		Ctrl_DailyDungeon controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>();
		Ctrl_DailyDungeonEntrance controller2 = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeonEntrance>();
		switch (controller.GetDailyDungeonType())
		{
		case 1:
			controller.RP_EnterActivity(2);
			controller2.RP_InitChildData();
			break;
		case 2:
			controller.RP_EnterActivity(3);
			controller2.RP_InitChildData();
			break;
		case 3:
			controller.RP_EnterActivity(5);
			controller2.RP_InitChildData();
			break;
		case 4:
		{
			int dailyDungeonCareer = controller.GetDailyDungeonCareer();
			if (dailyDungeonCareer < 6)
			{
				controller.RP_EnterCareerDungeon(dailyDungeonCareer + 1);
				controller2.RP_InitChildData();
			}
			break;
		}
		}
		ShowOverlayProcess();
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_Refresh>()?.Invoke();
	}

	public void CB_QuickStart()
	{
		if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonGeneral.ID))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_CatalogStoryList_LockTip"),
				string.Empty
			});
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepPop });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_SweepPop__SetContent>(new object[2] { _dungeon, _dungeonGeneral });
		}
	}

	private void CallBack_RefreshChildData(List<GameData_Dungeon> listBaseData, List<GameData_DungeonGeneral> listDungeonData)
	{
		if (listBaseData == null || listDungeonData == null || listBaseData.Count == 0 || listDungeonData.Count == 0)
		{
			return;
		}
		int dungeonType = _ctrlDailyDungeon.GetDungeonType();
		if (listDungeonData.get_Item(0).type <= 5)
		{
			UICtrlDailyDungeonEntrance.RefreshData(listBaseData.Count, dungeonType);
			UICtrlDailyDungeonEntrance.SetDatas(listBaseData, listDungeonData, _ctrlDailyDungeon.GetDungeonCareerIndex());
			UICtrlDailyDungeonEntrance.FocusOnDungeon();
		}
		GLMisc.SetActive(trans_btn_left, in_enable: true);
		GLMisc.SetActive(trans_btn_right, in_enable: true);
		switch (dungeonType)
		{
		case 1:
			GLMisc.SetActive(trans_btn_left, in_enable: false);
			GLMisc.SetActive(trans_btn_right, in_enable: true);
			break;
		case 5:
			GLMisc.SetActive(trans_btn_left, in_enable: true);
			GLMisc.SetActive(trans_btn_right, in_enable: false);
			break;
		case 4:
			switch (_ctrlDailyDungeon.GetDungeonCareerIndex())
			{
			case 1:
				GLMisc.SetActive(trans_btn_left, in_enable: false);
				GLMisc.SetActive(trans_btn_right, in_enable: true);
				break;
			case 6:
				GLMisc.SetActive(trans_btn_left, in_enable: true);
				GLMisc.SetActive(trans_btn_right, in_enable: false);
				break;
			}
			break;
		}
	}

	private void CallBack_RefreshChildState(List<GameData_Dungeon> listBaseData, List<GameData_DungeonGeneral> listDungeonData)
	{
		if (listBaseData != null && listDungeonData != null && listBaseData.Count != 0 && listDungeonData.Count != 0)
		{
			_ctrlDailyDungeon.GetDungeonType();
			if (listDungeonData.get_Item(0).type <= 5)
			{
				UICtrlDailyDungeonEntrance.RefreshDatas(listBaseData, listDungeonData, _ctrlDailyDungeon.GetDungeonCareerIndex());
			}
		}
	}

	private void CallBack_ShowDetail(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData)
	{
		if (baseData != null && dungeonData != null)
		{
			_ctrlDailyDungeon.RP_OpenDetailPop(baseData, dungeonData);
		}
	}

	private void CallBack_RefreshBaseInfo(GameData_DungeonGeneral dungeonData, int extraCount, int allAcNum, int nowIndex)
	{
		if (dungeonData != null && dungeonData.type <= 5)
		{
			GLMisc.SetActive(uiObj_normalBg, in_enable: true);
			GLMisc.SetActive(uiObj_normalContent, in_enable: true);
			RefreshTextureBg(dungeonData);
		}
	}

	private void RefreshTextureBg(GameData_DungeonGeneral dungeonData)
	{
		int num = ((dungeonData.type > _NUMBER_DUNGEON_TYPE) ? _NUMBER_DUNGEON_TYPE : dungeonData.type);
		for (int i = 0; i < arrObj_texBg.Length; i++)
		{
			GLMisc.SetActive(arrObj_texBg[i], i == num - 1);
		}
		if (num == 4)
		{
			int careerDungeonType = DataMisc.GetCareerDungeonType(dungeonData.ID);
			GLMisc.SetUITexture(texture_careerBg, GLMisc.LoadUITexture("CareerDungeonBg" + careerDungeonType, "CareerDungeon"));
			GLMisc.SetActive(uiObj_careerDungeon, in_enable: true);
			GLMisc.SetUI2DSprite_Trait(sprite_career, careerDungeonType);
			PlayAnim("UI_DailyDungeonEntrance_Open", 1);
		}
		else
		{
			GLMisc.SetActive(uiObj_careerDungeon, in_enable: false);
		}
	}

	private void CallBack_RefreshExtraDrop(bool isExtra)
	{
		GLMisc.SetActive(uiObj_extraDrop, isExtra);
		UICtrlDailyDungeonEntrance.UpdateScorllViewSize(isExtra);
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
	}

	public void InitDatas()
	{
		_ctrlDailyDungeon.RP_InitChildData();
	}
}
