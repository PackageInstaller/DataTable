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

public class FeiHuaLingUITask(string p1) : UITask(typeof(FeiHuaLingUITask).Name)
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

	public static bool StartUITask(FeiHuaLingUIParam p1, Action p2 = null)
	{
		string name = typeof(FeiHuaLingUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, p2) is FeiHuaLingUITask))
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
			Debug.Log($"[FeiHuaLingUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FeiHuaLingUITask] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FeiHuaLingUITask] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FeiHuaLingUITask] {p1}");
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
		m_uiCtrl = m_uiCtrlArray[0] as FeiHuaLingUICtrl;
		m_uiCtrl.SetButtonClickListener("m_btnBack", OnCloseBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnAnswer", OnAnswerBtnClick);
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWaitEvent);
	}

	protected override void ClearAllContextAndRes()
	{
		m_feiHuaLingCfgs.Clear();
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWaitEvent);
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

	private void OnDailyRefreshNtf()
	{
		Log("OnDailyRefreshNtf");
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf)
		{
			RefreshViews();
		}
	}

	public void OnMissionCompleteWaitEvent(ILBGamePlayerProcessingMissionBase p1)
	{
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf && p1 != null)
		{
			ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Activity || configDataMissionInfo.MissionType == MissionType.MissionType_QuShuiLiuShang || configDataMissionInfo.MissionType == MissionType.MissionType_ActivityDaily))
			{
				Log("OnMissionCompleteWaitEvent " + configDataMissionInfo.ID);
				RefreshViews();
			}
		}
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnAnswerBtnClick(UIControllerBase p1)
	{
		Log("Click AnswerBtn");
		if (m_firstShowCfg == null)
		{
			return;
		}
		int missionId = m_firstShowCfg.MissionId;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024oyD(missionId);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			return;
		}
		if (!iLBGamePlayerProcessingMissionBase._0024ije())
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
		if (m_playerContext.GamePlayer._0024pYD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), action, null);
		}
		else
		{
			action();
		}
	}

	public void OnMissionCompletedConfirmAck(Task p1)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
			else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p2);
				ShowRewardUITask.StartUITask(p2);
			}
			QuShuiLiuShangUIHelper.TryShowGetLiuShangRewardHint(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje(), m_uiParam.QuShuiLiuShangActivityId);
			RefreshViews();
			Singleton<EventManager>.Instance._0024bOb(EventID.QuShuiLiuShang_RefreshEntries);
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
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWaitEvent);
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWaitEvent);
	}

	public void InitData(UIIntent p1, bool p2)
	{
		m_uiParam = (p1 as UIIntentCustom).GetClassParam<FeiHuaLingUIParam>("data");
		m_activity = m_playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_FeiHuaLing) as LBFeiHuaLingOperationalActivity;
		if (m_activity != null)
		{
			m_feiHuaLingCfgs.Clear();
			IEnumerable<ConfigDataFeiHuaLingInfo> showFeiHuaLingCfgs = FeiHuaLingUIHelper.GetShowFeiHuaLingCfgs(m_activity);
			m_feiHuaLingCfgs.AddRange(showFeiHuaLingCfgs);
		}
	}

	public ConfigDataFeiHuaLingInfo FindFirstShowFeiHuaLingByMission(List<ConfigDataFeiHuaLingInfo> p1, int p2)
	{
		if (p1.IsNullOrEmpty())
		{
			return null;
		}
		ConfigDataFeiHuaLingInfo result = null;
		for (int i = 0; i < p1.Count; i++)
		{
			ConfigDataFeiHuaLingInfo configDataFeiHuaLingInfo = p1.get_Item(i);
			if (configDataFeiHuaLingInfo.OpenDay > p2)
			{
				break;
			}
			int missionId = configDataFeiHuaLingInfo.MissionId;
			if (!m_playerContext.GamePlayer._0024tyD(missionId))
			{
				return configDataFeiHuaLingInfo;
			}
			result = configDataFeiHuaLingInfo;
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024oyD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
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
			bool p = m_firstShowCfg != null && m_feiHuaLingCfgs.Count > 0 && m_feiHuaLingCfgs.get_Item(m_feiHuaLingCfgs.Count - 1).ID == m_firstShowCfg.ID;
			m_uiCtrl.RefreshMissionInfo(m_firstShowCfg, p);
		}
	}

	public void RefreshCards(int p1)
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.RefreshCards(m_feiHuaLingCfgs, p1);
		}
	}

	public void RefreshActivityTime()
	{
		if ((bool)m_uiCtrl && m_activity != null)
		{
			DateTime p = m_activity._0024Gke();
			DateTime p2 = m_activity._0024hke();
			m_uiCtrl.SetTimeText(p, p2);
		}
	}

	private void HandleUIAudio()
	{
	}
}
