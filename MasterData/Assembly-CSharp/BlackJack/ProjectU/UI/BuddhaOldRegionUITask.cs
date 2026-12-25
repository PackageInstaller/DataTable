using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BuddhaOldRegionUITask(string p1) : UITask(typeof(BuddhaOldRegionUITask).Name)
{
	private BuddhaOldRegionUIController m_mainCtrl;

	private BuddhaParameterComp m_parameter;

	private BuddhaAffixTipUIController m_affixTipCtrl;

	private BuddhaOldRegionSweepUICtrl m_sweepUICtrl;

	private int m_curLevelId;

	private ConfigDataBuddhaAffixLevelInfo m_curLevelInfo;

	private ConfigDataOldRegionCopyInfo m_oldRegionCopyInfo;

	private const string m_sLevel = "level";

	private const string m_sChangeAffix = "changeaffix";

	private const string m_sOldRegionCopyInfoKey = "OldRegionCopyInfo";

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BuddhaOldRegionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/FuTuTa/FuTuTaPermanentUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_controllers = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_ctrlName = "BuddhaOldRegionUIController",
			m_attachLayerName = "BuddhaOldRegionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuddhaOldRegionUIController")
		},
		new UIControllerDesc
		{
			m_ctrlName = "BuddhaOldRegionSweepUICtrl",
			m_attachLayerName = "BuddhaOldRegionUILayer",
			m_attachPath = "./SweepPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuddhaOldRegionSweepUICtrl")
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
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static BuddhaOldRegionUITask StartTask(int p1 = 1, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(BuddhaOldRegionUITask).Name);
		uIIntentReturnable.SetParam("level", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as BuddhaOldRegionUITask;
	}

	public static BuddhaOldRegionUITask StartTaskFromBuddhaId(int p1, UIIntent p2 = null, Action p3 = null)
	{
		return StartTask(BuddhaUIUtil.GetLastChanllengeLevelId(p1), p2, p3);
	}

	public static BuddhaOldRegionUITask StartTaskFromOldRegionCopyInfo(ConfigDataOldRegionCopyInfo p1, UIIntent p2 = null, Action p3 = null)
	{
		if (p1 == null || p1.CopyType != OldRegionCopyType.OldRegionCopyType_Buddha)
		{
			return null;
		}
		int lastChanllengeLevelId = BuddhaUIUtil.GetLastChanllengeLevelId(p1.TypeParam);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(BuddhaOldRegionUITask).Name);
		uIIntentReturnable.SetParam("level", lastChanllengeLevelId);
		uIIntentReturnable.SetParam("OldRegionCopyInfo", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as BuddhaOldRegionUITask;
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
		m_mainCtrl = m_uiCtrlArray[0] as BuddhaOldRegionUIController;
		m_parameter = m_mainCtrl.transform.GetComponent<BuddhaParameterComp>();
		m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_chapterInfoBtn", OnChapterInfoBtnClick);
		m_mainCtrl.SetButtonClickListener("m_achBtn", OnAchBtnClick);
		m_mainCtrl.SetButtonClickListener("m_shopBtn", OnShopBtnClick);
		m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankBtnClick);
		m_mainCtrl.SetButtonClickListener("m_resetBtn", OnResetBtnClick);
		m_mainCtrl.SetButtonClickListener("m_battleBtn", OnBattleBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_openSweepBtn", OnOpenSweepBtnClick);
		m_mainCtrl.EventOnAffixItemClick += OnEventAffixItemClick;
		m_affixTipCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaAffixTipUIController>(m_mainCtrl.m_affixTipPanel);
		m_affixTipCtrl.SetButtonClickListener("m_closeBtn", OnCloseAffixTipPanel);
		m_sweepUICtrl = m_uiCtrlArray[1] as BuddhaOldRegionSweepUICtrl;
		m_sweepUICtrl.EventOnCloseBtnClicked += OnEventSweepPanelCloseBtnClicked;
		m_sweepUICtrl.EventOnSweepBtnClicked += OnEventSweepBtnClicked;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnAffixItemClick -= OnEventAffixItemClick;
		}
		if ((bool)m_sweepUICtrl)
		{
			m_sweepUICtrl.EventOnCloseBtnClicked -= OnEventSweepPanelCloseBtnClicked;
			m_sweepUICtrl.EventOnSweepBtnClicked -= OnEventSweepBtnClicked;
		}
	}

	protected override void UpdateView()
	{
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		int structParam = uIIntentReturnable.GetStructParam<int>("level");
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		}
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			curLevelId = structParam;
			m_mainCtrl.ShowLevel(curLevelId);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			int structParam2 = uIIntentReturnable.GetStructParam<int>("changeaffix");
			m_mainCtrl.ChangeAffix(curLevelId, structParam2);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(3))
		{
			m_mainCtrl.UpdatePanelInformation(curLevelId);
		}
		m_mainCtrl.UpdateSweep(curLevelId);
	}

	private void InitPipeline(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		m_oldRegionCopyInfo = uIIntentCustom.GetClassParam<ConfigDataOldRegionCopyInfo>("OldRegionCopyInfo");
		int structParam = uIIntentCustom.GetStructParam<int>("level");
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(structParam);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			Debug.LogError($"旧域浮屠城 InitPipeline 错误 关卡Id={structParam}");
		}
		else
		{
			m_currPipeLineCtx.SetUpdateMask(new int[1]);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BuddhaNormal);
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
		(m_currIntent as UIIntentReturnable).SetParam("changeaffix", p2);
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	private void RefreshBuddhaLevel(int p1 = 0)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			Debug.LogError($"[BuddhaOldRegionUITask] RefreshBuddhaLevel 错误 关卡Id={p1}");
			return;
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		if (m_currIntent != null)
		{
			(m_currIntent as UIIntentReturnable).SetParam("level", p1);
			StartUpdatePipeLine();
		}
	}

	public OldRegionCopyBattleType GetCopyBattleType(ConfigDataBuddhaAffixLevelInfo p1)
	{
		if (p1 == null || p1.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return OldRegionCopyBattleType.OldRegionCopyBattleType_None;
		}
		return p1.CopyBattleType;
	}

	public void RefreshSweepPanel()
	{
		if (!m_sweepUICtrl || m_curLevelInfo == null)
		{
			return;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(m_curLevelInfo.BuddhaId);
		List<int> list = ((configDataBuddhaCityInfo != null) ? configDataBuddhaCityInfo.BuddhaTaskList : new List<int>());
		int count = list.Count;
		OldRegionCopyBattleType copyBattleType = GetCopyBattleType(m_curLevelInfo);
		BuddhaHighestInfo buddhaHighestInfo = m_playerContext.GamePlayer._0024TLD(copyBattleType);
		int num = buddhaHighestInfo?.Difficulty ?? 0;
		int num2 = 0;
		if (buddhaHighestInfo != null)
		{
			foreach (int missionIndex in buddhaHighestInfo.MissionIndexes)
			{
				if (list.IsIndexValid(missionIndex))
				{
					num2++;
				}
			}
		}
		m_sweepUICtrl.SetAchievementText(num2, count).SetHighestScoreText(num);
		Debug.Log(string.Format("[BuddhaOldRegionUITask] RefreshSweepPanel, levelId {0}, buddhaId {1}, copyBattleType {2}, highestScore {3}, mission {4}/{5}", m_curLevelInfo.ID, m_curLevelInfo.BuddhaId, copyBattleType.ToString().Replace("OldRegionCopyBattleType_", string.Empty), num, num2, count));
	}

	private void OnOpenSweepBtnClick(UIControllerBase p1)
	{
		if ((bool)m_sweepUICtrl)
		{
			m_sweepUICtrl.SetActive(p1: true, p2: true);
			RefreshSweepPanel();
		}
	}

	private void OnEventSweepBtnClicked()
	{
		Debug.Log("[BuddhaOldRegionSweepUICtrl] Click SweepBtn");
		if (m_curLevelInfo != null)
		{
			int p = curLevelId;
			if (!m_playerContext.GamePlayer._0024tLD(p, out var p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				return;
			}
			if (!m_playerContext.GamePlayer._0024BJD(m_curLevelInfo.Energy))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(2005);
				return;
			}
			BuddhaOldRegionSweepNetTask buddhaOldRegionSweepNetTask = new BuddhaOldRegionSweepNetTask(p);
			buddhaOldRegionSweepNetTask.EventOnStop += OnBuddhaOldRegionSweepNetTaskEvent;
			buddhaOldRegionSweepNetTask.Start();
		}
	}

	private void OnBuddhaOldRegionSweepNetTaskEvent(Task p1)
	{
		if (p1 is BuddhaOldRegionSweepNetTask { IsNetworkError: false, Result: var result } buddhaOldRegionSweepNetTask)
		{
			if (result == 0)
			{
				m_sweepUICtrl.SetActive(p1: false, p2: true);
				List<BagItem> mergedRewards = buddhaOldRegionSweepNetTask.GetMergedRewards();
				if (!mergedRewards.IsNullOrEmpty())
				{
					ShowRewardUITask.StartUITask(mergedRewards);
				}
				RefreshBuddhaLevel(curLevelId);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(result);
			}
		}
		else
		{
			Debug.Log("[BuddhaOldRegionUITask] BuddhaOldRegionSweepNetTask IsNetworkError!");
		}
	}

	private void OnEventSweepPanelCloseBtnClicked()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_1202Mountain");
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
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
