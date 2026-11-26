using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Endings;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.Variant;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleActivityFuncEntries : UIModule
{
	protected const string BTN_START_CULTIVATION = "btnStartCultivation";

	protected const string BTN_ENDLESS_TRAIN = "btnEndlessTrain";

	protected const string BTN_SETTLEMENT_BOOK = "btnSettlementBook";

	protected const string BTN_OUTER_CULTIVATION = "btnOuterCultivation";

	protected const string TXT_SETTLEMENT_BOOK = "txtSettlementBook";

	protected const string BTN_RESET_101001 = "btnReset_101001";

	protected const string BTN_RESET_104001 = "btnReset_104001";

	protected const string GO_DAY_101001 = "go_day_101001";

	protected const string GO_DAY_104001 = "go_day_104001";

	protected const string TXT_DAY_101001 = "txt_day_101001";

	protected const string TXT_DAY_104001 = "txt_day_104001";

	protected const string TXT_SETTLEMENT_BOOK_101001 = "txtSettlementBook_101001";

	protected const string TXT_SETTLEMENT_BOOK_104001 = "txtSettlementBook_104001";

	protected const string GO_REENTRY_MASK = "go_reentryMask";

	protected LButtonBinderWrap<UnityAction> m_btnStartCultivation;

	protected LButtonBinderWrap<UnityAction> m_btnEndlessTrain;

	protected LButtonBinderWrap<UnityAction> m_btnSettlementBook;

	protected LButtonBinderWrap<UnityAction> m_btnOuterCultivation;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSettlementBook;

	protected LButtonBinderWrap<UnityAction> m_btnReset101001;

	protected LButtonBinderWrap<UnityAction> m_btnReset104001;

	protected GameObjectBinderWrapBool m_goDay101001;

	protected GameObjectBinderWrapBool m_goDay104001;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDay101001;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDay104001;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSettlementBook101001;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSettlementBook104001;

	protected GameObjectBinderWrapBool m_goReentryMask;

	protected const string ENDLESS_LOCK_CTRL_101001 = "endlessLockCtrl_101001";

	protected const string ENDLESS_LOCK_CTRL_104001 = "endlessLockCtrl_104001";

	protected LUIStateController m_endlessLockCtrl101001;

	protected LUIStateController m_endlessLockCtrl104001;

	public override void BindComponent()
	{
		base.BindComponent();
		m_endlessLockCtrl101001 = bind.GetComponent<LUIStateController>("endlessLockCtrl_101001");
		m_endlessLockCtrl104001 = bind.GetComponent<LUIStateController>("endlessLockCtrl_104001");
		m_btnStartCultivation = new LButtonBinderWrap<UnityAction>("btnStartCultivation", bind);
		m_btnEndlessTrain = new LButtonBinderWrap<UnityAction>("btnEndlessTrain", bind);
		m_btnSettlementBook = new LButtonBinderWrap<UnityAction>("btnSettlementBook", bind);
		m_btnOuterCultivation = new LButtonBinderWrap<UnityAction>("btnOuterCultivation", bind);
		m_txtSettlementBook = new LTextMeshProUGUIBinderWrap<string>("txtSettlementBook", bind);
		m_btnReset101001 = new LButtonBinderWrap<UnityAction>("btnReset_101001", bind);
		m_btnReset104001 = new LButtonBinderWrap<UnityAction>("btnReset_104001", bind);
		m_goDay101001 = new GameObjectBinderWrapBool("go_day_101001", bind);
		m_goDay104001 = new GameObjectBinderWrapBool("go_day_104001", bind);
		m_txtDay101001 = new LTextMeshProUGUIBinderWrap<string>("txt_day_101001", bind);
		m_txtDay104001 = new LTextMeshProUGUIBinderWrap<string>("txt_day_104001", bind);
		m_txtSettlementBook101001 = new LTextMeshProUGUIBinderWrap<string>("txtSettlementBook_101001", bind);
		m_txtSettlementBook104001 = new LTextMeshProUGUIBinderWrap<string>("txtSettlementBook_104001", bind);
		m_goReentryMask = new GameObjectBinderWrapBool("go_reentryMask", bind);
	}

	public override void Created()
	{
		m_btnStartCultivation.Add = OnBtnStartCultivationClick;
		m_btnReset101001.Add = OnBtnResetCultivationClick;
		m_btnReset104001.Add = OnBtnResetCultivationClick;
		m_btnEndlessTrain.Add = OnBtnEndlessTrainClick;
		m_btnSettlementBook.Add = OnBtnSettlementBookClick;
		m_btnOuterCultivation.Add = OnBtnOuterCultivationClick;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataStartingChange, OnStartingChange);
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataStartingChange, OnStartingChange);
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshState();
	}

	public void RefreshState()
	{
		GlobalData globalData = AzurWorld.scenarioManager.GlobalData;
		bool isContinue = globalData.IsContinue;
		int curSelectionID = globalData.CurSelectionID;
		bool isEndlessOpen = AzurWorld.scenarioManager.EndlessTrial.Data.IsEndlessOpen;
		int endBookNum = globalData.GetEndBookNum(curSelectionID, GrowUpEndStateType.GrowupEndComplete);
		int count = globalData.GetEndBookDic(curSelectionID).Count;
		if (curSelectionID == 60001)
		{
			m_goDay101001.Value = isContinue;
			if (isContinue && globalData.TryGetTrainStage(60001, out var trainStage))
			{
				m_txtDay101001.Value = TDWordsTable.Get("ui_cul_day", trainStage.ToString());
			}
			m_endlessLockCtrl101001.SetToUIState(isEndlessOpen ? "nml" : "lock");
			m_txtSettlementBook101001.Value = string.Format($"{endBookNum}/{count}");
		}
		else
		{
			m_goDay104001.Value = isContinue;
			if (isContinue && globalData.TryGetTrainStage(60002, out var trainStage2))
			{
				m_txtDay104001.Value = TDWordsTable.Get("ui_cul_day", trainStage2.ToString());
			}
			m_endlessLockCtrl104001.SetToUIState(isEndlessOpen ? "nml" : "lock");
			m_txtSettlementBook104001.Value = string.Format($"{endBookNum}/{count}");
		}
		m_goReentryMask.Value = false;
	}

	private void OnStartingChange(EScenarioEvent id, VarList args)
	{
		RefreshState();
	}

	private void OnBtnStartCultivationClick()
	{
		if (AzurWorld.scenarioManager.GlobalData.IsContinue)
		{
			AzurWorld.scenarioManager.ContinueScenario();
			m_goReentryMask.Value = true;
			return;
		}
		switch (AzurWorld.scenarioManager.GlobalData.CurSelectionID)
		{
		case 60001:
			UIManager.Open<PageScenarioSelect>();
			break;
		case 60002:
			UIManager.Open<PageScenarioSelect_Chiyo>();
			break;
		}
	}

	private void OnBtnResetCultivationClick()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(AzurWorld.scenarioManager.GlobalData.CurSelectionID);
		string arg = ((data != null) ? data.name.value : string.Empty);
		string txtContent = ((AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60001) ? TDWordsTable.Get("ui_cul_101010_restart", arg) : TDWordsTable.GetValue("ui_cul_restart"));
		pageCommonTipParams.txtContent = txtContent;
		pageCommonTipParams.confirmCallback = () =>
		{
			PageScenarioTipBarOptions pageScenarioTipBarOptions = ClassManager.Get<PageScenarioTipBarOptions>();
			pageScenarioTipBarOptions.ShowType = PageScenarioTipBarOptions.EShowType.Fail;
			if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60001)
			{
				UIManager.Open<PageScenarioTipBar>(pageScenarioTipBarOptions);
			}
			else
			{
				UIManager.Open<PageScenarioTipBar_Qiandai>(pageScenarioTipBarOptions);
			}
			AzurWorld.scenarioManager.ResetGameplay();
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnBtnEndlessTrainClick()
	{
		if (AzurWorld.scenarioManager.EndlessTrial.Data.IsEndlessOpen)
		{
			if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60002)
			{
				UIManager.Open<PageScenarioEndlessTrialSave_Qiandai>();
			}
			else
			{
				UIManager.Open<PageScenarioEndlessTrialSave>();
			}
		}
		else if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60002)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("Cul104001_pageScenarioTravel_cul104001_1043");
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_cul_101010_tips_endlessunlock");
		}
	}

	private void OnBtnSettlementBookClick()
	{
		switch (AzurWorld.scenarioManager.GlobalData.CurSelectionID)
		{
		case 60001:
			UIManager.Open<PageScenarioEndingsCollection>();
			break;
		case 60002:
			UIManager.Open<PageScenarioEndingsCollection_Qiandai>();
			break;
		default:
			MJLog.LogError("未知的活动id {0}!", AzurWorld.scenarioManager.GlobalData.CurSelectionID);
			break;
		}
	}

	private void OnBtnOuterCultivationClick()
	{
		switch (AzurWorld.scenarioManager.GlobalData.CurSelectionID)
		{
		case 60001:
			UIManager.Open<PageOuterCultivation>();
			break;
		case 60002:
			UIManager.Open<PageOuterCultivation_Qiandai>();
			break;
		default:
			MJLog.LogError("未知的活动id {0}!", AzurWorld.scenarioManager.GlobalData.CurSelectionID);
			break;
		}
	}
}
