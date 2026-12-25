using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BuddhaUITask(string p1) : UITask(typeof(BuddhaUITask).Name)
{
	private BuddhaUIController m_mainCtrl;

	private BuddhaParameterComp m_parameter;

	private BuddhaAffixTipUIController m_affixTipCtrl;

	private int m_curLevelId;

	private ConfigDataBuddhaAffixLevelInfo m_curLevelInfo;

	private static int m_lastChallengLevel = 0;

	private static string m_lastUserId;

	private static string m_sLevel = "level";

	private static string m_sChangeAffix = "changeaffix";

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BuddhaUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/FuTuTa/FuTuTaUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "BuddhaUIController",
			m_attachLayerName = "BuddhaUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuddhaUIController")
		}
	};

	public int curLevelId
	{
		get
		{
			return m_curLevelId;
		}
		set
		{
			m_curLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(value);
			m_curLevelId = value;
			if (m_curLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				lastChallengLevel = m_curLevelId;
			}
		}
	}

	public static int lastChallengLevel
	{
		get
		{
			if (m_lastUserId == GameStaticVar.gamePlayer._0024qkD())
			{
				return m_lastChallengLevel;
			}
			return 0;
		}
		set
		{
			m_lastChallengLevel = value;
			m_lastUserId = GameStaticVar.gamePlayer._0024qkD();
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static BuddhaUITask StartTask(int p1 = 1, UIIntent p2 = null, Action p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(BuddhaUITask).Name);
		uIIntentReturnable.SetParam(m_sLevel, p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3, p4) as BuddhaUITask;
	}

	public static void StartTaskFromActivity(int p1, UIIntent p2 = null, Action p3 = null, Action<bool> p4 = null)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		int num = (OperateActivityUIUtil.IsValidActivity(activityInfo) ? ((activityInfo._0024Fke().OperationalActivityParms != null && activityInfo._0024Fke().OperationalActivityParms.Count > 0) ? activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1 : 0) : 0);
		if (num <= 0)
		{
			Debug.LogError($"浮屠城 StartTaskFromActivity 运营活动没开或者运营活动没有配置浮屠城ID, activityId={p1},buddhaId={num}");
		}
		else
		{
			StartTaskFromBuddhaId(num, p2, p3, p4);
		}
	}

	public static void StartTaskFromBuddhaId(int p1, UIIntent p2 = null, Action p3 = null, Action<bool> p4 = null)
	{
		Debug.Log("buddha StartTaskFromBuddhaId buddhaId=" + p1);
		int dailyLevelId = BuddhaUIUtil.GetDailyLevelId(p1);
		int p5;
		if ((BuddhaUIUtil.GetLevelRewardHighestScore(dailyLevelId) <= BuddhaUIUtil.GetLevelHighestDifficultyScore(dailyLevelId)) | !BuddhaUIUtil.HaveDailyLevel(p1))
		{
			p5 = ((lastChallengLevel > 0) ? lastChallengLevel : BuddhaUIUtil.GetFirstChanllengeLevelId(p1));
		}
		else
		{
			p5 = dailyLevelId;
		}
		StartTask(p5, p2, p3, p4);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetPipeLineCtx();
		InitPipeline(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnStop();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BuddhaUIController;
		m_parameter = m_mainCtrl.transform.GetComponent<BuddhaParameterComp>();
		m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_daliyBtn", OnDaliyBtnClick);
		m_mainCtrl.SetButtonClickListener("m_challengeBtn", OnChallengeBtnClick);
		m_mainCtrl.SetButtonClickListener("m_chapterInfoBtn", OnChapterInfoBtnClick);
		m_mainCtrl.SetButtonClickListener("m_achBtn", OnAchBtnClick);
		m_mainCtrl.SetButtonClickListener("m_shopBtn", OnShopBtnClick);
		m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankBtnClick);
		m_mainCtrl.SetButtonClickListener("m_resetBtn", OnResetBtnClick);
		m_mainCtrl.SetButtonClickListener("m_battleBtn", OnBattleBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_equipButton", OnEquipCb);
		m_mainCtrl.EventOnSelectChallengeLevel += OnEventSelectChallengLevel;
		m_mainCtrl.EventOnOpenItemGetPathTask += OnEventOpenItemGetPathTask;
		m_mainCtrl.EventOnAffixItemClick += OnEventAffixItemClick;
		m_mainCtrl.SetBelongUITask(this);
		m_affixTipCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaAffixTipUIController>(m_mainCtrl.m_affixTipPanel);
		m_affixTipCtrl.EventOnBuyAffixBySupport += BuyAffix;
		m_affixTipCtrl.SetButtonClickListener("m_closeBtn", OnCloseAffixTipPanel);
	}

	protected override void UpdateView()
	{
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		int structParam = uIIntentReturnable.GetStructParam<int>(m_sLevel);
		bool flag = NeedPlayPv(structParam);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EquipSeparatorType buddhaCityEquipType = BuddhaUIUtil.GetBuddhaCityEquipType(structParam);
			if (buddhaCityEquipType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.SendEnterEquipSeparator(buddhaCityEquipType);
			}
			BuddhaUIUtil.SetOpenRedPoint();
			if (flag)
			{
				PlayEnterVideo(structParam);
			}
			else
			{
				PlayUIProcess(m_mainCtrl.CreateShowEffect());
			}
		}
		if (!flag)
		{
			if (m_currPipeLineCtx.IsNeedUpdate(0))
			{
				curLevelId = structParam;
				m_mainCtrl.ShowLevel(curLevelId, m_curLevelInfo.BuddhaId);
			}
			if (m_currPipeLineCtx.IsNeedUpdate(2))
			{
				curLevelId = structParam;
				m_mainCtrl.ChallengeLevelChange(curLevelId);
			}
			if (m_currPipeLineCtx.IsNeedUpdate(1))
			{
				int structParam2 = uIIntentReturnable.GetStructParam<int>(m_sChangeAffix);
				m_mainCtrl.ChangeAffix(curLevelId, structParam2);
			}
			if (m_currPipeLineCtx.IsNeedUpdate(3))
			{
				m_mainCtrl.UpdatePanelInformation(curLevelId);
			}
		}
	}

	private void InitPipeline(UIIntent p1)
	{
		UIIntentCustom obj = p1 as UIIntentCustom;
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		int structParam = obj.GetStructParam<int>(m_sLevel);
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(structParam);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			Debug.LogError($"浮屠城 InitPipeline 错误 关卡Id={structParam}");
		}
		else
		{
			m_currPipeLineCtx.SetUpdateMask(new int[1]);
		}
		if (BuddhaUIUtil.IsNewUI(structParam))
		{
			ConfigDataBuddhaCityInfo buddhaCityConfig = BuddhaUIUtil.GetBuddhaCityConfig(structParam);
			m_layers[0].m_layerResPath = buddhaCityConfig.PrefabPath;
		}
		Debug.Log("buddha InitPipeline levelId=" + structParam);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Buddha);
	}

	private void OnEquipCb(UIControllerBase p1)
	{
		EquipSeparatorType buddhaCityEquipType = BuddhaUIUtil.GetBuddhaCityEquipType(m_curLevelId);
		if (buddhaCityEquipType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(buddhaCityEquipType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnDaliyBtnClick(UIControllerBase p1)
	{
		if (m_curLevelInfo.LevelType != BuddhaLevelType.BuddhaLevelType_Daily)
		{
			int dailyLevelId = BuddhaUIUtil.GetDailyLevelId(m_curLevelInfo.BuddhaId);
			if (dailyLevelId <= 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_NoDailyLevel));
				return;
			}
			Debug.Log("buddha OnDaliyBtnClick dailyId=" + dailyLevelId);
			RefreshBuddhaLevel(dailyLevelId);
		}
	}

	private void OnChallengeBtnClick(UIControllerBase p1)
	{
		if (m_curLevelInfo.LevelType != BuddhaLevelType.BuddhaLevelType_Challenge)
		{
			int p2 = ((lastChallengLevel <= 0) ? BuddhaUIUtil.GetFirstChanllengeLevelId(m_curLevelInfo.BuddhaId) : lastChallengLevel);
			Debug.Log("buddha OnChallengeBtnClick level=" + p2);
			RefreshBuddhaLevel(p2);
		}
	}

	private void OnChapterInfoBtnClick(UIControllerBase p1)
	{
		Debug.Log("BuddhaUITask.OnChapterInfoBtnClick");
		BuddhaMissionInfoUITask.StartBuddhaMissionInfoUITask(m_currIntent, m_curLevelId);
	}

	private void OnAchBtnClick(UIControllerBase p1)
	{
		Debug.Log("BuddhaUITask.OnAchBtnClick");
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo((m_curLevelInfo != null) ? m_curLevelInfo.BuddhaId : 0);
		if (configDataBuddhaCityInfo != null)
		{
			CommonActivityAchievementUITask.StartUITask(m_currIntent, configDataBuddhaCityInfo.BuddhaTaskList);
		}
		else
		{
			Debug.Log("BuddhaUITask.OnAchBtnClick buddhaCnf is null " + m_curLevelId);
		}
	}

	private void OnShopBtnClick(UIControllerBase p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo((m_curLevelInfo != null) ? m_curLevelInfo.BuddhaId : 0);
		int storeId = ((configDataBuddhaCityInfo != null && configDataBuddhaCityInfo.StoreID > 0) ? configDataBuddhaCityInfo.StoreID : 0);
		Debug.Log("BuddhaUITask.OnShopBtnClick storeId=" + storeId);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
			Pause();
		});
	}

	private void OnRankBtnClick(UIControllerBase p1)
	{
		Debug.Log("BuddhaUITask.OnRankBtnClick");
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_BuddhaChallengeScore, m_curLevelInfo.Group, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBattleBtnClick(UIControllerBase p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (!projectUPlayerContext.GamePlayer._0024BJD(m_curLevelInfo.Energy))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(2005);
				return;
			}
			BuddhaBattleStartNetwork buddhaBattleStartNetwork = new BuddhaBattleStartNetwork(curLevelId, m_parameter.GetSelectOurAffixs(), m_parameter.GetSelectEnemyAffixs());
			buddhaBattleStartNetwork.EventOnStop += BattleStartNetworkOnStop;
			buddhaBattleStartNetwork.Start();
		}
	}

	private void BattleStartNetworkOnStop(Task p1)
	{
		BuddhaBattleStartNetwork btask = p1 as BuddhaBattleStartNetwork;
		if (btask == null)
		{
			Debug.LogError($"BattleStartNetworkOnStop networkError {p1.GetType().Name}");
			RefreshBuddhaLevel(curLevelId);
		}
		else if (btask.Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(btask.Result);
			RefreshBuddhaLevel(curLevelId);
		}
		else
		{
			PlayUIProcess(m_mainCtrl.CreateBattleEffect(), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				StartBattle(btask.m_ourAffixIds, btask.m_enemyAffixIds);
			});
		}
	}

	private void StartBattle(List<int> p1, List<int> p2)
	{
		m_mainCtrl.m_battleEffectCtrl.SetActiveSafely(p2: false);
		List<int> p3 = new List<int>(m_parameter.selectAffixIds);
		m_parameter.SetLevelAffixList(m_curLevelInfo.LevelType, m_curLevelInfo.ID, p3);
		Singleton<BattleManager>.Instance.StartBattle(m_curLevelInfo.BattleSceneId, p2: false, p3: true);
	}

	private void OnResetBtnClick(UIControllerBase p1)
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BuddhaTips3);
		m_mainCtrl.ResetSelectAffix(curLevelId);
	}

	private void OnEventSelectChallengLevel(int p1)
	{
		Debug.Log("buddha OnEventSelectChallengLevel level=" + p1);
		if (m_curLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge && lastChallengLevel == p1)
		{
			return;
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && configDataBuddhaAffixLevelInfo != null)
		{
			int prevChallengeLevelId = BuddhaUIUtil.GetPrevChallengeLevelId(p1);
			if (prevChallengeLevelId > 0)
			{
				ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(prevChallengeLevelId);
			}
			bool flag = configDataBuddhaAffixLevelInfo.UnlockMaxScore <= BuddhaUIUtil.GetLevelHighestDifficultyScore(prevChallengeLevelId);
			int unlockMaxScore = configDataBuddhaAffixLevelInfo.UnlockMaxScore;
			if (!((projectUPlayerContext.GamePlayer._0024wjD() >= configDataBuddhaAffixLevelInfo.MinLevel) | flag))
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuddhaTips4), configDataBuddhaAffixLevelInfo.MinLevel, unlockMaxScore));
				return;
			}
			m_currPipeLineCtx.SetUpdateMask(2);
			(m_currIntent as UIIntentReturnable).SetParam(m_sLevel, p1);
			StartUpdatePipeLine();
		}
	}

	private void OnEventOpenItemGetPathTask(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent);
	}

	private void OnCloseAffixTipPanel(UIControllerBase p1)
	{
		PlayUIProcess(m_affixTipCtrl.CreateUIProcess("Close"));
	}

	private void OnEventAffixItemClick(int p1, int p2)
	{
		if (p1 != curLevelId)
		{
			Debug.LogError($"浮屠城 OnEventAffixItemClick 错误 当前关卡={curLevelId}, 参数关卡={p1}, 不相等");
			return;
		}
		_ = GameManager.Instance.PlayerContext;
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
		bool flag = m_parameter.selectAffixIds.Contains(p2);
		bool flag2 = BuddhaUIUtil.IsAffixUnLock(curLevelId, p2);
		if (!flag)
		{
			if (!flag2 && configDataBuddhaAffixInfo != null)
			{
				PlayUIProcess(m_affixTipCtrl.CreateUIProcess("Show"));
				m_affixTipCtrl.ShowAffix(p1, p2, m_parameter);
				return;
			}
			if (m_parameter.ExistMutexAffix(p2))
			{
				m_parameter.ResetMutexSelectAffix(p2);
			}
			int p3 = 0;
			if (!m_parameter.IsAffixCanSelect(p2, out p3))
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
				return;
			}
		}
		(m_currIntent as UIIntentReturnable).SetParam(m_sChangeAffix, p2);
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	private void BuyAffix(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataBuddhaAffixInfo == null)
		{
			return;
		}
		BuddhaUnitInfo buddhaInfo = BuddhaUIUtil.GetBuddhaInfo(m_curLevelId);
		if (buddhaInfo == null || buddhaInfo.SupportPoint < configDataBuddhaAffixInfo.Price)
		{
			ConfigDataItemInfo buddhaSurportItemCnf = BuddhaUIUtil.GetBuddhaSurportItemCnf(m_curLevelInfo.BuddhaId);
			if (buddhaSurportItemCnf != null)
			{
				OnEventOpenItemGetPathTask(buddhaSurportItemCnf.ItemType, buddhaSurportItemCnf.ID);
			}
		}
		else
		{
			BuddhaBuyAffixNetwork buddhaBuyAffixNetwork = new BuddhaBuyAffixNetwork(m_curLevelInfo.BuddhaId, p1);
			buddhaBuyAffixNetwork.EventOnStop += BuyAffixNetworkOnStop;
			buddhaBuyAffixNetwork.Start();
		}
	}

	private void BuyAffixNetworkOnStop(Task p1)
	{
		if (p1 is BuddhaBuyAffixNetwork buddhaBuyAffixNetwork)
		{
			if (buddhaBuyAffixNetwork.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(buddhaBuyAffixNetwork.Result);
				RefreshBuddhaLevel(curLevelId);
				return;
			}
			OnCloseAffixTipPanel(null);
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RechargePaySuccess);
			(m_currIntent as UIIntentReturnable).SetParam(m_sChangeAffix, buddhaBuyAffixNetwork.m_affixId);
			m_currPipeLineCtx.AddUpdateMask(3);
			m_currPipeLineCtx.AddUpdateMask(1);
			StartUpdatePipeLine();
		}
	}

	private void RefreshBuddhaLevel(int p1 = 0)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			Debug.LogError($"浮屠城 RefreshBuddhaLevel 错误 关卡Id={p1}");
			return;
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		if (m_currIntent != null)
		{
			(m_currIntent as UIIntentReturnable).SetParam(m_sLevel, p1);
			StartUpdatePipeLine();
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_1202Mountain");
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}

	public bool NeedPlayPv(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaCityInfo == null || configDataBuddhaCityInfo.CutInVideoID <= 0)
		{
			return false;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataBuddhaCityInfo.CutInVideoID);
		if (configDataCutInVideo == null)
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Buddha, configDataBuddhaAffixLevelInfo.BuddhaId))
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Buddha, configDataBuddhaAffixLevelInfo.BuddhaId);
			return true;
		}
		return false;
	}

	public void PlayEnterVideo(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			return;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaCityInfo == null || configDataBuddhaCityInfo.CutInVideoID <= 0)
		{
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataBuddhaCityInfo.CutInVideoID);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				PlayUIProcess(m_mainCtrl.CreateShowEffect());
				RefreshBuddhaLevel(p1);
			});
		}
	}

	private void OnUITaskStopOrPause(string p1)
	{
		if (p1 == CommonActivityAchievementUITask.TaskName && State == TaskState.Running)
		{
			m_currPipeLineCtx.SetUpdateMask(3);
			StartUpdatePipeLine();
		}
	}
}
