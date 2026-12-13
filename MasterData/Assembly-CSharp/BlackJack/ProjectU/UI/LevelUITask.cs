using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class LevelUITask(string _1) : UITask(_1)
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Singleton<HappeningManager>.Instance.Happening.Clear();
		return base.OnStart(_1, _1);
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		bool flag = uIIntentCustom.TryGetParam("ShowLevelId", out var );
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (flag && (int) != 0)
			{
				int num = (int);
				m_mainCtrl.ShowSelectByLevelId(num);
				UIProcess uIProcess = m_mainCtrl.CreatePrepareUIProcess(_1: false);
				PlayUIProcess(uIProcess);
			}
			else
			{
				m_mainCtrl.ShowTypeUI();
				UIProcess uIProcess2 = m_mainCtrl.CreatePrepareUIProcess();
				PlayUIProcess(uIProcess2);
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
			m_mainCtrl.SetButtonClickListener("m_levelItem0", delegate
			{
				OnLevelTypeItem(1);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem1", delegate
			{
				OnLevelTypeItem(2);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem2", delegate
			{
				OnLevelTypeItem(3);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem3", delegate
			{
				OnLevelTypeItem(4);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem4", delegate
			{
				OnLevelTypeItem(5);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem5", delegate
			{
				OnLevelTypeItem(6);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem6", delegate
			{
				OnLevelTypeItem(7);
			});
			m_mainCtrl.SetButtonClickListener("m_levelItem7", delegate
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

	public static LevelUITask StartLevelUITask(int _1 = 0)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LevelUITask).Name);
		uIIntentCustom.SetParam("ShowLevelId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LevelUITask;
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Stop();
	}

	private void OnBackSelectButttonClick(UIControllerBase _1)
	{
		m_mainCtrl.ShowTypeUI();
		UIProcess uIProcess = m_mainCtrl.CreatePrepareUIProcess();
		PlayUIProcess(uIProcess);
	}

	private void OnLevelTypeItem(int _1)
	{
		ConfigDataBattleLevelGroupInfo configDataBattleLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleLevelGroupInfo(_1);
		Dictionary<int, ConfigDataBattleLevelGroupInfo> allConfigDataBattleLevelGroupInfo = ConfigDataLoader.Instance.GetAllConfigDataBattleLevelGroupInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataBattleLevelGroupInfo> item in allConfigDataBattleLevelGroupInfo)
		{
			num++;
			if (num == _1)
			{
				configDataBattleLevelGroupInfo = item.Value;
				break;
			}
		}
		if (configDataBattleLevelGroupInfo != null)
		{
			m_mainCtrl.ShowSelectList(configDataBattleLevelGroupInfo.GroupType);
			UIProcess uIProcess = m_mainCtrl.CreatePrepareUIProcess(_1: false);
			PlayUIProcess(uIProcess);
		}
	}

	private void SelectBattleLevel(ConfigDataBattleLevelInfo _1)
	{
		LevelDesUITask.StartTask(_1, null);
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024QNb<ConfigDataBattleLevelInfo>(EventID.LevelUI_OnItemClick, SelectBattleLevel);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024tNb<ConfigDataBattleLevelInfo>(EventID.LevelUI_OnItemClick, SelectBattleLevel);
	}
}
