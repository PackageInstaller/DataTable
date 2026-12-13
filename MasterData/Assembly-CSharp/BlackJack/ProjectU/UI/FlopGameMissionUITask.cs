using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class FlopGameMissionUITask(string _1) : UITask(typeof(FlopGameMissionUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameMissionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsMissionPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameMissionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameMissionUICtrl"),
			m_ctrlName = "FlopGameMissionUICtrl"
		}
	};

	public FlopGameMissionUICtrl m_uiCtrl;

	public FlopGameMissionTab m_currTab;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartUITask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(FlopGameMissionUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FlopGameMissionUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[FlopGameMissionUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameMissionUITask] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FlopGameMissionUITask] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FlopGameMissionUITask] {_1}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: true);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: false);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as FlopGameMissionUICtrl;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseBtnClick);
			m_uiCtrl.SetButtonClickListener("m_btnBlackBG", OnCloseBtnClick);
			m_uiCtrl.EventOnDarkTabBarClicked += OnDarkTabBarClicked;
			m_uiCtrl.EventOnMissionCompletedConfirmResp += OnMissionCompletedConfirmResp;
		}
		m_playerContext.GamePlayer._0024uJd(OnMissionCompleteWaitEvent);
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		m_playerContext.EventOnWeekRefreshNtf += OnWeekRefreshNtf;
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.EventOnDarkTabBarClicked -= OnDarkTabBarClicked;
			m_uiCtrl.EventOnMissionCompletedConfirmResp -= OnMissionCompletedConfirmResp;
		}
		m_playerContext.GamePlayer._0024UJd(OnMissionCompleteWaitEvent);
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.EventOnWeekRefreshNtf -= OnWeekRefreshNtf;
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnDarkTabBarClicked(FlopGameMissionTabBarGroup _1)
	{
		FlopGameMissionTab tab = _1.Tab;
		Log("TabBar Switch to " + tab);
		m_currTab = tab;
		RefreshViews();
	}

	public void OnMissionCompletedConfirmResp(int _1, int _1)
	{
		Log($"OnMissionCompletedConfirm: {_1}, {_1}");
		RefreshViews();
	}

	public void OnMissionCompleteWaitEvent(ILBGamePlayerProcessingMissionBase _1)
	{
		Log("OnMissionCompleteWaitEvent " + _1._0024GBe());
		if (State == TaskState.Running)
		{
			RefreshViews();
		}
	}

	public void OnDailyRefreshNtf()
	{
		Log("OnDailyRefreshNtf");
	}

	public void OnWeekRefreshNtf()
	{
		Log("OnWeekRefreshNtf");
		if (State == TaskState.Running)
		{
			RefreshViews();
		}
	}

	protected override void OnReconnectInitEnd()
	{
		Log("OnReconnect");
		base.OnReconnectInitEnd();
		m_playerContext.GamePlayer._0024UJd(OnMissionCompleteWaitEvent);
		m_playerContext.GamePlayer._0024uJd(OnMissionCompleteWaitEvent);
	}

	public void InitData(UIIntent _1, bool _1)
	{
		if (_1)
		{
			m_currTab = FlopGameMissionTab.WeeklyMissionTab;
			Log("InitData " + m_currTab);
		}
	}

	public void Quit()
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshViews()
	{
		if (m_currTab == FlopGameMissionTab.WeeklyMissionTab && (bool)m_uiCtrl)
		{
			m_uiCtrl.ShowAsWeeklyMissionTab();
		}
		FlopGameUtils.UpdateMissionEntryRedPoint();
	}

	private void HandleUIAudio()
	{
	}
}
