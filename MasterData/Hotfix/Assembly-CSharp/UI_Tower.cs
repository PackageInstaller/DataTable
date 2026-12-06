using System;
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

public class UI_Tower : UIBase
{
	private static readonly Color COLOR_GREY = GLMisc.Color(178, 178, 178);

	[Header("货币")]
	public UILabel label_coinNum;

	public UI2DSprite sprite_coin;

	[Header("主干线")]
	public Transform[] trans_major;

	public UILabel label_majorProgress;

	public Transform trans_subTrain;

	public Transform trans_subTrain2;

	[Header("火通道")]
	public Transform trans_fireLock;

	public UITexture sprite_fireLetter;

	public UILabel label_fireLetter;

	public Transform trans_fireProgress;

	public UILabel label_fireProgress;

	[Header("冰通道")]
	public Transform trans_iceLock;

	public UITexture sprite_iceLetter;

	public UILabel label_iceLetter;

	public Transform trans_iceProgress;

	public UILabel label_iceProgress;

	[Header("电通道")]
	public Transform trans_lightLock;

	public UITexture sprite_lightLetter;

	public UILabel label_lightLetter;

	public Transform trans_lightProgress;

	public UILabel label_lightProgress;

	[Header("风通道")]
	public Transform trans_windLock;

	public UITexture sprite_windLetter;

	public UILabel label_windLetter;

	public Transform trans_windProgress;

	public UILabel label_windProgress;

	[Header("切换按钮")]
	public UILabel label_switchBtn;

	[Header("红点")]
	public Transform trans_activityRed;

	private Ctrl_Tower _ctrlTower;

	private bool isMajor = true;

	private Action _enterAction;

	public override void Init()
	{
		base.Init();
		_ctrlTower = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tower>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Tower_Open_Train>(CallBack_OpenTrain);
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(CallBack_updateCoin);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Activity_RewardGet>(RefreshActivityRed);
		RefreshTrainMajor();
		RefreshTrainFire();
		RefreshTrainIce();
		RefreshTrainLight();
		RefreshTrainWind();
		UpdateCoin();
		isMajor = _ctrlTower.GetTrainType() == TowerTrainType.Major;
		SwitchPanel();
		RefreshSwitchBtn();
		RefreshActivityRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tower_Open_Train>(CallBack_OpenTrain);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(CallBack_updateCoin);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Activity_RewardGet>(RefreshActivityRed);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_FunctionNameText65", PrefabName);
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		if (isMajor)
		{
			PlayAnim("UI_Tower_Main_Enter", 1);
		}
		else
		{
			PlayAnim("UI_Tower_Secondary_Enter", 2);
		}
	}

	public void CallBack_OpenTrain(int trainType)
	{
		switch ((TowerTrainType)trainType)
		{
		case TowerTrainType.Wind:
			if (isMajor)
			{
				CB_ClickSwitchBtn();
			}
			CallBack_ClickTrainWind();
			break;
		case TowerTrainType.Ice:
			if (isMajor)
			{
				CB_ClickSwitchBtn();
			}
			CallBack_ClickTrainIce();
			break;
		case TowerTrainType.Fire:
			if (isMajor)
			{
				CB_ClickSwitchBtn();
			}
			CallBack_ClickTrainFire();
			break;
		case TowerTrainType.Light:
			if (isMajor)
			{
				CB_ClickSwitchBtn();
			}
			CallBack_ClickTrainLight();
			break;
		default:
			if (!isMajor)
			{
				CB_ClickSwitchBtn();
			}
			CallBack_ClickTrainMajor();
			break;
		}
	}

	private void SwitchPanel()
	{
		if (isMajor)
		{
			GLMisc.SetActive(trans_major, in_enable: true);
			GLMisc.SetActive(trans_subTrain, in_enable: false);
			GLMisc.SetActive(trans_subTrain2, in_enable: false);
			PlayAnim("UI_Tower_Main_Enter", 1);
			return;
		}
		GLMisc.SetActive(trans_major, in_enable: false);
		GLMisc.SetActive(trans_subTrain, in_enable: true);
		GLMisc.SetActive(trans_subTrain2, in_enable: true);
		RefreshTrainFire();
		RefreshTrainIce();
		RefreshTrainLight();
		RefreshTrainWind();
		PlayAnim("UI_Tower_Secondary_Enter", 2);
	}

