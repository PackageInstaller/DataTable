using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MidAutumnActivityEntryUITask_OB33(string _1) : UITask(typeof(MidAutumnActivityEntryUITask_OB33).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MidAutumnActivityEntryUILayer_OB33",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/Mid2023AutumnMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MidAutumnActivityEntryUILayer_OB33",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MidAutumnActivityEntryUICtrl_OB33"),
			m_ctrlName = "MidAutumnActivityEntryUICtrl_OB33"
		}
	};

	public MidAutumnActivityEntryUICtrl_OB33 m_uiCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartUITask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(MidAutumnActivityEntryUITask_OB33).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is MidAutumnActivityEntryUITask_OB33))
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
			Debug.Log($"[MidAutumnActivityEntryUITask_OB33] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[MidAutumnActivityEntryUITask_OB33] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[MidAutumnActivityEntryUITask_OB33] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[MidAutumnActivityEntryUITask_OB33] {_1}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: true);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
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
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
		m_uiCtrl = m_uiCtrlArray[0] as MidAutumnActivityEntryUICtrl_OB33;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetBelongTask(this);
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseBtnClick);
			m_uiCtrl.SetButtonClickListener("m_btnOpenLevelPanel", OnOpenLevelPanelClick);
			m_uiCtrl.EventOnFuncItemClicked += OnFuncItemClicked;
		}
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.EventOnFuncItemClicked -= OnFuncItemClicked;
		}
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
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

	public void OnFuncItemClicked(GameFunctionType _1)
	{
		if (!MidAutumnActivityUtils.CanActivityGameFunOpen(_1, _1: true))
		{
			return;
		}
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_ExchangeStore:
			OpenExchangeStore();
			return;
		case GameFunctionType.GameFunctionType_WebActivityJump:
			MidAutumnActivityUtils.OpenWebActivity(MidAutumnActivityVersion.OB33);
			return;
		}
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		if (WindowJump.JumpTo(_1, windowJumpIntent, true) && _1 != GameFunctionType.GameFunctionType_WebActivityJump)
		{
			Pause();
		}
	}

	public void OpenExchangeStore()
	{
		int activityId = MidAutumnActivityUtils.GetActivityId();
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(activityId);
		if (!recycleStoreInstanceId.HasValue)
		{
			LogError("OpenExchangeStore: storeId is null! activityId " + activityId);
		}
		else
		{
			ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, m_currIntent);
		}
	}

	public void OnOpenLevelPanelClick(UIControllerBase _1)
	{
		int activityId = MidAutumnActivityUtils.GetActivityId();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(activityId);
		if (activityInfo == null)
		{
			LogError("OpenLevelPanel: activity is null!");
			return;
		}
		OperationalActivityType operationalActivityType = activityInfo._0024qIe();
		if (operationalActivityType != OperationalActivityType.OperationalActivityType_UnrealSea)
		{
			LogError("OpenLevelPanel: activity type isn't UnrealSea! " + operationalActivityType);
			return;
		}
		int num = 0;
		UnRealSeaUITask_ZhongQiuOB33.StartUITask(m_currIntent, activityId, num, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(UnRealSeaUITask_ZhongQiuOB33));
		});
	}

	public void OnDailyRefreshNtf()
	{
		if (State == TaskState.Running)
		{
			Log("OnDailyRefreshNtf");
			RefreshViews();
		}
	}

	protected override void OnReconnectInitEnd()
	{
		Log("OnReconnect");
		base.OnReconnectInitEnd();
	}

	public void InitData(UIIntent _1, bool _1)
	{
	}

	public void Quit()
	{
		Stop();
		ReturnPrevUITask();
	}

	public void RefreshViews()
	{
		int activityId = MidAutumnActivityUtils.GetActivityId();
		m_uiCtrl.RefreshFuncItemCtrls();
		RefreshBookState(activityId);
		MidAutumnActivityUtils.UpdateRedPoint(MidAutumnActivityVersion.OB33);
	}

	public void RefreshBookState(int _1)
	{
		List<ConfigDataUnrealSeaInfo> unrealSeaConfigs = MidAutumnActivityUtils.GetUnrealSeaConfigs(MidAutumnActivityUtils.GetSettingConfig(_1));
		int num = -1;
		for (int i = 0; i < unrealSeaConfigs.Count; i++)
		{
			int iD = unrealSeaConfigs.get_Item(i).ID;
			if (m_playerContext.GamePlayer._0024OzD(iD))
			{
				num = iD;
			}
		}
		m_uiCtrl.RefreshBookState(num);
	}

	protected void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanShenPiano");
	}
}
