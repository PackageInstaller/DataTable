using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_Train : UIBase
{
	private static readonly string TRACK_BG_PATH = "track_";

	private static readonly string STATION_PATH = "station_";

	private static readonly string TITLE_PATH = "title_";

	private static readonly string TRIM_PATH = "trim_";

	[Header("额外奖励")]
	public GameObject uiObj_trim;

	public GameObject uiObj_ExtraReward;

	public UILabel lable_extraReward;

	public UIGrid grid_extraReward;

	[Header("货币")]
	public UI2DSprite sprite_coin;

	public UILabel label_coin;

	[Header("主界面")]
	public Transform trans_center;

	public UILabel label_station;

	public UILabel label_floor;

	public UILabel label_level;

	public UIGrid grid_reward;

	public Transform[] trans_trackList = new Transform[5];

	[Header("终点")]
	public Transform trans_end;

	[Header("动态图片")]
	public UI2DSprite sprite_title;

	public UI2DSprite sprite_station;

	public UI2DSprite[] sprites_trim = new UI2DSprite[4];

	public UITexture texture_Bg;

	public Transform[] transforms_track = new Transform[5];

	[Header("红点")]
	public Transform trans_activityRed;

	private Ctrl_Tower _ctrlTower;

	public override void Init()
	{
		base.Init();
		_ctrlTower = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tower>();
		UpdateCoin();
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(CallBack_updateCoin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tower_Train_InitPanel>(CallBack_InitPanel);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Activity_RewardGet>(RefreshActivityRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tower_Train_RefreshExtraReward>(CallBack_RefreshExtraReward);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(CallBack_updateCoin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tower_Train_InitPanel>(CallBack_InitPanel);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Activity_RewardGet>(RefreshActivityRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tower_Train_RefreshExtraReward>(CallBack_RefreshExtraReward);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlTower.InitTrainData();
		RefreshActivityRed();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(_ctrlTower.GetTrainTitle(_ctrlTower.GetTrainType()), PrefabName);
	}

	private void CallBack_InitPanel(TowerTrainType trainType, int floor, GameData_TowerFloor floorData)
	{
		SetTrainTextureAndSprite(trainType);
		if (floorData == null)
		{
			GLMisc.SetActive(trans_center, in_enable: false);
			GLMisc.SetActive(trans_end, in_enable: true);
			return;
		}
		GLMisc.SetActive(trans_center, in_enable: true);
		GLMisc.SetActive(trans_end, in_enable: false);
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(floorData.ID);
		if (data != null)
		{
			GLMisc.SetText(label_level, GLMisc.StringText("UI_TowerText3", data.GetRecommendPlayerLevel.ToString()));
		}
		GLMisc.SetText(label_station, (floor + 1).ToString());
		GLMisc.SetText(label_floor, GLMisc.StringText(GetTrainMainDesc(trainType), (floor + 1).ToString()));
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(floorData.FirstRewardShow);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data2 == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform);
			if (uIComponent != null)
			{
				uIComponent.RefreshData(data2, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data2);
				});
			}
		}
		grid_reward.Reposition();
	}

	private void CallBack_RefreshExtraReward(GameData_TowerFloor floorData)
	{
		if (floorData != null)
		{
			GLMisc.SetActive(uiObj_ExtraReward, in_enable: true);
			GLMisc.SetActive(uiObj_trim, in_enable: false);
			VecInt2 towerInfoOfDungeon = DataMisc.GetTowerInfoOfDungeon(floorData.ID);
			GLMisc.SetText(lable_extraReward, GLMisc.StringText("UI_TowerText1", towerInfoOfDungeon.x.ToString()));
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(floorData.FirstRewardShow);
			GLMisc.ReleaseChildItems(grid_extraReward.transform);
			for (int i = 0; i < list.Count; i++)
			{
				int x = list.get_Item(i).x;
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				if (data == null)
				{
					continue;
				}
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_extraReward.transform);
				if (uIComponent != null)
				{
					uIComponent.RefreshData(data, list.get_Item(i).y, () =>
					{
						CommonUI.ShowCommonItemTips(data);
					});
				}
			}
			grid_extraReward.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_ExtraReward, in_enable: false);
			GLMisc.SetActive(uiObj_trim, in_enable: true);
		}
	}

	private void RefreshActivityRed()
	{
		bool active = Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.Tower);
		GLMisc.SetRedPoint(trans_activityRed, active, 55, 55);
	}

	private void CallBack_updateCoin(int coinId)
	{
		if (coinId == 601)
		{
			UpdateCoin();
		}
	}

	private void UpdateCoin()
	{
		int num = 601;
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num);
		GLMisc.SetText(label_coin, itemNumber.ToString());
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_coin, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
		}
	}

	public void CB_ClickEnter()
	{
		_ctrlTower.RP_EnterDungeon();
	}

	private void SetTrainTextureAndSprite(TowerTrainType trainType)
	{
		GLMisc.SetUI2DSprite(sprite_title, MonoSingleton<UIAtlasMgr>.Get().Tower.GetSprite(TITLE_PATH + trainType));
		GLMisc.SetUI2DSprite(sprite_station, MonoSingleton<UIAtlasMgr>.Get().Tower.GetSprite(STATION_PATH + trainType));
		for (int i = 0; i < 4; i++)
		{
			GLMisc.SetUI2DSprite(sprites_trim[i], MonoSingleton<UIAtlasMgr>.Get().Tower.GetSprite(TRIM_PATH + trainType));
		}
		GLMisc.SetUITexture(texture_Bg, GLMisc.LoadUITexture(TRACK_BG_PATH + trainType, "Tower"));
		for (int j = 0; j < transforms_track.Length; j++)
		{
			GLMisc.SetActive(transforms_track[j], trainType == (TowerTrainType)(j + 1));
		}
	}

	private string GetTrainMainDesc(TowerTrainType trainType)
	{
		return trainType switch
		{
			TowerTrainType.Major => "UI_TowerText8", 
			TowerTrainType.Fire => "UI_TowerText9", 
			TowerTrainType.Ice => "UI_TowerText10", 
			TowerTrainType.Light => "UI_TowerText11", 
			TowerTrainType.Wind => "UI_TowerText12", 
			_ => string.Empty, 
		};
	}

	public void CallBack_ClickShop()
	{
		HelperGotoUI.Go(3 + ";2;1");
	}

	public void CallBack_ClickRank()
	{
		bool flag = false;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Activity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).subType == 2 && MonoSingleton<UIControllerMgr>.Valid() && MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>() != null && MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivityOpen(dataList.get_Item(i).ID))
			{
				flag = true;
			}
		}
		if (flag)
		{
			HelperGotoUI.Go(31 + ";" + 2);
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Name_FloatText.TowerTextActivityTaskNone,
			null
		});
	}

	public void CB_ClickExit()
	{
		PlayAnim("UI_Train_Exit", 1);
	}

	public void CallBack_TrainExit()
	{
		CB_BottomBack();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