	private void RefreshTrainMajor()
	{
		int towerProgress = _ctrlTower.GetTowerProgress(TowerTrainType.Major);
		GLMisc.SetText(label_majorProgress, (towerProgress == 0) ? "---" : towerProgress.ToString());
	}

	private void RefreshTrainFire()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Fire))
		{
			GLMisc.SetActive(trans_fireProgress, in_enable: true);
			GLMisc.SetActive(trans_fireLock, in_enable: false);
			label_fireLetter.color = Color.white;
			sprite_fireLetter.color = Color.white;
			int towerProgress = _ctrlTower.GetTowerProgress(TowerTrainType.Fire);
			GLMisc.SetText(label_fireProgress, (towerProgress == 0) ? "---" : towerProgress.ToString());
		}
		else
		{
			GLMisc.SetActive(trans_fireProgress, in_enable: false);
			GLMisc.SetActive(trans_fireLock, in_enable: true);
			label_fireLetter.color = COLOR_GREY;
			sprite_fireLetter.color = COLOR_GREY;
		}
	}

	private void RefreshTrainIce()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Ice))
		{
			GLMisc.SetActive(trans_iceProgress, in_enable: true);
			GLMisc.SetActive(trans_iceLock, in_enable: false);
			label_iceLetter.color = Color.white;
			sprite_iceLetter.color = Color.white;
			int towerProgress = _ctrlTower.GetTowerProgress(TowerTrainType.Ice);
			GLMisc.SetText(label_iceProgress, (towerProgress == 0) ? "---" : towerProgress.ToString());
		}
		else
		{
			GLMisc.SetActive(trans_iceProgress, in_enable: false);
			GLMisc.SetActive(trans_iceLock, in_enable: true);
			label_iceLetter.color = COLOR_GREY;
			sprite_iceLetter.color = COLOR_GREY;
		}
	}

	private void RefreshTrainLight()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Light))
		{
			GLMisc.SetActive(trans_lightProgress, in_enable: true);
			GLMisc.SetActive(trans_lightLock, in_enable: false);
			label_lightLetter.color = Color.white;
			sprite_lightLetter.color = Color.white;
			int towerProgress = _ctrlTower.GetTowerProgress(TowerTrainType.Light);
			GLMisc.SetText(label_lightProgress, (towerProgress == 0) ? "---" : towerProgress.ToString());
		}
		else
		{
			GLMisc.SetActive(trans_lightProgress, in_enable: false);
			GLMisc.SetActive(trans_lightLock, in_enable: true);
			label_lightLetter.color = COLOR_GREY;
			sprite_lightLetter.color = COLOR_GREY;
		}
	}

	private void RefreshTrainWind()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Wind))
		{
			GLMisc.SetActive(trans_windProgress, in_enable: true);
			GLMisc.SetActive(trans_windLock, in_enable: false);
			label_windLetter.color = Color.white;
			sprite_windLetter.color = Color.white;
			int towerProgress = _ctrlTower.GetTowerProgress(TowerTrainType.Wind);
			GLMisc.SetText(label_windProgress, (towerProgress == 0) ? "---" : towerProgress.ToString());
		}
		else
		{
			GLMisc.SetActive(trans_windProgress, in_enable: false);
			GLMisc.SetActive(trans_windLock, in_enable: true);
			label_windLetter.color = COLOR_GREY;
			sprite_windLetter.color = COLOR_GREY;
		}
	}

	private void RefreshTrainOpenDate(TowerTrainType type, UILabel label, bool isOpen)
	{
		if (isOpen)
		{
			GLMisc.SetText(label, Localization.Get("CS_AutoExportText207"), CommonColor.C_D0FF95);
			return;
		}
		if (!_ctrlTower.IsTowerFloorOpen(type, 0))
		{
			GLMisc.SetText(label, Localization.Get("CS_AutoExportText208"), Color.white);
			return;
		}
		string openDateStr = GetOpenDateStr(type);
		GLMisc.SetText(label, openDateStr, Color.white);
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
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_coin, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
			GLMisc.SetText(label_coinNum, itemNumber.ToString());
		}
	}

	public void CallBack_ClickTrainMajor()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Major))
		{
			PlayAnim("UI_Tower_Main_Exit", 1);
			_enterAction = () =>
			{
				_ctrlTower.SetTrainType(TowerTrainType.Major);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Train });
			};
		}
		else
		{
			CommonUI.ShowFloatText(GetNoOpenTips(TowerTrainType.Major));
		}
	}

	public void CallBack_ClickTrainFire()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Fire))
		{
			PlayAnim("UI_Tower_Secondary_Exit", 2);
			_enterAction = () =>
			{
				_ctrlTower.SetTrainType(TowerTrainType.Fire);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Train });
			};
		}
		else
		{
			CommonUI.ShowFloatText(GetNoOpenTips(TowerTrainType.Fire));
		}
	}

	public void CallBack_ClickTrainIce()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Ice))
		{
			PlayAnim("UI_Tower_Secondary_Exit", 2);
			_enterAction = () =>
			{
				_ctrlTower.SetTrainType(TowerTrainType.Ice);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Train });
			};
		}
		else
		{
			CommonUI.ShowFloatText(GetNoOpenTips(TowerTrainType.Ice));
		}
	}

	public void CallBack_ClickTrainLight()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Light))
		{
			PlayAnim("UI_Tower_Secondary_Exit", 2);
			_enterAction = () =>
			{
				_ctrlTower.SetTrainType(TowerTrainType.Light);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Train });
			};
		}
		else
		{
			CommonUI.ShowFloatText(GetNoOpenTips(TowerTrainType.Light));
		}
	}

	public void CallBack_ClickTrainWind()
	{
		if (_ctrlTower.IsTowerTrainOpen(TowerTrainType.Wind))
		{
			PlayAnim("UI_Tower_Secondary_Exit", 2);
			_enterAction = () =>
			{
				_ctrlTower.SetTrainType(TowerTrainType.Wind);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Train });
			};
		}
		else
		{
			CommonUI.ShowFloatText(GetNoOpenTips(TowerTrainType.Wind));
		}
	}

	public void CB_ClickSwitchBtn()
	{
		isMajor = !isMajor;
		SwitchPanel();
		RefreshSwitchBtn();
	}

	private void RefreshSwitchBtn()
	{
		if (isMajor)
		{
			GLMisc.SetText(label_switchBtn, GLMisc.StringText("CS_AutoExportText_1023"));
		}
		else
		{
			GLMisc.SetText(label_switchBtn, GLMisc.StringText("CS_AutoExportText_1024"));
		}
	}

	private void RefreshActivityRed()
	{
		bool active = Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.Tower);
		GLMisc.SetRedPoint(trans_activityRed, active, 55, 55);
	}

	public void CallBack_MainExit()
	{
		_enterAction?.Invoke();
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

	private string GetNoOpenTips(TowerTrainType type)
	{
		if (!_ctrlTower.IsTowerFloorOpen(type, 0))
		{
			return Localization.Get("CS_AutoExportText208");
		}
		return GetOpenDateStr(type);
	}

	private string GetOpenDateStr(TowerTrainType type)
	{
		string text = string.Empty;
		GameData_Tower data = Singleton<DataHub>.Get().GetData<GameData_Tower>((int)type);
		if (data == null || string.IsNullOrEmpty(data.Week))
		{
			return text;
		}
		List<int> list = data.Week.ParseIntFromStr_noCache();
		for (int i = 0; i < list.Count; i++)
		{
			text += list.get_Item(i);
			if (i != list.Count - 1)
			{
				text += "/";
			}
		}
		return GLMisc.StringText("UI_TowerText5", text);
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
