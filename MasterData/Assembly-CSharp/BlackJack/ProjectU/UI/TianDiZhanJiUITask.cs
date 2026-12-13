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
				.Append(string.Join(", ", m_affixIds.Select((int num) => num.ToString()).ToArray()));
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

	public static TianDiZhanJiUITask StartTask(UIIntent _1, Action _1 = null, UIType _1 = UIType.Home, int _1 = -1, int _1 = 0, IEnumerable<int> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TianDiZhanJiUITask).Name);
		uIIntentReturnable.SetParam("UIType", _1);
		uIIntentReturnable.SetParam("LevelId", _1);
		uIIntentReturnable.SetParam("LevelOption", _1);
		uIIntentReturnable.SetParam("AffixIds", _1);
		TianDiZhanJiUITask tianDiZhanJiUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as TianDiZhanJiUITask;
		if (tianDiZhanJiUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(TianDiZhanJiUITask).Name);
		}
		return tianDiZhanJiUITask;
	}

	public TianDiZhanJiUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			Pause();
			ReturnPrevUITask();
			return false;
		}
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			Pause();
			ReturnPrevUITask();
			return false;
		}
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			Pause();
			ReturnPrevUITask();
			return false;
		}
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024vod(OnEventAcceptMission);
		m_playerContext.GamePlayer._0024xod(OnEventMissionCompleteWait);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024Vod(OnEventAcceptMission);
		m_playerContext.GamePlayer._0024Xod(OnEventMissionCompleteWait);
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			if (m_currUIType == UIType.Home)
			{
				PlayUIProcess(m_homeCtrl.GetUIProcess(_1: true));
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

	private void OnReturnBtnClick(UIControllerBase _1)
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
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false));
		PlayUIProcess(m_homeCtrl.GetUIProcess(_1: false));
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TianDiZhanJi);
	}

	private void OnHomeRuShiBtnClick(UIControllerBase _1)
	{
		m_currUIType = UIType.Story;
		UpdateIntent();
		UpdateView();
	}

	private void OnHomeDuoMoBtnClick(UIControllerBase _1)
	{
		if (TianDiZhanJiUtils.IsChallengeModeUnlocked(_1: true))
		{
			m_currUIType = UIType.Challenge;
			UpdateIntent();
			UpdateView();
		}
	}

	private void OnHomeSummonBtnClick(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterSelect))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_TianDiZhanJi);
			if (activityInfo != null && OperateActivityUIUtil.IsActivityOpen(activityInfo) && activityInfo._0024QIe() != null && activityInfo._0024QIe().OperationalActivityParms.Count > 0)
			{
				SelectCardUITask.StartTask(CurrentIntent, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
				}, activityInfo._0024QIe().OperationalActivityParms.get_Item(0).P2);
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

	private void OnHomeStoreBtnClick(UIControllerBase _1)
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

	private void OnHomeScoreRankBtnClick(UIControllerBase _1)
	{
		if (!TianDiZhanJiUtils.IsChallengeModeUnlocked(_1: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiOpenRankAfterUnlockChallengeMode);
			return;
		}
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_TianDiZhanJiTotalScore, GameStaticVar.gamePlayer._0024NdD(), null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnEventStoryTransfer(int _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if ((bool)m_storyCtrl)
			{
				m_storyCtrl.DoTransfer(_1);
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
	}

	private void OnEventStoryNpcInteractive(int _1)
	{
		if (!TianDiZhanJiUtils.CanStartStoryWaypointEvent(_1))
		{
			return;
		}
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryNpcInteractive get ConfigDataTianDiZhanJiEntryInfo = null");
			return;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryNpcInteractive get ConfigDataUnrealSeaInfo failed. ID={0}", _1);
		}
		else if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			StartStoryNpcDialog(_1, entryConf, configDataUnrealSeaInfo, OnStoryNpcDialogComplete);
		}
		else if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			StartStoryNpcBattle(_1, entryConf, configDataUnrealSeaInfo);
		}
		else if (configDataUnrealSeaInfo.TreasureBoxSectionId != 0)
		{
			StartStoryNpcTreasureBox(_1, entryConf, configDataUnrealSeaInfo, OnStoryNpcTreasureBoxComplete);
		}
		else
		{
			OnStoryNpcInteractiveComplete(_1);
		}
	}

	private void OnStoryNpcInteractiveComplete(int _1)
	{
		if ((bool)m_storyCtrl)
		{
			m_storyCtrl.CompleteWaypointEvent(_1);
			m_storyCtrl.RefreshMission();
		}
		CheckAndPlayEndVideo();
	}

	private void OnStoryNpcDialogComplete(int _1)
	{
		OnStoryNpcInteractiveComplete(_1);
	}

	private void OnStoryNpcTreasureBoxComplete(int _1)
	{
		OnStoryNpcInteractiveComplete(_1);
	}

	private void OnEventStoryReview(int _1)
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryReview get ConfigDataTianDiZhanJiEntryInfo = null");
			return;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask.OnEventStoryReview get ConfigDataUnrealSeaInfo failed. ID={0}", _1);
		}
		else if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			StartStoryNpcDialog(_1, entryConf, configDataUnrealSeaInfo, null);
		}
		else if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			StartStoryNpcBattle(_1, entryConf, configDataUnrealSeaInfo);
		}
	}

	private void OnEventStoryMissionCompleteGetReward(ILBGamePlayerProcessingMissionBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024SHe();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, num, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024mxD(num);
		if (GameStaticVar.gamePlayer._0024nXD(iLBGamePlayerProcessingMissionBase))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattlePassBagFullTip));
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(num);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			OnMissionCompletedConfirmAck(task, _1);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task _1, ILBGamePlayerProcessingMissionBase _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
				m_storyCtrl.ShowMissionComplete(_1, _1: true);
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
		if (GameStaticVar.gamePlayer._0024XBe(levelId, level, affixIds, out var ))
		{
			TianDiZhanJiChallengeBattleStartNetTask netTask = new TianDiZhanJiChallengeBattleStartNetTask(levelId, level, affixIds);
			netTask.Send(delegate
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
		TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
		if ( == 2005)
		{
			BuyEnergyUITask.StartUITask();
		}
	}

	private void OnChallengeSweepBtnClick()
	{
		int levelId = m_challengeLevelCtx.m_levelId;
		if (GameStaticVar.gamePlayer._0024yBe(levelId, out var ))
		{
			TianDiZhanJiChallengeSweepNetTask netTask = new TianDiZhanJiChallengeSweepNetTask(levelId);
			netTask.Send(delegate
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
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			if ( == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
		}
	}

	private void OnChallengeSelectLevel(int _1)
	{
		if (TianDiZhanJiUtils.IsChanllengeLevelUnlock(_1))
		{
			m_challengeLevelCtx.m_levelId = _1;
			m_challengeLevelCtx.m_level = GetDefaultLevelOption(_1);
			m_challengeLevelCtx.m_affixIds.Clear();
			m_challengeCtrl.SelectLevel(_1, m_challengeLevelCtx.m_level);
			SaveSelectedChallengeLevel();
			UpdateIntent();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiChallengeLockTip);
		}
	}

	private void OnClickLevelOption(int _1)
	{
		m_challengeLevelCtx.m_level = _1;
		m_challengeCtrl.SelectLevelOption(_1);
		UpdateIntent();
	}

	private void OnClickAffixOption(int _1)
	{
		if (m_challengeLevelCtx.m_affixIds.Contains(_1))
		{
			m_challengeLevelCtx.m_affixIds.Remove(_1);
			m_challengeCtrl.UnselectAffixOption(_1);
		}
		else
		{
			m_challengeLevelCtx.m_affixIds.Add(_1);
			m_challengeCtrl.SelectAffixOption(_1);
		}
		UpdateIntent();
	}

	private void OnBagItemChange()
	{
		m_challengeCtrl.UpdateCurrencyCount();
	}

	private void OnEventAcceptMission(ILBGamePlayerProcessingMissionBase _1, bool _1)
	{
		Debug.Log($"[TianDiZhanJi]TianDiZhanJiUITask.OnEventAcceptMission syncToClient = {_1}");
		if (_1 && (bool)m_storyCtrl)
		{
			m_storyCtrl.HandleMissionUpdate(_1);
		}
	}

	private void OnEventMissionCompleteWait(ILBGamePlayerProcessingMissionBase _1)
	{
		Debug.Log($"[TianDiZhanJi]TianDiZhanJiUITask.OnEventMissionCompleteWait");
		if ((bool)m_storyCtrl)
		{
			m_storyCtrl.HandleMissionUpdate(_1);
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

	private void UpdateCurrencyId(int _1)
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(_1);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("TianDiZhanJiActivity storeId is null ! ActivityId=" + _1);
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogError("TianDiZhanJiActivity storeInfo is null !!!" + recycleStoreInstanceId);
		}
		else if (exchangeStore.Conf != null && exchangeStore.Conf.ItemCurrencyShow.Count > 0)
		{
			CurrencyItemId = exchangeStore.Conf.ItemCurrencyShow.get_Item(0).ItemId;
		}
	}

	private void StartShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1, _1);
	}

	private void UITask_OnLoadAllResCompleted(Type _1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UIUtility.FindUITaskWithType(_1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}

	private int GetDefaultLevelOption(int _1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		int num = GameStaticVar.gamePlayer._0024uiD();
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

	private void StartStoryNpcDialog(int _1, ConfigDataTianDiZhanJiEntryInfo _1, ConfigDataUnrealSeaInfo _1, Action<int> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.DialogSectionId);
		if (configDataUnrealSeaDialogSectionInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask get ConfigDataUnrealSeaDialogSectionInfo = null. ID={0}", _1.DialogSectionId);
		}
		else if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataUnrealSeaDialogSectionInfo.DialogId) != null)
		{
			DialogUITask.StartDialogUITask(configDataUnrealSeaDialogSectionInfo.DialogId, DialogCallType.Normal, delegate
			{
				SendStoryNpcDialogMsg(_1, _1.ActivityID, _1.DialogSectionId, _1);
			});
		}
		else
		{
			SendStoryNpcDialogMsg(_1, _1.ActivityID, _1.DialogSectionId, _1);
		}
	}

	private void SendStoryNpcDialogMsg(int _1, int _1, int _1, Action<int> _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(_1, _1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = (int num, int num2, List<BagItem> list) =>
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
					ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(num2);
					if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
					{
						configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
					}
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
						{
							if (_1 != null)
							{
								_1(_1);
							}
						});
					}
					else if (_1 != null)
					{
						_1(_1);
					}
				};
				if (list != null && list.Count > 0)
				{
					ShowRewardUITask.StartUITask(list, _1: false, action);
				}
				else
				{
					action();
				}
			}
		};
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void StartStoryNpcBattle(int _1, ConfigDataTianDiZhanJiEntryInfo _1, ConfigDataUnrealSeaInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask get ConfigDataUnrealSeaBattleSectionInfo = null. ID={0}", _1.BattleSectionId);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		if (configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiUITask get ConfigDataUnrealSeaLevelInfo = null. ID={0}", configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		}
		else if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, configDataUnrealSeaLevelInfo.BattleSceneId))
		{
			int num = (m_playerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.EnergySuccess : configDataUnrealSeaLevelInfo.FirstEnergySuccess);
			if (m_playerContext.GamePlayer._0024YiD() < num)
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				UnRealSeaDetailUICtrl.ClearNew(configDataUnrealSeaLevelInfo.BattleSceneId);
				new UnRealSeaBattleReqNetTask(_1.ActivityID, configDataUnrealSeaLevelInfo).Start();
			}
		}
	}

	private void StartStoryNpcTreasureBox(int _1, ConfigDataTianDiZhanJiEntryInfo _1, ConfigDataUnrealSeaInfo _1, Action<int> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		new TianDiZhanJiTreasureBoxReqNetTask(_1.ActivityID, _1.TreasureBoxSectionId).Send((TianDiZhanJiTreasureBoxReqNetTask tianDiZhanJiTreasureBoxReqNetTask) =>
		{
			if (tianDiZhanJiTreasureBoxReqNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(tianDiZhanJiTreasureBoxReqNetTask.Rewards, _1: false, () =>
				{
					if (_1 != null)
					{
						_1(_1);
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
