using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class FlopGameMissionUITask(string p1) : UITask(typeof(FlopGameMissionUITask).Name)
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

	public static bool StartUITask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(FlopGameMissionUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is FlopGameMissionUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameMissionUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameMissionUITask] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameMissionUITask] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameMissionUITask] {p1}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1, p2: true);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitData(p1, p2: false);
		HandleUIAudio();
		return base.OnResume(p1, p2);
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
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWaitEvent);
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
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWaitEvent);
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.EventOnWeekRefreshNtf -= OnWeekRefreshNtf;
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshViews();
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnDarkTabBarClicked(FlopGameMissionTabBarGroup p1)
	{
		FlopGameMissionTab tab = p1.Tab;
		Log("TabBar Switch to " + tab);
		m_currTab = tab;
		RefreshViews();
	}

	public void OnMissionCompletedConfirmResp(int p1, int p2)
	{
		Log($"OnMissionCompletedConfirm: {p1}, {p2}");
		RefreshViews();
	}

	public void OnMissionCompleteWaitEvent(ILBGamePlayerProcessingMissionBase p1)
	{
		Log("OnMissionCompleteWaitEvent " + p1._0024Hje());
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
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWaitEvent);
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWaitEvent);
	}

	public void InitData(UIIntent p1, bool p2)
	{
		if (p2)
		{
			m_currTab = FlopGameMissionTab.WeeklyMissionTab;
			Log("InitData " + m_currTab);
		}
	}

	public void Quit()
	{
		UIProcess p = m_uiCtrl.CreateUIProcess(p1: false);
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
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
