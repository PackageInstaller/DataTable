using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI.BackFlow;

public class OperateLongTimeBackFlowUITask(string _1) : UITask(_1)
{
	private List<ConfigDataBackFlowActivity> m_activityList = new List<ConfigDataBackFlowActivity>();

	private OperateLongTimeBackFlowUIController m_mainUICtrl;

	private readonly int[] m_storySummaryRewardItemIds = new int[3] { 400000001, 2, 400000003 };

	private readonly List<BagItem> m_storySummaryRewards = new List<BagItem>();

	private GamePloEntryNetTask m_storySummaryNetTask;

	private LTBFPanelRecommendOB67UIController m_recOB67UICtrl;

	private LTBFPanelSignUIController m_signUICtrl;

	private LTBFPanelMissionUIController m_missionUICtrl;

	private LTBFPanelGiftUIController m_giftUICtrl;

	private LTBFPanelShopUIController m_shopUICtrl;

	private LTBFPanelCardUIController m_cardUICtrl;

	private List<int> m_recActivityInfos = new List<int>(0);

	private BackFlowType m_selectActivity;

	private bool m_isTriggerGuide;

	private readonly string m_clickActivityInfoKey = "ClickActivityInfo";

	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OperateLongTimeBackFlowUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RegressionPrefab_ABS/RegressionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[7]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.OperateLongTimeBackFlowUIController"),
			m_ctrlName = "OperateLongTimeBackFlowUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./MiddlePanel/ActivityRecommend",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.LTBFPanelRecommendOB67UIController"),
			m_ctrlName = "LTBFPanelRecommendOB67UIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./MiddlePanel/Reward",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.LTBFPanelSignUIController"),
			m_ctrlName = "LTBFPanelSignUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./MiddlePanel/ReturnMission",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.LTBFPanelMissionUIController"),
			m_ctrlName = "LTBFPanelMissionUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./MiddlePanel/Shop",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.LTBFPanelShopUIController"),
			m_ctrlName = "LTBFPanelShopUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./MiddlePanel/Gift",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.LTBFPanelGiftUIController"),
			m_ctrlName = "LTBFPanelGiftUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OperateLongTimeBackFlowUILayer",
			m_attachPath = "./MiddlePanel/WishXinYuan",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BackFlow.LTBFPanelCardUIController"),
			m_ctrlName = "LTBFPanelCardUIController"
		}
	};

	private Action<bool> ActionOnCloseUI { get; set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static OperateLongTimeBackFlowUITask StartTask(UIIntent _1 = null, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OperateLongTimeBackFlowUITask).Name);
		uIIntentReturnable.SetParam("closeCB", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as OperateLongTimeBackFlowUITask;
	}

	private void ExtractIntentParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_isTriggerGuide = false;
			ActionOnCloseUI = _1.GetClassParam<Action<bool>>("closeCB");
			_1.RemoveParam("closeCB");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		UIUtility.RefreshUISound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		UIUtility.RefreshUISound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		UIUtility.RefreshUISound();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnPause()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContext_OnGiftStoreBuyNtf;
		}
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnPause();
		CallActionOnCloseUI();
	}

	protected override void OnStop()
	{
		base.OnStop();
		CallActionOnCloseUI();
	}

	private void CallActionOnCloseUI()
	{
		Action<bool> actionOnCloseUI = ActionOnCloseUI;
		ActionOnCloseUI = null;
		actionOnCloseUI?.Invoke(m_isTriggerGuide);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_activityList.Clear();
		OperateBackFlowUtil.GetValidActivity(ref m_activityList);
		if (m_activityList.Count == 0)
		{
			Debug.LogError("OperateLongTimeBackFlowUITask m_activityList.Count == 0");
			return;
		}
		m_activityList.Sort((ConfigDataBackFlowActivity configDataBackFlowActivity2, ConfigDataBackFlowActivity configDataBackFlowActivity) => (configDataBackFlowActivity.Order != configDataBackFlowActivity2.Order) ? (configDataBackFlowActivity.Order - configDataBackFlowActivity2.Order) : (configDataBackFlowActivity.ID - configDataBackFlowActivity2.ID));
		if (CurrentIntent is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam(m_clickActivityInfoKey, out var ))
		{
			m_selectActivity = (BackFlowType);
			uIIntentCustom.RemoveParam(m_clickActivityInfoKey);
		}
		if (m_selectActivity == BackFlowType.BackFlowType_None)
		{
			m_selectActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity) => configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_RecommendActivity || configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_Sign || configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_Gift || configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_ExchangeStore || configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_SelectCardPool)?.ActivityType ?? BackFlowType.BackFlowType_RecommendActivity;
		}
		m_recActivityInfos = GameStaticVar.gamePlayer._0024HOd() ?? new List<int>();
		GameDoPay.PDSDKRequestGoodsEX();
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (int recActivityInfo in m_recActivityInfos)
		{
			ConfigDataBackFlowHeadlinesItemInfo configDataBackFlowHeadlinesItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowHeadlinesItemInfo(recActivityInfo);
			if (configDataBackFlowHeadlinesItemInfo != null)
			{
				list.Add(configDataBackFlowHeadlinesItemInfo.BGImage);
			}
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity4) => configDataBackFlowActivity4.ActivityType == BackFlowType.BackFlowType_Sign);
		if (configDataBackFlowActivity != null)
		{
			foreach (ActivityParam operationalActivityParm in configDataBackFlowActivity.OperationalActivityParms)
			{
				foreach (BagItem rewardItem in OperateBackFlowUtil.GetRewardItems(configDataBackFlowActivity, operationalActivityParm))
				{
					list.Add(rewardItem.ItemConfig.ItemIcon);
				}
			}
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity2 = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity4) => configDataBackFlowActivity4.ActivityType == BackFlowType.BackFlowType_ExchangeStore);
		if (configDataBackFlowActivity2 != null)
		{
			foreach (ExchangeStoreItem storeItem in LTBFPanelShopUIController.GetStoreItemList(configDataBackFlowActivity2.ID))
			{
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = storeItem._0024fhb();
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataExchangeStoreItemInfo.ItemId);
				list.Add(configDataItemInfo.ItemIcon);
			}
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity3 = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity4) => configDataBackFlowActivity4.ActivityType == BackFlowType.BackFlowType_Gift);
		if (configDataBackFlowActivity3 != null)
		{
			foreach (ActivityParam operationalActivityParm2 in configDataBackFlowActivity3.OperationalActivityParms)
			{
				ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm2.P1);
				if (configDataGiftStoreItemInfo != null)
				{
					list.Add(configDataGiftStoreItemInfo.BigAdvertisingImage);
				}
			}
		}
		return list;
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf += PlayerContext_OnGiftStoreBuyNtf;
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf -= PlayerContext_OnGiftStoreBuyNtf;
		}
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.UnregisterPlayerContextEvents();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainUICtrl = m_uiCtrlArray[0] as OperateLongTimeBackFlowUIController;
		if (m_mainUICtrl == null)
		{
			return;
		}
		m_mainUICtrl.ActionOnBackBtnClose = OnClose;
		m_mainUICtrl.ActionOnToggleOn = OnLTBFToggleOn;
		ConfigDataBackFlowActivity configDataBackFlowActivity = null;
		m_recOB67UICtrl = m_uiCtrlArray[1] as LTBFPanelRecommendOB67UIController;
		if (m_recOB67UICtrl != null)
		{
			configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == BackFlowType.BackFlowType_RecommendActivity);
			m_mainUICtrl.BindToggleBtnWithPanel(BackFlowType.BackFlowType_RecommendActivity, m_recOB67UICtrl, configDataBackFlowActivity);
			m_recOB67UICtrl.ActionOnGetReward = OnGetPreviewReward;
			m_recOB67UICtrl.ActionOnGoToBtnClick = OnGoToRecommendActivity;
			m_recOB67UICtrl.SetStorySummaryRewards(m_storySummaryRewards);
		}
		m_signUICtrl = m_uiCtrlArray[2] as LTBFPanelSignUIController;
		if (m_signUICtrl != null)
		{
			configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == BackFlowType.BackFlowType_Sign);
			m_mainUICtrl.BindToggleBtnWithPanel(BackFlowType.BackFlowType_Sign, m_signUICtrl, configDataBackFlowActivity);
			m_signUICtrl.ActionOnDailySignClick = GetDailySignReward;
			m_signUICtrl.ActionOnBuyMonthCard = OnBuyMonthCard;
		}
		m_missionUICtrl = m_uiCtrlArray[3] as LTBFPanelMissionUIController;
		if (m_missionUICtrl != null)
		{
			configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == BackFlowType.BackFlowType_Task);
			m_mainUICtrl.BindToggleBtnWithPanel(BackFlowType.BackFlowType_Task, m_missionUICtrl, configDataBackFlowActivity);
			m_missionUICtrl.ActionOnMissionItemClick = OnTaskMissionClick;
			m_missionUICtrl.ActionOnMissionScoreClick = OnOnTaskScoreItemClick;
		}
		m_shopUICtrl = m_uiCtrlArray[4] as LTBFPanelShopUIController;
		if (m_shopUICtrl != null)
		{
			configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == BackFlowType.BackFlowType_ExchangeStore);
			m_mainUICtrl.BindToggleBtnWithPanel(BackFlowType.BackFlowType_ExchangeStore, m_shopUICtrl, configDataBackFlowActivity);
			m_shopUICtrl.ActionOnStoreItemClick = OnExchangeStoreItemClick;
			m_shopUICtrl.ActionOnCurrencyClick = OnShopCurrencyClick;
		}
		m_giftUICtrl = m_uiCtrlArray[5] as LTBFPanelGiftUIController;
		if (m_giftUICtrl != null)
		{
			configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == BackFlowType.BackFlowType_Gift);
			m_mainUICtrl.BindToggleBtnWithPanel(BackFlowType.BackFlowType_Gift, m_giftUICtrl, configDataBackFlowActivity);
			m_giftUICtrl.ActionOnGiftItemClick = OnBuyGiftGoods;
		}
		m_cardUICtrl = m_uiCtrlArray[6] as LTBFPanelCardUIController;
		if (m_cardUICtrl != null)
		{
			configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == BackFlowType.BackFlowType_SelectCardPool);
			m_mainUICtrl.BindToggleBtnWithPanel(BackFlowType.BackFlowType_SelectCardPool, m_cardUICtrl, configDataBackFlowActivity);
			m_cardUICtrl.ActionOnGoToBtnClick = OnGoToCardBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			CloseAllPanel(_1: true);
			return;
		}
		m_mainUICtrl.UpdateStorySummaryReward(m_storySummaryRewards);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_activityList.Clear();
			OperateBackFlowUtil.GetValidActivity(ref m_activityList);
			m_activityList.Sort((ConfigDataBackFlowActivity configDataBackFlowActivity3, ConfigDataBackFlowActivity configDataBackFlowActivity2) => (configDataBackFlowActivity2.Order != configDataBackFlowActivity3.Order) ? (configDataBackFlowActivity2.Order - configDataBackFlowActivity3.Order) : (configDataBackFlowActivity2.ID - configDataBackFlowActivity3.ID));
			int num = m_activityList.FindIndex((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == m_selectActivity);
			m_selectActivity = m_mainUICtrl.UpdateAllToggleInfos(m_activityList, num, _1: true, m_currPipeLineCtx.m_isInitPipeLine);
			RequestStorySummaryRewards();
		}
		else
		{
			ConfigDataBackFlowActivity configDataBackFlowActivity = m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == m_selectActivity);
			if (configDataBackFlowActivity != null)
			{
				m_mainUICtrl.ShowSelectInfo(configDataBackFlowActivity);
			}
		}
	}

	private void RequestStorySummaryRewards()
	{
		if (GameStaticVar.playerContext == null || GameStaticVar.gamePlayer == null || (m_storySummaryNetTask != null && m_storySummaryNetTask.State == TaskState.Running))
		{
			return;
		}
		m_storySummaryNetTask = new GamePloEntryNetTask(0);
		m_storySummaryNetTask.Send((GamePloEntryNetTask gamePloEntryNetTask) =>
		{
			if (gamePloEntryNetTask.Result == 0 && State == TaskState.Running && !(m_mainUICtrl == null) && !(m_recOB67UICtrl == null) && GameStaticVar.gamePlayer != null)
			{
				UpdateStorySummaryRewards();
				m_mainUICtrl.UpdateStorySummaryReward(m_storySummaryRewards);
				m_recOB67UICtrl.SetStorySummaryRewards(m_storySummaryRewards);
			}
		});
	}

	private void UpdateStorySummaryRewards()
	{
		m_storySummaryRewards.Clear();
		Dictionary<int, ConfigDataStorySumCatalogInfo> allConfigDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetAllConfigDataStorySumCatalogInfo();
		if (allConfigDataStorySumCatalogInfo == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, ConfigDataStorySumCatalogInfo> item in allConfigDataStorySumCatalogInfo)
		{
			if (item.Value.ItemIds == null)
			{
				continue;
			}
			foreach (int itemId in item.Value.ItemIds)
			{
				List<StorySummarySpecialItemInfo> list = GameStaticVar.gamePlayer._0024mXd(itemId);
				if (list == null)
				{
					continue;
				}
				foreach (StorySummarySpecialItemInfo item2 in list)
				{
					dictionary.TryGetValue(item2.ItemId, out var value);
					dictionary.set_Item(item2.ItemId, value + item2.TotalNums - item2.GotNums);
				}
			}
		}
		int[] storySummaryRewardItemIds = m_storySummaryRewardItemIds;
		foreach (int num in storySummaryRewardItemIds)
		{
			if (dictionary.TryGetValue(num, out var value2) && value2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
				if (configDataItemInfo != null)
				{
					m_storySummaryRewards.Add(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, value2));
				}
			}
		}
	}

	private void OnLTBFToggleOn(BackFlowType _1)
	{
		m_selectActivity = _1;
		ConfigDataBackFlowActivity configDataBackFlowActivity = m_activityList.Find((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == m_selectActivity);
		m_mainUICtrl.ShowSelectInfo(configDataBackFlowActivity, _1: true);
	}

	private void OnClose()
	{
		CloseAllPanel();
	}

	private void CloseAllPanel(bool _1 = false)
	{
		if (_1)
		{
			CommonUtility.ShowErrorCodeStringInfo(6908);
		}
		m_isTriggerGuide = true;
		ReturnPrevUITask();
		m_mainUICtrl.CloseAllPanels();
		PlayUIProcess(m_mainUICtrl.CreateClosePanelState(), _1: true, delegate
		{
			Pause();
		});
	}

	private void UpdateSingle(ConfigDataBackFlowActivity _1 = null)
	{
		m_selectActivity = _1?.ActivityType ?? m_selectActivity;
		StartUpdatePipeLine();
	}

	private void OnUITaskStopOrPause(string _1)
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && State == TaskState.Running && OperateBackFlowUtil.CheckActvityValid(_1: false))
		{
			ConfigDataBackFlowActivity configDataBackFlowActivity = m_activityList.Find((ConfigDataBackFlowActivity configDataBackFlowActivity2) => configDataBackFlowActivity2.ActivityType == m_selectActivity);
			m_mainUICtrl.ShowSelectInfo(configDataBackFlowActivity);
		}
	}

	private ConfigDataBackFlowActivity GetConfigDataOfBackFlowType(BackFlowType _1)
	{
		return m_activityList.FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity) => configDataBackFlowActivity.ActivityType == _1);
	}

	private void OnGetPreviewReward(int _1, ConfigDataBackFlowActivity _1)
	{
		if (!GameStaticVar.gamePlayer._0024JcD(_1, out var _2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			return;
		}
		LTBFRecPreviewRewardNetTask lTBFRecPreviewRewardNetTask = new LTBFRecPreviewRewardNetTask(_1);
		lTBFRecPreviewRewardNetTask.EventOnStop += (Task task) =>
		{
			LTBFRecPreviewRewardNetTask lTBFRecPreviewRewardNetTask2 = task as LTBFRecPreviewRewardNetTask;
			if (lTBFRecPreviewRewardNetTask2 != null && lTBFRecPreviewRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(lTBFRecPreviewRewardNetTask2.RewardItems, _1: false, () =>
				{
					LTBFPanelRecommendMainUIController.UpdateRedPoint(_1);
				});
			}
			ProcessNetResult(lTBFRecPreviewRewardNetTask2?.Result ?? (-99));
		};
		lTBFRecPreviewRewardNetTask.Start();
	}

	private void OnGoToRecommendActivity(int _1)
	{
		ConfigDataBackFlowHeadlinesItemInfo configDataBackFlowHeadlinesItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowHeadlinesItemInfo(_1);
		if (configDataBackFlowHeadlinesItemInfo == null)
		{
			Debug.LogError("GetConfigDataBackFlowHeadlinesItemInfo is null: " + _1);
			return;
		}
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024lpD(configDataBackFlowHeadlinesItemInfo.GameFunctionType, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(configDataBackFlowHeadlinesItemInfo.GameFunctionType);
			return;
		}
		if (configDataBackFlowHeadlinesItemInfo.GameFunctionType == GameFunctionType.GameFunctionType_StorySummaryEntrance)
		{
			GamePlotEntranceUITask.StartUITask(CurrentIntent, (bool flag) =>
			{
				if (flag)
				{
					PlayUIProcess(m_mainUICtrl.CreateClosePanelState(), _1: true, delegate
					{
						Pause();
					});
				}
			});
			return;
		}
		if (configDataBackFlowHeadlinesItemInfo.GameFunctionType == GameFunctionType.GameFunctionType_OldWorldClassicTruly || configDataBackFlowHeadlinesItemInfo.GameFunctionType == GameFunctionType.GameFunctionType_OldWorldClassic)
		{
			OldWorldClassicMainUITask.StartTask(m_currIntent);
			PlayUIProcess(m_mainUICtrl.CreateClosePanelState(), _1: true, delegate
			{
				Pause();
			});
			return;
		}
		ActivityParam activityParam = ((configDataBackFlowHeadlinesItemInfo.OperationalActivityParms != null && configDataBackFlowHeadlinesItemInfo.OperationalActivityParms.Count > 0) ? configDataBackFlowHeadlinesItemInfo.OperationalActivityParms.get_Item(0) : new ActivityParam());
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		windowJumpIntent.PushParam(activityParam.P1);
		windowJumpIntent.PushParam(activityParam.P2);
		windowJumpIntent.PushParam(activityParam.P3);
		if (WindowJump.JumpTo(configDataBackFlowHeadlinesItemInfo.GameFunctionType, windowJumpIntent, true))
		{
			Pause();
		}
	}

	private void GetDailySignReward(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		BackFlowActivityDailySignGetRewardNetTask backFlowActivityDailySignGetRewardNetTask = new BackFlowActivityDailySignGetRewardNetTask(_1, _1);
		backFlowActivityDailySignGetRewardNetTask.EventOnStop += (Task task) =>
		{
			BackFlowActivityDailySignGetRewardNetTask backFlowActivityDailySignGetRewardNetTask2 = task as BackFlowActivityDailySignGetRewardNetTask;
			if (backFlowActivityDailySignGetRewardNetTask2 != null && backFlowActivityDailySignGetRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(backFlowActivityDailySignGetRewardNetTask2.RewardItems);
			}
			ProcessNetResult(backFlowActivityDailySignGetRewardNetTask2?.Result ?? (-99), _1);
		};
		backFlowActivityDailySignGetRewardNetTask.Start();
	}

	private void OnBuyMonthCard()
	{
		int signMonthCardId = OperateBackFlowUtil.SignMonthCardId;
		PrivilegeWareItemData data = default;
		data.ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(signMonthCardId);
		StoreItemBuyUITask.StartTask(data, null, (int num) => GameDoPay.GiftStoreBuyReq(data.ItemCfg, num));
	}

	private void OnExchangeStoreItemClick(ExchangeStoreItem _1)
	{
		ExchangeItemBuyUITask.StartTask(_1, _1._0024hhb(), (int num) =>
		{
			ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = _1._0024fhb();
			if (!GameStaticVar.gamePlayer._0024CnD(configDataExchangeStoreItemInfo.StoreInstanceID, _1._0024Ehb(), num, out _1, out var _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return false;
			}
			ActivityItemExchangeNetTask activityItemExchangeNetTask = new ActivityItemExchangeNetTask(configDataExchangeStoreItemInfo.StoreInstanceID, _1._0024Ehb(), num);
			activityItemExchangeNetTask.EventOnStop += (Task task) =>
			{
				if (task is ActivityItemExchangeNetTask { IsNetworkError: false } activityItemExchangeNetTask2)
				{
					if (activityItemExchangeNetTask2.Result == 0)
					{
						ShowRewardUITask.StartUITask(activityItemExchangeNetTask2.m_bagItems);
						UpdateSingle();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(activityItemExchangeNetTask2.Result);
					}
				}
			};
			activityItemExchangeNetTask.Start();
			return true;
		});
	}

	private void OnShopCurrencyClick(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartFromCurrency(_1, _1, m_currIntent);
	}

	private void OnBuyGiftGoods(StoreGiftWareItem _1)
	{
		if (_1.m_bSeldOut)
		{
			Debug.LogError("storeItem sellout :" + _1.m_data.ItemCfg.ID);
			return;
		}
		GiftWareItemData buyingGiftData = _1.m_data;
		StoreItemBuyUITask.StartTask(_1.m_data, null, (int num) =>
		{
			bool result;
			if (num > 1)
			{
				GameStaticVar.gamePlayer._0024uTD(buyingGiftData.ItemCfg.ID, out var _2);
				if (_2 != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(_2);
					result = false;
				}
				else
				{
					ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(buyingGiftData.ItemCfg.Group);
					if (configDataGiftStoreItemInfo == null)
					{
						result = false;
						Debug.LogError("InValid Gift Group:" + buyingGiftData.ItemCfg.Group);
					}
					else
					{
						result = GameDoPay.GiftStoreBuyReq(buyingGiftData.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
					}
				}
			}
			else
			{
				result = GameDoPay.GiftStoreBuyReq(buyingGiftData.ItemCfg, num);
			}
			return result;
		});
	}

	private void PlayerContext_OnGiftStoreBuyNtf(string _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			GameDoPay.CheckOrderReward(() =>
			{
				ProcessNetResult(0);
			});
			ProcessNetResult(0);
		}
	}

	private void OnTaskMissionClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (OperateBackFlowUtil.IsMissionComplete(_1))
		{
			return;
		}
		if (!OperateBackFlowUtil.CanGetMissionReward(_1))
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
			if (configDataMissionInfo.CompleteCondList.Count >= 1 && WindowJump.CanJumpToMission(configDataMissionInfo.CompleteCondList.get_Item(0)))
			{
				WindowJump.JumpToMission(configDataMissionInfo.CompleteCondList.get_Item(0), m_currIntent);
			}
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = task as MissionCompletedConfirmReqNetTask;
			if (missionCompletedConfirmReqNetTask2 != null && missionCompletedConfirmReqNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
			ProcessNetResult(missionCompletedConfirmReqNetTask2?.Result ?? (-99), _1);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnOnTaskScoreItemClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (!OperateBackFlowUtil.CanGetScoreReward(_1))
		{
			return;
		}
		ConfigDataBackFlowMissionRewardInfo rewardInfo = OperateBackFlowUtil.GetRewardInfo(_1.BackFlowID);
		if (rewardInfo == null)
		{
			return;
		}
		int num = rewardInfo.BackFlowPoints.IndexOf(_1);
		if (num < 0)
		{
			Debug.LogError($"backflow OnOnTaskScoreItemClick score={_1},rewardid={rewardInfo.ID}");
			return;
		}
		BackFlowActivityMissionScoreGetRewardNetTask backFlowActivityMissionScoreGetRewardNetTask = new BackFlowActivityMissionScoreGetRewardNetTask(num + 1);
		backFlowActivityMissionScoreGetRewardNetTask.EventOnStop += (Task task) =>
		{
			BackFlowActivityMissionScoreGetRewardNetTask backFlowActivityMissionScoreGetRewardNetTask2 = task as BackFlowActivityMissionScoreGetRewardNetTask;
			if (backFlowActivityMissionScoreGetRewardNetTask2 != null && backFlowActivityMissionScoreGetRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(backFlowActivityMissionScoreGetRewardNetTask2.RewardItems);
			}
			ProcessNetResult(backFlowActivityMissionScoreGetRewardNetTask2?.Result ?? (-99), _1);
		};
		backFlowActivityMissionScoreGetRewardNetTask.Start();
	}

	private void OnGoToCardBtnClick(int _1)
	{
		Pause();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SelectCardUITask.StartTask(CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
			}, _1);
		});
	}

	private void ProcessNetResult(int _1, ConfigDataBackFlowActivity _1 = null, bool _1 = true)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } && State == TaskState.Running)
		{
			if (_1 == 6906)
			{
				_1 = 6908;
			}
			if ((_1 != 0) & _1)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
			}
			UpdateSingle(_1);
		}
	}

	public static void UpdateRedPoint()
	{
		List<ConfigDataBackFlowActivity>  = new List<ConfigDataBackFlowActivity>();
		OperateBackFlowUtil.GetValidActivity(ref );
		ConfigDataBackFlowActivity configDataBackFlowActivity = .FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity7) => configDataBackFlowActivity7.ActivityType == BackFlowType.BackFlowType_RecommendActivity);
		if (configDataBackFlowActivity != null)
		{
			LTBFPanelRecommendMainUIController.UpdateRedPoint(configDataBackFlowActivity);
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity2 = .FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity7) => configDataBackFlowActivity7.ActivityType == BackFlowType.BackFlowType_Sign);
		if (configDataBackFlowActivity2 != null)
		{
			LTBFPanelSignUIController.UpdateRedPoint(configDataBackFlowActivity2);
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity3 = .FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity7) => configDataBackFlowActivity7.ActivityType == BackFlowType.BackFlowType_Task);
		if (configDataBackFlowActivity3 != null)
		{
			LTBFPanelMissionUIController.UpdateRedPoint(configDataBackFlowActivity3);
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity4 = .FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity7) => configDataBackFlowActivity7.ActivityType == BackFlowType.BackFlowType_ExchangeStore);
		if (configDataBackFlowActivity4 != null)
		{
			LTBFPanelShopUIController.UpdateRedPoint(configDataBackFlowActivity4);
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity5 = .FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity7) => configDataBackFlowActivity7.ActivityType == BackFlowType.BackFlowType_Gift);
		if (configDataBackFlowActivity5 != null)
		{
			LTBFPanelGiftUIController.UpdateRedPoint(configDataBackFlowActivity5);
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity6 = .FirstOrDefault((ConfigDataBackFlowActivity configDataBackFlowActivity7) => configDataBackFlowActivity7.ActivityType == BackFlowType.BackFlowType_SelectCardPool);
		if (configDataBackFlowActivity6 != null)
		{
			LTBFPanelCardUIController.UpdateRedPoint(configDataBackFlowActivity6);
		}
	}
}
