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

public class QuShuiLiuShangUITask(string _1) : UITask(typeof(QuShuiLiuShangUITask).Name)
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

	public static QuShuiLiuShangUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(QuShuiLiuShangUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		QuShuiLiuShangUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as QuShuiLiuShangUITask;
		if (obj == null)
		{
			Debug.LogError($"start {name} error!");
		}
		return obj;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[QuShuiLiuShangUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiLiuShangUITask] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[QuShuiLiuShangUITask] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[QuShuiLiuShangUITask] {_1}");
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
					entryView.SetQuShuiLiuShangActivityId((m_activity != null) ? m_activity._0024dCe() : (-1));
				}
			}
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.QuShuiLiuShang_RefreshEntries, OnEventRefreshEntries);
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		m_playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
		m_playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
		m_playerContext.GamePlayer._0024nkd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024uJd(OnMissionCompleteWaitEvent);
	}

	protected override void ClearAllContextAndRes()
	{
		m_quShuiLiuShangMissionCfgs.Clear();
		m_uiCtrl.EventOnCupViewClick -= OnCupViewClicked;
		Singleton<EventManager>.Instance._0024pNb(EventID.QuShuiLiuShang_RefreshEntries, OnEventRefreshEntries);
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
		m_playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
		m_playerContext.GamePlayer._0024Nkd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024UJd(OnMissionCompleteWaitEvent);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true), _1: true, delegate
			{
				m_uiCtrl.ScrollToFirstCupViewByRewardState(QuShuiCupView.GetRewardState.EnableGet, true, false);
			});
		}
		RefreshViews(flag);
	}

	public void OnDailyRefreshNtf()
	{
		Log("OnDailyRefreshNtf");
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf)
		{
			RefreshViews(_1: false);
		}
	}

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null)
		{
			OperationalActivityType operationalActivityType = _1._0024eCe();
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_Delegate:
			case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			case OperationalActivityType.OperationalActivityType_PinBallMachine:
			case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			case OperationalActivityType.OperationalActivityType_FeiHuaLing:
				Log($"OnAddNewOperationalActivity, id: {_1._0024dCe()}, type: {operationalActivityType}");
				RefreshViews(_1: false);
				break;
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null)
		{
			OperationalActivityType operationalActivityType = _1._0024eCe();
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_Delegate:
			case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			case OperationalActivityType.OperationalActivityType_PinBallMachine:
			case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			case OperationalActivityType.OperationalActivityType_FeiHuaLing:
				Log($"OnUpdateOperationalActivity, id: {_1._0024dCe()}, type: {operationalActivityType}");
				RefreshViews(_1: false);
				break;
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase _1)
	{
		OperationalActivityType operationalActivityType = _1._0024eCe();
		switch (operationalActivityType)
		{
		case OperationalActivityType.OperationalActivityType_Delegate:
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			Log($"OnRemoveOperationalActivity, id: {_1._0024dCe()}, type: {operationalActivityType}");
			RefreshViews(_1: false);
			break;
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
				RefreshViews(_1: false);
			}
		}
	}

	public void OnEventRefreshEntries()
	{
		Log("OnEventRefreshEntries");
		if ((bool)m_uiCtrl && m_uiCtrl.gameObject.activeSelf)
		{
			RefreshViews(_1: false);
		}
	}

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnInfoBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_QuShuiLiuShang);
	}

	public void OnShareBtnClick(UIControllerBase _1)
	{
		Log("Click ShareBtn");
		if (!QuShuiLiuShangUIHelper.CheckOpen(_1: true))
		{
			return;
		}
		ShareUITask.StartTask(() =>
		{
			if ((bool)m_uiCtrl)
			{
				m_uiCtrl.m_btnShare.SetActiveSafely(_1: false);
			}
		}, RefreshShareBtn, null, () =>
		{
			if (m_activity != null)
			{
				new SharingActivityReward(m_activity._0024DCe()).Start();
			}
		}, delegate
		{
			RefreshShareBtn();
		});
	}

	public void OnFeiHuanLinBtnClick(UIControllerBase _1)
	{
		Log("Click FeiHuaLingBtn");
		if (QuShuiLiuShangUIHelper.CheckOpen(_1: true) && FeiHuaLingUIHelper.CheckOpen(_1: true))
		{
			FeiHuaLingUITask.StartUITask(new FeiHuaLingUIParam
			{
				QuShuiLiuShangActivityId = ((m_activity != null) ? m_activity._0024dCe() : (-1))
			});
		}
	}

	public void OnLaoMaoMangHeBtnClick(UIControllerBase _1)
	{
		Log("Click LaoMaoMangHeBtn");
		QuShuiEntryView quShuiEntryView = _1 as QuShuiEntryView;
		if (!QuShuiLiuShangUIHelper.CheckOpen(_1: true) || !UIUtility.CheckFunctionOpen(quShuiEntryView.GameFuncType))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024FTD(quShuiEntryView.ActivityType);
		if (QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(iLBOperationalActivityBase, _1: true))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo == null || !configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
			{
				LogError($"activityCfg {configDataOperationalActivityInfo.ID} OperationalActivityParms not exist!");
				return;
			}
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			Log("pinballSlotMachineId " + p);
			CatBlindBoxUITask.StartUITask(p, m_currIntent);
			Stop();
		}
	}

	public void OnMianFeiZhaoHuanBtnClick(UIControllerBase _1)
	{
		Log("Click MianFeiZhaoHuanBtn");
		QuShuiEntryView quShuiEntryView = _1 as QuShuiEntryView;
		if (!QuShuiLiuShangUIHelper.CheckOpen(_1: true) || !UIUtility.CheckFunctionOpen(quShuiEntryView.GameFuncType))
		{
			return;
		}
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = m_playerContext.GamePlayer._0024fTD<ILBFreeTenSelectOperationalActivity>(quShuiEntryView.ActivityType);
		if (QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(iLBFreeTenSelectOperationalActivity, _1: true))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBFreeTenSelectOperationalActivity._0024ECe();
			if (configDataOperationalActivityInfo == null || !configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
			{
				LogError($"activityCfg {configDataOperationalActivityInfo.ID} OperationalActivityParms not exist!");
				return;
			}
			int p = iLBFreeTenSelectOperationalActivity._0024ECe().OperationalActivityParms.get_Item(0).P1;
			int num = ConfigDataLoader.Instance.GetConfigDataFreeTenSelectTimesInfo(p).CardPoolId.FirstOrDefault();
			Log("cardPoolID " + num);
			SelectCardUITask.StartTask(CurrentIntent, null, num);
			Stop();
		}
	}

	public void OnShanHeYiDongBtnClick(UIControllerBase _1)
	{
		Log("Click ShanHeYiDongBtn");
		QuShuiEntryView quShuiEntryView = _1 as QuShuiEntryView;
		if (QuShuiLiuShangUIHelper.CheckOpen(_1: true) && UIUtility.CheckFunctionOpen(quShuiEntryView.GameFuncType) && QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(QuShuiLiuShangUIHelper.GetShanHeYiDongActivity(), _1: true))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_ShanHeZhiWindow_Show");
			DelegateUITask.StartTask(m_currIntent, null);
			Stop();
		}
	}

	public void OnEntryViewRemindBtnClick(UIControllerBase _1)
	{
		Log("Click RemindBtn of " + _1.name);
		QuShuiEntryView quShuiEntryView = _1 as QuShuiEntryView;
		int missionId = quShuiEntryView.MissionId;
		int quShuiLiuShangActivityId = quShuiEntryView.QuShuiLiuShangActivityId;
		SendMissionCompletedConfirmReq(missionId, delegate
		{
			QuShuiLiuShangUIHelper.TryShowGetLiuShangRewardHint(missionId, quShuiLiuShangActivityId);
			RefreshViews(_1: false);
		}, null);
	}

	public void OnCupViewClicked(QuShuiCupView _1)
	{
		if (_1.m_rewardState == QuShuiCupView.GetRewardState.EnableGet)
		{
			SendMissionCompletedConfirmReq(_1.m_missionId, delegate
			{
				RefreshCupViews(_1: false);
			}, null);
		}
		else
		{
			_1.m_itemCtrl.OnDefaultItemIconClickEvent(_1.m_itemCtrl);
		}
	}

	public void SendMissionCompletedConfirmReq(int _1, Action<MissionCompletedConfirmReqNetTask> _1, Action<MissionCompletedConfirmReqNetTask> _1)
	{
		if (_1 == 0)
		{
			LogWarning("SendMissionCompletedConfirmReq: missionId is 0");
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			LogWarning("SendMissionCompletedConfirmReq: GetProcessingMissionByConfigId is null");
			return;
		}
		if (!iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
			return;
		}
		Action action = () =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
			{
				OnMissionCompletedConfirmAck(task, _1, _1);
			};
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

	public void OnMissionCompletedConfirmAck(Task _1, Action<MissionCompletedConfirmReqNetTask> _1, Action<MissionCompletedConfirmReqNetTask> _1)
	{
		if (_1 is MissionCompletedConfirmReqNetTask { IsNetworkError: false } missionCompletedConfirmReqNetTask)
		{
			if (missionCompletedConfirmReqNetTask.Result == 0)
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
				_1?.Invoke(missionCompletedConfirmReqNetTask);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
				_1?.Invoke(missionCompletedConfirmReqNetTask);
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
		InitData(m_currIntent, _1: false);
		m_playerContext.GamePlayer._0024Nkd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024nkd(OnRemoveOperationalActivity);
		m_playerContext.GamePlayer._0024UJd(OnMissionCompleteWaitEvent);
		m_playerContext.GamePlayer._0024uJd(OnMissionCompleteWaitEvent);
	}

	public void InitData(UIIntent _1, bool _1)
	{
		m_activity = m_playerContext.GamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (m_activity != null)
		{
			m_quShuiLiuShangMissionCfgs.Clear();
			IEnumerable<ConfigDataMissionInfo> showQuShuiLiuShangCfgs = QuShuiLiuShangUIHelper.GetShowQuShuiLiuShangCfgs(m_activity);
			m_quShuiLiuShangMissionCfgs.AddRange(showQuShuiLiuShangCfgs);
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = m_activity._0024ECe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024eTD(p);
				if (iLBOperationalActivityBase != null)
				{
					m_shareActivity = OperationalNoticeUtil.GetNotice(iLBOperationalActivityBase._0024DCe());
				}
			}
		}
		Log(string.Format("InitData: m_activity {0}, m_shareActivity {1}", (m_activity == null) ? "null" : m_activity._0024dCe().ToString(), (m_shareActivity == null) ? "null" : m_shareActivity._0024dCe().ToString()));
	}

	public void Quit()
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(_1: false);
		if (uIProcess == null)
		{
			Stop();
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshViews(bool _1)
	{
		RefreshCupViews(_1);
		RefreshEntryViews();
		RefreshActivityTime();
		RefreshShareBtn();
	}

	public void RefreshCupViews(bool _1)
	{
		if ((bool)m_uiCtrl)
		{
			int num = ((m_activity != null) ? m_playerContext.GamePlayer._0024wvD(m_activity._0024dCe()) : 0);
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
			DateTime dateTime = m_activity._0024FCe();
			DateTime dateTime2 = m_activity._0024gCe();
			m_uiCtrl.SetTimeText(dateTime, dateTime2);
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
