using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FeiHuaLingUITask(string _1) : UITask(typeof(FeiHuaLingUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FeiHuaLingUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/QuShuiLiuShangPrefab_ABS/QuShuiBookUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FeiHuaLingUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FeiHuaLingUICtrl"),
			m_ctrlName = "FeiHuaLingUICtrl"
		}
	};

	public FeiHuaLingUICtrl m_uiCtrl;

	public FeiHuaLingUIParam m_uiParam;

	public LBFeiHuaLingOperationalActivity m_activity;

	public List<ConfigDataFeiHuaLingInfo> m_feiHuaLingCfgs = new List<ConfigDataFeiHuaLingInfo>();

	public ConfigDataFeiHuaLingInfo m_firstShowCfg;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartUITask(FeiHuaLingUIParam _1, Action _1 = null)
	{
		string name = typeof(FeiHuaLingUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is FeiHuaLingUITask))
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
			Debug.Log($"[FeiHuaLingUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FeiHuaLingUITask] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FeiHuaLingUITask] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FeiHuaLingUITask] {_1}");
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
		m_uiCtrl = m_uiCtrlArray[0] as FeiHuaLingUICtrl;
		m_uiCtrl.SetButtonClickListener("m_btnBack", OnCloseBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnAnswer", OnAnswerBtnClick);
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		m_playerContext.GamePlayer._0024uJd(OnMissionCompleteWaitEvent);
	}

	protected override void ClearAllContextAndRes()
	{
		m_feiHuaLingCfgs.Clear();
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.GamePlayer._0024UJd(OnMissionCompleteWaitEvent);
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

	private void OnDailyRefreshNtf()
	{
		Log("OnDailyRefreshNtf");
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf)
		{
			RefreshViews();
		}
	}

	public void OnMissionCompleteWaitEvent(ILBGamePlayerProcessingMissionBase _1)
	{
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf && _1 != null)
		{
			ConfigDataMissionInfo configDataMissionInfo = _1._0024FBe();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Activity || configDataMissionInfo.MissionType == MissionType.MissionType_QuShuiLiuShang || configDataMissionInfo.MissionType == MissionType.MissionType_ActivityDaily))
			{
				Log("OnMissionCompleteWaitEvent " + configDataMissionInfo.ID);
				RefreshViews();
			}
		}
	}

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnAnswerBtnClick(UIControllerBase _1)
	{
		Log("Click AnswerBtn");
		if (m_firstShowCfg == null)
		{
			return;
		}
		int missionId = m_firstShowCfg.MissionId;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(missionId);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			return;
		}
		if (!iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
			return;
		}
		Action action = () =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(missionId);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		};
		if (m_playerContext.GamePlayer._0024VsD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), action, null);
		}
		else
		{
			action();
		}
	}

	public void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (!missionCompletedConfirmReqNetTask.Rewards.IsNullOrEmpty())
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			else if (GameStaticVar.gamePlayer._0024VsD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024bSD(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe()), out var _2);
				ShowRewardUITask.StartUITask(_2);
			}
			QuShuiLiuShangUIHelper.TryShowGetLiuShangRewardHint(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe(), m_uiParam.QuShuiLiuShangActivityId);
			RefreshViews();
			Singleton<EventManager>.Instance._0024RNb(EventID.QuShuiLiuShang_RefreshEntries);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
		m_playerContext.GamePlayer._0024UJd(OnMissionCompleteWaitEvent);
		m_playerContext.GamePlayer._0024uJd(OnMissionCompleteWaitEvent);
	}

	public void InitData(UIIntent _1, bool _1)
	{
		m_uiParam = (_1 as UIIntentCustom).GetClassParam<FeiHuaLingUIParam>("data");
		m_activity = m_playerContext.GamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_FeiHuaLing) as LBFeiHuaLingOperationalActivity;
		if (m_activity != null)
		{
			m_feiHuaLingCfgs.Clear();
			IEnumerable<ConfigDataFeiHuaLingInfo> showFeiHuaLingCfgs = FeiHuaLingUIHelper.GetShowFeiHuaLingCfgs(m_activity);
			m_feiHuaLingCfgs.AddRange(showFeiHuaLingCfgs);
		}
	}

	public ConfigDataFeiHuaLingInfo FindFirstShowFeiHuaLingByMission(List<ConfigDataFeiHuaLingInfo> _1, int _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return null;
		}
		ConfigDataFeiHuaLingInfo result = null;
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataFeiHuaLingInfo configDataFeiHuaLingInfo = _1.get_Item(i);
			if (configDataFeiHuaLingInfo.OpenDay > _1)
			{
				break;
			}
			int missionId = configDataFeiHuaLingInfo.MissionId;
			if (!m_playerContext.GamePlayer._0024ZRD(missionId))
			{
				return configDataFeiHuaLingInfo;
			}
			result = configDataFeiHuaLingInfo;
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
			{
				return configDataFeiHuaLingInfo;
			}
		}
		return result;
	}

	public void Quit()
	{
		Stop();
		ReturnPrevUITask();
	}

	public void RefreshViews()
	{
		int feiHuaLingCurrDayNum = FeiHuaLingUIHelper.GetFeiHuaLingCurrDayNum(m_activity);
		m_firstShowCfg = FindFirstShowFeiHuaLingByMission(m_feiHuaLingCfgs, feiHuaLingCurrDayNum);
		RefreshMissionInfo();
		RefreshCards(feiHuaLingCurrDayNum);
		RefreshActivityTime();
	}

	public void RefreshMissionInfo()
	{
		if ((bool)m_uiCtrl)
		{
			bool flag = m_firstShowCfg != null && m_feiHuaLingCfgs.Count > 0 && m_feiHuaLingCfgs.get_Item(m_feiHuaLingCfgs.Count - 1).ID == m_firstShowCfg.ID;
			m_uiCtrl.RefreshMissionInfo(m_firstShowCfg, flag);
		}
	}

	public void RefreshCards(int _1)
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.RefreshCards(m_feiHuaLingCfgs, _1);
		}
	}

	public void RefreshActivityTime()
	{
		if ((bool)m_uiCtrl && m_activity != null)
		{
			DateTime dateTime = m_activity._0024FCe();
			DateTime dateTime2 = m_activity._0024gCe();
			m_uiCtrl.SetTimeText(dateTime, dateTime2);
		}
	}

	private void HandleUIAudio()
	{
	}
}
