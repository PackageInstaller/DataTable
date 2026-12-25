using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class QuShuiLiuShangUITask(string p1) : UITask(typeof(QuShuiLiuShangUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "QuShuiLiuShangUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/QuShuiLiuShangPrefab_ABS/QuShuiLiuShangMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "QuShuiLiuShangUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.QuShuiLiuShangUICtrl"),
			m_ctrlName = "QuShuiLiuShangUICtrl"
		}
	};

	public QuShuiLiuShangUICtrl m_uiCtrl;

	public ILBOperationalActivityBase m_activity;

	public ILBShareOperationalActivityBase m_shareActivity;

	public List<ConfigDataMissionInfo> m_quShuiLiuShangMissionCfgs = new List<ConfigDataMissionInfo>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static QuShuiLiuShangUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(QuShuiLiuShangUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		QuShuiLiuShangUITask obj = UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as QuShuiLiuShangUITask;
		if (obj == null)
		{
			Debug.LogError($"start {name} error!");
		}
		return obj;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[QuShuiLiuShangUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiLiuShangUITask] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[QuShuiLiuShangUITask] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[QuShuiLiuShangUITask] {p1}");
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
		m_uiCtrl = m_uiCtrlArray[0] as QuShuiLiuShangUICtrl;
		m_uiCtrl.SetButtonClickListener("m_btnInfo", OnInfoBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnBack", OnCloseBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnShare", OnShareBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnShareRemind", OnShareBtnClick);
		m_uiCtrl.EventOnCupViewClick += OnCupViewClicked;
		if ((bool)m_uiCtrl.m_entryViewFeiHuaLing)
		{
			m_uiCtrl.m_entryViewFeiHuaLing.SetEntryClickListener(OnFeiHuanLinBtnClick);
		}
		if ((bool)m_uiCtrl.m_entryViewLaoMaoMangHe)
		{
			m_uiCtrl.m_entryViewLaoMaoMangHe.SetEntryClickListener(OnLaoMaoMangHeBtnClick);
		}
		if ((bool)m_uiCtrl.m_entryViewMianFeiZhaoHuan)
		{
			m_uiCtrl.m_entryViewMianFeiZhaoHuan.SetEntryClickListener(OnMianFeiZhaoHuanBtnClick);
		}
		if ((bool)m_uiCtrl.m_entryViewShanHeYiDong)
		{
			m_uiCtrl.m_entryViewShanHeYiDong.SetEntryClickListener(OnShanHeYiDongBtnClick);
		}
		if (m_uiCtrl.m_entryViews != null)
		{
			foreach (QuShuiEntryView entryView in m_uiCtrl.m_entryViews)
			{
				if ((bool)entryView)
				{
					entryView.SetRemindClickListener(OnEntryViewRemindBtnClick);
					entryView.SetQuShuiLiuShangActivityId((m_activity != null) ? m_activity._0024eke() : (-1));
				}
			}
		}
		Singleton<EventManager>.Instance._0024wob(EventID.QuShuiLiuShang_RefreshEntries, OnEventRefreshEntries);
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		m_playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
		m_playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
		m_playerContext.GamePlayer._0024sPd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWaitEvent);
	}

	protected override void ClearAllContextAndRes()
	{
		m_quShuiLiuShangMissionCfgs.Clear();
		m_uiCtrl.EventOnCupViewClick -= OnCupViewClicked;
		Singleton<EventManager>.Instance._0024Yob(EventID.QuShuiLiuShang_RefreshEntries, OnEventRefreshEntries);
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
		m_playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
		m_playerContext.GamePlayer._0024SPd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWaitEvent);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_uiCtrl.ScrollToFirstCupViewByRewardState(QuShuiCupView.GetRewardState.EnableGet, p2: true);
			});
		}
		RefreshViews(flag);
	}

	public void OnDailyRefreshNtf()
	{
		Log("OnDailyRefreshNtf");
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf)
		{
			RefreshViews(p1: false);
		}
	}

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null)
		{
			OperationalActivityType operationalActivityType = p1._0024fke();
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_Delegate:
			case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			case OperationalActivityType.OperationalActivityType_PinBallMachine:
			case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			case OperationalActivityType.OperationalActivityType_FeiHuaLing:
				Log($"OnAddNewOperationalActivity, id: {p1._0024eke()}, type: {operationalActivityType}");
				RefreshViews(p1: false);
				break;
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null)
		{
			OperationalActivityType operationalActivityType = p1._0024fke();
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_Delegate:
			case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			case OperationalActivityType.OperationalActivityType_PinBallMachine:
			case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			case OperationalActivityType.OperationalActivityType_FeiHuaLing:
				Log($"OnUpdateOperationalActivity, id: {p1._0024eke()}, type: {operationalActivityType}");
				RefreshViews(p1: false);
				break;
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase p1)
	{
		OperationalActivityType operationalActivityType = p1._0024fke();
		switch (operationalActivityType)
		{
		case OperationalActivityType.OperationalActivityType_Delegate:
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			Log($"OnRemoveOperationalActivity, id: {p1._0024eke()}, type: {operationalActivityType}");
			RefreshViews(p1: false);
			break;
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
				RefreshViews(p1: false);
			}
		}
	}

	public void OnEventRefreshEntries()
	{
		Log("OnEventRefreshEntries");
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf)
		{
			RefreshViews(p1: false);
		}
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnInfoBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_QuShuiLiuShang);
	}

	public void OnShareBtnClick(UIControllerBase p1)
	{
		Log("Click ShareBtn");
		if (!QuShuiLiuShangUIHelper.CheckOpen(p1: true))
		{
			return;
		}
		ShareUITask.StartTask(() =>
		{
			if ((bool)m_uiCtrl)
			{
				m_uiCtrl.m_btnShare.SetActiveSafely(p2: false);
			}
		}, RefreshShareBtn, null, () =>
		{
			if (m_activity != null)
			{
				new SharingActivityReward(m_activity._0024Eke()).Start();
			}
		}, (int num) =>
		{
			RefreshShareBtn();
		});
	}

	public void OnFeiHuanLinBtnClick(UIControllerBase p1)
	{
		Log("Click FeiHuaLingBtn");
		if (QuShuiLiuShangUIHelper.CheckOpen(p1: true) && FeiHuaLingUIHelper.CheckOpen(p1: true))
		{
			FeiHuaLingUITask.StartUITask(new FeiHuaLingUIParam
			{
				QuShuiLiuShangActivityId = ((m_activity != null) ? m_activity._0024eke() : (-1))
			});
		}
	}

	public void OnLaoMaoMangHeBtnClick(UIControllerBase p1)
	{
		Log("Click LaoMaoMangHeBtn");
		QuShuiEntryView quShuiEntryView = p1 as QuShuiEntryView;
		if (!QuShuiLiuShangUIHelper.CheckOpen(p1: true) || !UIUtility.CheckFunctionOpen(quShuiEntryView.GameFuncType))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024zZD(quShuiEntryView.ActivityType);
		if (QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(iLBOperationalActivityBase, p2: true))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
			if (configDataOperationalActivityInfo == null || !configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
			{
				LogError($"activityCfg {configDataOperationalActivityInfo.ID} OperationalActivityParms not exist!");
				return;
			}
			int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			Log("pinballSlotMachineId " + p2);
			CatBlindBoxUITask.StartUITask(p2, m_currIntent);
			Stop();
		}
	}

	public void OnMianFeiZhaoHuanBtnClick(UIControllerBase p1)
	{
		Log("Click MianFeiZhaoHuanBtn");
		QuShuiEntryView quShuiEntryView = p1 as QuShuiEntryView;
		if (!QuShuiLiuShangUIHelper.CheckOpen(p1: true) || !UIUtility.CheckFunctionOpen(quShuiEntryView.GameFuncType))
		{
			return;
		}
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = m_playerContext.GamePlayer._0024YZD<ILBFreeTenSelectOperationalActivity>(quShuiEntryView.ActivityType);
		if (QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(iLBFreeTenSelectOperationalActivity, p2: true))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBFreeTenSelectOperationalActivity._0024Fke();
			if (configDataOperationalActivityInfo == null || !configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
			{
				LogError($"activityCfg {configDataOperationalActivityInfo.ID} OperationalActivityParms not exist!");
				return;
			}
			int p2 = iLBFreeTenSelectOperationalActivity._0024Fke().OperationalActivityParms.get_Item(0).P1;
			int p3 = ConfigDataLoader.Instance.GetConfigDataFreeTenSelectTimesInfo(p2).CardPoolId.FirstOrDefault();
			Log("cardPoolID " + p3);
			SelectCardUITask.StartTask(CurrentIntent, null, p3);
			Stop();
		}
	}

	public void OnShanHeYiDongBtnClick(UIControllerBase p1)
	{
		Log("Click ShanHeYiDongBtn");
		QuShuiEntryView quShuiEntryView = p1 as QuShuiEntryView;
		if (QuShuiLiuShangUIHelper.CheckOpen(p1: true) && UIUtility.CheckFunctionOpen(quShuiEntryView.GameFuncType) && QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(QuShuiLiuShangUIHelper.GetShanHeYiDongActivity(), p2: true))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_ShanHeZhiWindow_Show");
			DelegateUITask.StartTask(m_currIntent, null);
			Stop();
		}
	}

	public void OnEntryViewRemindBtnClick(UIControllerBase p1)
	{
		Log("Click RemindBtn of " + p1.name);
		QuShuiEntryView quShuiEntryView = p1 as QuShuiEntryView;
		int missionId = quShuiEntryView.MissionId;
		int quShuiLiuShangActivityId = quShuiEntryView.QuShuiLiuShangActivityId;
		SendMissionCompletedConfirmReq(missionId, (MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask) =>
		{
			QuShuiLiuShangUIHelper.TryShowGetLiuShangRewardHint(missionId, quShuiLiuShangActivityId);
			RefreshViews(p1: false);
		}, null);
	}

	public void OnCupViewClicked(QuShuiCupView p1)
	{
		if (p1.m_rewardState == QuShuiCupView.GetRewardState.EnableGet)
		{
			SendMissionCompletedConfirmReq(p1.m_missionId, (MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask) =>
			{
				RefreshCupViews(p1: false);
			}, null);
		}
		else
		{
			p1.m_itemCtrl.OnDefaultItemIconClickEvent(p1.m_itemCtrl);
		}
	}

	public void SendMissionCompletedConfirmReq(int p1, Action<MissionCompletedConfirmReqNetTask> p2, Action<MissionCompletedConfirmReqNetTask> p3)
	{
		if (p1 == 0)
		{
			LogWarning("SendMissionCompletedConfirmReq: missionId is 0");
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			LogWarning("SendMissionCompletedConfirmReq: GetProcessingMissionByConfigId is null");
			return;
		}
		if (!iLBGamePlayerProcessingMissionBase._0024ije())
		{
			TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
			return;
		}
		Action action = () =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
			missionCompletedConfirmReqNetTask.EventOnStop += (Task p4) =>
			{
				OnMissionCompletedConfirmAck(p4, p2, p3);
			};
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

	public void OnMissionCompletedConfirmAck(Task p1, Action<MissionCompletedConfirmReqNetTask> p2, Action<MissionCompletedConfirmReqNetTask> p3)
	{
		if (p1 is MissionCompletedConfirmReqNetTask { IsNetworkError: false } missionCompletedConfirmReqNetTask)
		{
			if (missionCompletedConfirmReqNetTask.Result == 0)
			{
				if (!missionCompletedConfirmReqNetTask.Rewards.IsNullOrEmpty())
				{
					ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
				}
				else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
				{
					CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p4);
					ShowRewardUITask.StartUITask(p4);
				}
				p2?.Invoke(missionCompletedConfirmReqNetTask);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
				p3?.Invoke(missionCompletedConfirmReqNetTask);
			}
		}
		else
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask is null or IsNetworkError");
		}
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
		InitData(m_currIntent, p2: false);
		m_playerContext.GamePlayer._0024SPd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024sPd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024Zpd(OnMissionCompleteWaitEvent);
		m_playerContext.GamePlayer._0024zpd(OnMissionCompleteWaitEvent);
	}

	public void InitData(UIIntent p1, bool p2)
	{
		m_activity = m_playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (m_activity != null)
		{
			m_quShuiLiuShangMissionCfgs.Clear();
			IEnumerable<ConfigDataMissionInfo> showQuShuiLiuShangCfgs = QuShuiLiuShangUIHelper.GetShowQuShuiLiuShangCfgs(m_activity);
			m_quShuiLiuShangMissionCfgs.AddRange(showQuShuiLiuShangCfgs);
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = m_activity._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
			{
				int p3 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024XZD(p3);
				if (iLBOperationalActivityBase != null)
				{
					m_shareActivity = OperationalNoticeUtil.GetNotice(iLBOperationalActivityBase._0024Eke());
				}
			}
		}
		Log(string.Format("InitData: m_activity {0}, m_shareActivity {1}", (m_activity == null) ? "null" : m_activity._0024eke().ToString(), (m_shareActivity == null) ? "null" : m_shareActivity._0024eke().ToString()));
	}

	public void Quit()
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(p1: false);
		if (uIProcess == null)
		{
			Stop();
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(uIProcess, p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshViews(bool p1)
	{
		RefreshCupViews(p1);
		RefreshEntryViews();
		RefreshActivityTime();
		RefreshShareBtn();
	}

	public void RefreshCupViews(bool p1)
	{
		if ((bool)m_uiCtrl)
		{
			int num = ((m_activity != null) ? m_playerContext.GamePlayer._0024PBe(m_activity._0024eke()) : 0);
			m_uiCtrl.SetCurrValueText(num.ToString());
			m_uiCtrl.ShowCupViews(m_quShuiLiuShangMissionCfgs);
		}
	}

	public void RefreshEntryViews()
	{
		if (!m_uiCtrl || m_uiCtrl.m_entryViews.IsNullOrEmpty())
		{
			return;
		}
		foreach (QuShuiEntryView entryView in m_uiCtrl.m_entryViews)
		{
			entryView.Refresh();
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

	public void RefreshShareBtn()
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.RefreshShareBtn(m_shareActivity);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanHaiMiCheng");
	}
}
