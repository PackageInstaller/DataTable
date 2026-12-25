using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class LevelUITask(string p1) : UITask(p1)
{
	private LevelUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LevelSelectUIPrefab",
			m_layerResPath = ConstDefine.m_levelSelectUIResPath,
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LevelSelectUIPrefab",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LevelUIController"),
			m_ctrlName = "LevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		Singleton<HappeningManager>.Instance.Happening.Clear();
		return base.OnStart(p1, p2);
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		bool flag = uIIntentCustom.TryGetParam("ShowLevelId", out var p);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (flag && (int)p != 0)
			{
				int p2 = (int)p;
				m_mainCtrl.ShowSelectByLevelId(p2);
				UIProcess p3 = m_mainCtrl.CreatePrepareUIProcess(p1: false);
				PlayUIProcess(p3);
			}
			else
			{
				m_mainCtrl.ShowTypeUI();
				UIProcess p4 = m_mainCtrl.CreatePrepareUIProcess();
				PlayUIProcess(p4);
			}
		}
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as LevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_selectBackButton", OnBackSelectButttonClick);
			m_mainCtrl.SetButtonClickListener("m_levelItem0", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(1);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem1", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(2);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem2", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(3);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem3", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(4);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem4", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(5);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem5", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(6);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem6", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(7);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem7", (UIControllerBase p1) =>
			{
				OnLevelTypeItem(8);
			});
			RegisterEvent();
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	public static LevelUITask StartLevelUITask(int p1 = 0)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LevelUITask).Name);
		uIIntentCustom.SetParam("ShowLevelId", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LevelUITask;
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Stop();
	}

	private void OnBackSelectButttonClick(UIControllerBase p1)
	{
		m_mainCtrl.ShowTypeUI();
		UIProcess p2 = m_mainCtrl.CreatePrepareUIProcess();
		PlayUIProcess(p2);
	}

	private void OnLevelTypeItem(int p1)
	{
		ConfigDataBattleLevelGroupInfo configDataBattleLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleLevelGroupInfo(p1);
		Dictionary<int, ConfigDataBattleLevelGroupInfo> allConfigDataBattleLevelGroupInfo = ConfigDataLoader.Instance.GetAllConfigDataBattleLevelGroupInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataBattleLevelGroupInfo> item in allConfigDataBattleLevelGroupInfo)
		{
			num++;
			if (num == p1)
			{
				configDataBattleLevelGroupInfo = item.Value;
				break;
			}
		}
		if (configDataBattleLevelGroupInfo != null)
		{
			m_mainCtrl.ShowSelectList(configDataBattleLevelGroupInfo.GroupType);
			UIProcess p2 = m_mainCtrl.CreatePrepareUIProcess(p1: false);
			PlayUIProcess(p2);
		}
	}

	private void SelectBattleLevel(ConfigDataBattleLevelInfo p1)
	{
		LevelDesUITask.StartTask(p1, null);
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024Wob<ConfigDataBattleLevelInfo>(EventID.LevelUI_OnItemClick, SelectBattleLevel);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024zob<ConfigDataBattleLevelInfo>(EventID.LevelUI_OnItemClick, SelectBattleLevel);
	}
}
