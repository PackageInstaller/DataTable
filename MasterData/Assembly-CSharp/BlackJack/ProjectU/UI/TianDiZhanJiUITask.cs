using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiUITask : UITask
{
	public enum UIType
	{
		Home,
		Story,
		Challenge
	}

	public class ChallengeLevelContext
	{
		public int m_levelId = -1;

		public int m_level;

		public List<int> m_affixIds = new List<int>();

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelId:").Append(m_levelId.ToString()).Append("Level:")
				.Append(m_level)
				.Append("AffixIds:")
				.Append(string.Join(", ", m_affixIds.Select((int p1) => p1.ToString()).ToArray()));
			return stringBuilder.ToString();
		}
	}

	public static int m_openVideo = 10048;

	public static int m_closeVideo = 10049;

	private int m_retryCompleteMissionCounter;

	private UIType m_currUIType;

	private ChallengeLevelContext m_challengeLevelCtx = new ChallengeLevelContext();

	private PlayerCurrencyUIController m_mainUICurrencyCtrl;

	private TianDiZhanJiMainUIController m_mainCtrl;

	private TianDiZhanJiHomeUIController m_homeCtrl;

	private TianDiZhanJiStoryUIController m_storyCtrl;

	private TianDiZhanJiChallengeUIController m_challengeCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TianDiZhanJiMainUILayer",
			m_layerResPath = ConstDefine.m_tianDiZhanJiMainUIPrefab,
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiZhanJiMainUILayer",
			m_attachPath = "./",
			m_ctrlName = "TianDiZhanJiMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiZhanJiMainUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiZhanJiMainUILayer",
			m_attachPath = "./Root/Main/Home",
			m_ctrlName = "TianDiZhanJiHomeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiZhanJiHomeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiZhanJiMainUILayer",
			m_attachPath = "./Root/Main/Story",
			m_ctrlName = "TianDiZhanJiStoryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiZhanJiStoryUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiZhanJiMainUILayer",
			m_attachPath = "./Root/Main/Challenge",
			m_ctrlName = "TianDiZhanJiChallengeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiZhanJiChallengeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiZhanJiMainUILayer",
			m_attachPath = "./Root/Main/TopGroup",
			m_ctrlName = "PlayerCurrencyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController")
		}
	};

	public static int CurrencyItemId = 400020167;

	public const string ParamKeyUIType = "UIType";

	public const string ParamKeyLevelId = "LevelId";

	public const string ParamKeyLevelOption = "LevelOption";

	public const string ParamKeyAffixIds = "AffixIds";

	public UIType currUIType => m_currUIType;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TianDiZhanJiUITask StartTask(UIIntent p1, Action p2 = null, UIType p3 = UIType.Home, int p4 = -1, int p5 = 0, IEnumerable<int> p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(TianDiZhanJiUITask).Name);
		uIIntentReturnable.SetParam("UIType", p3);
		uIIntentReturnable.SetParam("LevelId", p4);
		uIIntentReturnable.SetParam("LevelOption", p5);
		uIIntentReturnable.SetParam("AffixIds", p6);
		TianDiZhanJiUITask tianDiZhanJiUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2) as TianDiZhanJiUITask;
		if (tianDiZhanJiUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(TianDiZhanJiUITask).Name);
		}
		return tianDiZhanJiUITask;
	}

	public TianDiZhanJiUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			Pause();
			ReturnPrevUITask();
			return false;
		}
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			Pause();
			ReturnPrevUITask();
			return false;
		}
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			Pause();
			ReturnPrevUITask();
			return false;
		}
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_currUIType = uIIntentCustom.GetStructParam<UIType>("UIType");
		m_challengeLevelCtx.m_levelId = uIIntentCustom.GetStructParam<int>("LevelId");
		int structParam = uIIntentCustom.GetStructParam<int>("LevelOption");
		m_challengeLevelCtx.m_level = structParam;
		IEnumerable<int> classParam = uIIntentCustom.GetClassParam<IEnumerable<int>>("AffixIds");
		if (classParam != null)
		{
			m_challengeLevelCtx.m_affixIds.Clear();
			m_challengeLevelCtx.m_affixIds.AddRange(classParam);
		}
		m_retryCompleteMissionCounter = 0;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanShenJie");
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024xpd(OnEventAcceptMission);
		m_playerContext.GamePlayer._0024zpd(OnEventMissionCompleteWait);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024Xpd(OnEventAcceptMission);
		m_playerContext.GamePlayer._0024Zpd(OnEventMissionCompleteWait);
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as TianDiZhanJiMainUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_returnBtn", OnReturnBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		}
		m_homeCtrl = m_uiCtrlArray[1] as TianDiZhanJiHomeUIController;
		if ((bool)m_homeCtrl)
		{
			m_homeCtrl.SetButtonClickListener("m_ruShiBtn", OnHomeRuShiBtnClick);
			m_homeCtrl.SetButtonClickListener("m_duoMoBtn", OnHomeDuoMoBtnClick);
			m_homeCtrl.SetButtonClickListener("m_summonBtn", OnHomeSummonBtnClick);
			m_homeCtrl.SetButtonClickListener("m_storeBtn", OnHomeStoreBtnClick);
			m_homeCtrl.SetButtonClickListener("m_scoreBtn", OnHomeScoreRankBtnClick);
		}
		m_storyCtrl = m_uiCtrlArray[2] as TianDiZhanJiStoryUIController;
		if ((bool)m_storyCtrl)
		{
			if ((bool)m_mainCtrl)
			{
				m_storyCtrl.m_topCanvasGroup = m_mainCtrl.m_topCanvasGroup;
			}
			m_storyCtrl.EventOnNpcInteractive += OnEventStoryNpcInteractive;
			m_storyCtrl.EventOnTransfer += OnEventStoryTransfer;
			m_storyCtrl.EventOnGetMissionReward += OnEventStoryMissionCompleteGetReward;
			m_storyCtrl.EventOnReview += OnEventStoryReview;
		}
		m_challengeCtrl = m_uiCtrlArray[3] as TianDiZhanJiChallengeUIController;
		if ((bool)m_challengeCtrl)
		{
			m_challengeCtrl.SetButtonClickListener("m_storeBtn", OnHomeStoreBtnClick);
			m_challengeCtrl.EventOnEnterBattle += OnChallengeEnterBattleBtnClick;
			m_challengeCtrl.EventOnSweep += OnChallengeSweepBtnClick;
			m_challengeCtrl.EventOnSelectLevelId += OnChallengeSelectLevel;
			m_challengeCtrl.EventOnClickAffix += OnClickAffixOption;
			m_challengeCtrl.EventOnClickLevelOption += OnClickLevelOption;
		}
		m_mainUICurrencyCtrl = m_uiCtrlArray[4] as PlayerCurrencyUIController;
		if ((bool)m_mainUICurrencyCtrl)
		{
			m_mainUICurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_mainUICurrencyCtrl.m_belongTask = this;
		}
	}

	private void RemoveUIEventListener()
	{
		_ = (bool)m_mainCtrl;
		_ = (bool)m_homeCtrl;
		if ((bool)m_storyCtrl)
		{
			m_storyCtrl.EventOnNpcInteractive -= OnEventStoryNpcInteractive;
			m_storyCtrl.EventOnTransfer -= OnEventStoryTransfer;
			m_storyCtrl.EventOnGetMissionReward -= OnEventStoryMissionCompleteGetReward;
			m_storyCtrl.EventOnReview -= OnEventStoryReview;
		}
		if ((bool)m_challengeCtrl)
		{
			m_challengeCtrl.EventOnEnterBattle -= OnChallengeEnterBattleBtnClick;
			m_challengeCtrl.EventOnSweep -= OnChallengeSweepBtnClick;
			m_challengeCtrl.EventOnSelectLevelId -= OnChallengeSelectLevel;
			m_challengeCtrl.EventOnClickAffix -= OnClickAffixOption;
			m_challengeCtrl.EventOnClickLevelOption -= OnClickLevelOption;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			if (m_currUIType == UIType.Home)
			{
				PlayUIProcess(m_homeCtrl.GetUIProcess(p1: true));
			}
			m_storyCtrl.InitView();
		}
		m_mainUICurrencyCtrl.UpdatePlayerResource();
		m_mainCtrl.RefreshView(m_currUIType);
		m_homeCtrl.SetActiveSafely(m_currUIType == UIType.Home);
		m_storyCtrl.SetActiveSafely(m_currUIType == UIType.Story);
		m_challengeCtrl.SetActiveSafely(m_currUIType == UIType.Challenge);
		switch (m_currUIType)
		{
		case UIType.Home:
			m_homeCtrl.RefreshView();
			break;
		case UIType.Story:
			m_storyCtrl.RefreshView();
			CheckAndPlayEndVideo();
			CheckAndPlayStartVideo();
			break;
		case UIType.Challenge:
			TianDiZhanJiUtils.TryRemoveChallengeRedPoint();
			m_challengeCtrl.RefreshView(TianDiZhanJiUtils.GetEntryConf(), m_challengeLevelCtx.m_levelId, m_challengeLevelCtx.m_level, m_challengeLevelCtx.m_affixIds);
			break;
		}
		TianDiZhanJiUtils.UpdateRedPoint();
	}

	private void OnReturnBtnClick(UIControllerBase p1)
	{
		if (m_currUIType == UIType.Story)
		{
			m_currUIType = UIType.Home;
			UpdateIntent();
			UpdateView();
			return;
		}
		if (m_currUIType == UIType.Challenge)
		{
			m_currUIType = UIType.Home;
			UpdateIntent();
			UpdateView();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false));
		PlayUIProcess(m_homeCtrl.GetUIProcess(p1: false));
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TianDiZhanJi);
	}

	private void OnHomeRuShiBtnClick(UIControllerBase p1)
	{
		m_currUIType = UIType.Story;
		UpdateIntent();
		UpdateView();
	}

	private void OnHomeDuoMoBtnClick(UIControllerBase p1)
	{
		if (TianDiZhanJiUtils.IsChallengeModeUnlocked(p1: true))
		{
			m_currUIType = UIType.Challenge;
			UpdateIntent();
			UpdateView();
		}
	}

	private void OnHomeSummonBtnClick(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterSelect))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_TianDiZhanJi);
			if (activityInfo != null && OperateActivityUIUtil.IsActivityOpen(activityInfo) && activityInfo._0024Fke() != null && activityInfo._0024Fke().OperationalActivityParms.Count > 0)
			{
				SelectCardUITask.StartTask(CurrentIntent, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
				}, activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2);
			}
			else
			{
				SelectCardUITask.StartTask(CurrentIntent, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
				});
			}
		});
	}

	private void OnHomeStoreBtnClick(UIControllerBase p1)
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			return;
		}
		int activityID = entryConf.ActivityID;
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(activityID);
		if (!storeId.HasValue)
		{
			Debug.LogError("TianDiZhanJiActivity storeId is null ! ActivityId=" + activityID);
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
		});
	}

	private void OnHomeScoreRankBtnClick(UIControllerBase p1)
	{
		if (!TianDiZhanJiUtils.IsChallengeModeUnlocked(p1: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiOpenRankAfterUnlockChallengeMode);
			return;
		}
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_TianDiZhanJiTotalScore, GameStaticVar.gamePlayer._0024PeD(), null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnEventStoryTransfer(int p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if ((bool)m_storyCtrl)
			{
				m_storyCtrl.DoTransfer(p1);
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
	}

	private void OnEventStoryNpcInteractive(int p1)
	{
		if (!TianDiZhanJiUtils.CanStartStoryWaypointEvent(p1))
		{
			return;
		}
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryNpcInteractive get ConfigDataTianDiZhanJiEntryInfo = null");
			return;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryNpcInteractive get ConfigDataUnrealSeaInfo failed. ID={0}", p1);
		}
		else if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			StartStoryNpcDialog(p1, entryConf, configDataUnrealSeaInfo, OnStoryNpcDialogComplete);
		}
		else if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			StartStoryNpcBattle(p1, entryConf, configDataUnrealSeaInfo);
		}
		else if (configDataUnrealSeaInfo.TreasureBoxSectionId != 0)
		{
			StartStoryNpcTreasureBox(p1, entryConf, configDataUnrealSeaInfo, OnStoryNpcTreasureBoxComplete);
		}
		else
		{
			OnStoryNpcInteractiveComplete(p1);
		}
	}

	private void OnStoryNpcInteractiveComplete(int p1)
	{
		if ((bool)m_storyCtrl)
		{
			m_storyCtrl.CompleteWaypointEvent(p1);
			m_storyCtrl.RefreshMission();
		}
		CheckAndPlayEndVideo();
	}

	private void OnStoryNpcDialogComplete(int p1)
	{
		OnStoryNpcInteractiveComplete(p1);
	}

	private void OnStoryNpcTreasureBoxComplete(int p1)
	{
		OnStoryNpcInteractiveComplete(p1);
	}

	private void OnEventStoryReview(int p1)
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryReview get ConfigDataTianDiZhanJiEntryInfo = null");
			return;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryReview get ConfigDataUnrealSeaInfo failed. ID={0}", p1);
		}
		else if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			StartStoryNpcDialog(p1, entryConf, configDataUnrealSeaInfo, null);
		}
		else if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			StartStoryNpcBattle(p1, entryConf, configDataUnrealSeaInfo);
		}
	}

	private void OnEventStoryMissionCompleteGetReward(ILBGamePlayerProcessingMissionBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = p1._0024Hje();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, num, p3: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase p2 = m_playerContext.GamePlayer._0024oyD(num);
		if (GameStaticVar.gamePlayer._0024pYD(p2))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattlePassBagFullTip));
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(num);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task p3) =>
		{
			OnMissionCompletedConfirmAck(p3, p1);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task p1, ILBGamePlayerProcessingMissionBase p2)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("[TianDiZhanJi]MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("[TianDiZhanJi]MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			m_retryCompleteMissionCounter = 0;
			if ((bool)m_storyCtrl)
			{
				m_storyCtrl.ShowMissionComplete(p2, p2: true);
			}
		}
		else if (m_retryCompleteMissionCounter++ < 3 && (bool)m_storyCtrl)
		{
			m_storyCtrl.RefreshMission();
		}
	}

	private void OnChallengeEnterBattleBtnClick()
	{
		Debug.Log("Click TianDiZhanJi Battle Button ", m_challengeLevelCtx.ToString());
		int levelId = m_challengeLevelCtx.m_levelId;
		int level = m_challengeLevelCtx.m_level;
		List<int> affixIds = m_challengeLevelCtx.m_affixIds;
		if (GameStaticVar.gamePlayer._0024ZCe(levelId, level, affixIds, out var p))
		{
			TianDiZhanJiChallengeBattleStartNetTask netTask = new TianDiZhanJiChallengeBattleStartNetTask(levelId, level, affixIds);
			netTask.Send((TianDiZhanJiChallengeBattleStartNetTask tianDiZhanJiChallengeBattleStartNetTask) =>
			{
				if (netTask.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(netTask.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					int value = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(levelId).Battle.Where((IntPair intPair) => intPair.Key == level).First().Value;
					BattleResultTianDiZhanJi.RegisterPrevIntentUIOnBattleFinish((m_currIntent as UIIntentReturnable).PrevTaskIntent);
					Singleton<BattleManager>.Instance.StartBattle(value);
				}
			});
			return;
		}
		Debug.LogError("cant start tiandizhanji challenge battle", levelId, level, affixIds);
		TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
		if (p == 2005)
		{
			BuyEnergyUITask.StartUITask();
		}
	}

	private void OnChallengeSweepBtnClick()
	{
		int levelId = m_challengeLevelCtx.m_levelId;
		if (GameStaticVar.gamePlayer._0024ade(levelId, out var p))
		{
			TianDiZhanJiChallengeSweepNetTask netTask = new TianDiZhanJiChallengeSweepNetTask(levelId);
			netTask.Send((TianDiZhanJiChallengeSweepNetTask tianDiZhanJiChallengeSweepNetTask) =>
			{
				if (netTask.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(netTask.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					m_challengeCtrl.UpdateCurrencyCount();
					ShowRewardUITask.StartUITask(netTask.Rewards);
				}
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			if (p == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
		}
	}

	private void OnChallengeSelectLevel(int p1)
	{
		if (TianDiZhanJiUtils.IsChanllengeLevelUnlock(p1))
		{
			m_challengeLevelCtx.m_levelId = p1;
			m_challengeLevelCtx.m_level = GetDefaultLevelOption(p1);
			m_challengeLevelCtx.m_affixIds.Clear();
			m_challengeCtrl.SelectLevel(p1, m_challengeLevelCtx.m_level);
			SaveSelectedChallengeLevel();
			UpdateIntent();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiChallengeLockTip);
		}
	}

	private void OnClickLevelOption(int p1)
	{
		m_challengeLevelCtx.m_level = p1;
		m_challengeCtrl.SelectLevelOption(p1);
		UpdateIntent();
	}

	private void OnClickAffixOption(int p1)
	{
		if (m_challengeLevelCtx.m_affixIds.Contains(p1))
		{
			m_challengeLevelCtx.m_affixIds.Remove(p1);
			m_challengeCtrl.UnselectAffixOption(p1);
		}
		else
		{
			m_challengeLevelCtx.m_affixIds.Add(p1);
			m_challengeCtrl.SelectAffixOption(p1);
		}
		UpdateIntent();
	}

	private void OnBagItemChange()
	{
		m_challengeCtrl.UpdateCurrencyCount();
	}

	private void OnEventAcceptMission(ILBGamePlayerProcessingMissionBase p1, bool p2)
	{
		Debug.Log($"[TianDiZhanJi]TianDiZhanJiUITask.OnEventAcceptMission syncToClient = {p2}");
		if (p2 && (bool)m_storyCtrl)
		{
			m_storyCtrl.HandleMissionUpdate(p1);
		}
	}

	private void OnEventMissionCompleteWait(ILBGamePlayerProcessingMissionBase p1)
	{
		Debug.Log($"[TianDiZhanJi]TianDiZhanJiUITask.OnEventMissionCompleteWait");
		if ((bool)m_storyCtrl)
		{
			m_storyCtrl.HandleMissionUpdate(p1);
		}
	}

	private void CheckAndPlayStartVideo()
	{
		int activityId = TianDiZhanJiUtils.GetActivityId();
		if (!TianDiZhanJiUtils.HasRecord(activityId, m_openVideo))
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_openVideo);
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, CheckAndPlayEndVideo);
				TianDiZhanJiUtils.AddRecord(activityId, m_openVideo);
			}
		}
	}

	private void CheckAndPlayEndVideo()
	{
		int activityId = TianDiZhanJiUtils.GetActivityId();
		if (TianDiZhanJiUtils.IsStoryModeCompleted() && TianDiZhanJiUtils.HasRecord(activityId, m_openVideo) && !TianDiZhanJiUtils.HasRecord(activityId, m_closeVideo))
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_closeVideo);
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
				TianDiZhanJiUtils.AddRecord(activityId, m_closeVideo);
			}
		}
	}

	private void UpdateData()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf != null)
		{
			if (m_challengeLevelCtx.m_levelId <= 0 || !entryConf.ChallengeLevelIds.Contains(m_challengeLevelCtx.m_levelId))
			{
				m_challengeLevelCtx.m_levelId = GetSelectedChallengeLevel();
				m_challengeLevelCtx.m_level = GetDefaultLevelOption(m_challengeLevelCtx.m_levelId);
			}
			SaveSelectedChallengeLevel();
			UpdateCurrencyId(entryConf.ActivityID);
		}
	}

	private void UpdateCurrencyId(int p1)
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p1);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("TianDiZhanJiActivity storeId is null ! ActivityId=" + p1);
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogError("TianDiZhanJiActivity storeInfo is null !!!" + recycleStoreInstanceId);
		}
		else if (exchangeStore.Conf != null && exchangeStore.Conf.ItemCurrencyShow.Count > 0)
		{
			CurrencyItemId = exchangeStore.Conf.ItemCurrencyShow.get_Item(0).ItemId;
		}
	}

	private void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1, p2);
	}

	private void UITask_OnLoadAllResCompleted(Type p1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UIUtility.FindUITaskWithType(p1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}

	private int GetDefaultLevelOption(int p1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1);
		int num = GameStaticVar.gamePlayer._0024wjD();
		for (int num2 = configDataTianDiZhanJiChallengeLevelInfo.Battle.Count - 1; num2 >= 0; num2--)
		{
			int key = configDataTianDiZhanJiChallengeLevelInfo.Battle.get_Item(num2).Key;
			if (key <= num)
			{
				return key;
			}
		}
		return configDataTianDiZhanJiChallengeLevelInfo.Battle.get_Item(0).Key;
	}

	private void UpdateIntent()
	{
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		obj.SetParam("UIType", m_currUIType);
		obj.SetParam("LevelId", m_challengeLevelCtx.m_levelId);
		obj.SetParam("LevelOption", m_challengeLevelCtx.m_level);
		obj.SetParam("AffixIds", m_challengeLevelCtx.m_affixIds);
	}

	private void StartStoryNpcDialog(int p1, ConfigDataTianDiZhanJiEntryInfo p2, ConfigDataUnrealSeaInfo p3, Action<int> p4)
	{
		if (p2 == null || p3 == null)
		{
			return;
		}
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p3.DialogSectionId);
		if (configDataUnrealSeaDialogSectionInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask get ConfigDataUnrealSeaDialogSectionInfo = null. ID={0}", p3.DialogSectionId);
		}
		else if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataUnrealSeaDialogSectionInfo.DialogId) != null)
		{
			DialogUITask.StartDialogUITask(configDataUnrealSeaDialogSectionInfo.DialogId, DialogCallType.Normal, (int num) =>
			{
				SendStoryNpcDialogMsg(p1, p2.ActivityID, p3.DialogSectionId, p4);
			});
		}
		else
		{
			SendStoryNpcDialogMsg(p1, p2.ActivityID, p3.DialogSectionId, p4);
		}
	}

	private void SendStoryNpcDialogMsg(int p1, int p2, int p3, Action<int> p4)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(p2, p3);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = (int num, int p5, List<BagItem> list) =>
		{
			if (num != 0)
			{
				TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			}
			else
			{
				Action action = () =>
				{
					ConfigDataCutInVideo configDataCutInVideo = null;
					ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p5);
					if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
					{
						configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
					}
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
						{
							if (p4 != null)
							{
								p4(p1);
							}
						});
					}
					else if (p4 != null)
					{
						p4(p1);
					}
				};
				if (list != null && list.Count > 0)
				{
					ShowRewardUITask.StartUITask(list, p2: false, action);
				}
				else
				{
					action();
				}
			}
		};
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void StartStoryNpcBattle(int p1, ConfigDataTianDiZhanJiEntryInfo p2, ConfigDataUnrealSeaInfo p3)
	{
		if (p2 == null || p3 == null)
		{
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p3.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask get ConfigDataUnrealSeaBattleSectionInfo = null. ID={0}", p3.BattleSectionId);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		if (configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask get ConfigDataUnrealSeaLevelInfo = null. ID={0}", configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		}
		else if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, configDataUnrealSeaLevelInfo.BattleSceneId))
		{
			int num = (m_playerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.EnergySuccess : configDataUnrealSeaLevelInfo.FirstEnergySuccess);
			if (m_playerContext.GamePlayer._0024AJD() < num)
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				UnRealSeaDetailUICtrl.ClearNew(configDataUnrealSeaLevelInfo.BattleSceneId);
				new UnRealSeaBattleReqNetTask(p2.ActivityID, configDataUnrealSeaLevelInfo).Start();
			}
		}
	}

	private void StartStoryNpcTreasureBox(int p1, ConfigDataTianDiZhanJiEntryInfo p2, ConfigDataUnrealSeaInfo p3, Action<int> p4)
	{
		if (p2 == null || p3 == null)
		{
			return;
		}
		new TianDiZhanJiTreasureBoxReqNetTask(p2.ActivityID, p3.TreasureBoxSectionId).Send((TianDiZhanJiTreasureBoxReqNetTask tianDiZhanJiTreasureBoxReqNetTask) =>
		{
			if (tianDiZhanJiTreasureBoxReqNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(tianDiZhanJiTreasureBoxReqNetTask.Rewards, p2: false, () =>
				{
					if (p4 != null)
					{
						p4(p1);
					}
				});
			}
		});
	}

	private void SaveSelectedChallengeLevel()
	{
		LocalUserConfig.Instance.Data.TianDiZhanJiChallengeSelectedLevel = m_challengeLevelCtx.m_levelId;
		LocalUserConfig.Instance.Save();
	}

	private int GetSelectedChallengeLevel()
	{
		int tianDiZhanJiChallengeSelectedLevel = LocalUserConfig.Instance.Data.TianDiZhanJiChallengeSelectedLevel;
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf.ChallengeLevelIds.Contains(tianDiZhanJiChallengeSelectedLevel))
		{
			return tianDiZhanJiChallengeSelectedLevel;
		}
		return entryConf.ChallengeLevelIds.get_Item(0);
	}
}
