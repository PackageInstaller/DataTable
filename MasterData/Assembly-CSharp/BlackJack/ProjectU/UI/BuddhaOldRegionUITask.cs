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

public class BuddhaOldRegionUITask(string _1) : UITask(typeof(BuddhaOldRegionUITask).Name)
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

	public static BuddhaOldRegionUITask StartTask(int _1 = 1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BuddhaOldRegionUITask).Name);
		uIIntentReturnable.SetParam("level", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as BuddhaOldRegionUITask;
	}

	public static BuddhaOldRegionUITask StartTaskFromBuddhaId(int _1, UIIntent _1 = null, Action _1 = null)
	{
		return StartTask(BuddhaUIUtil.GetLastChanllengeLevelId(_1), _1, _1);
	}

	public static BuddhaOldRegionUITask StartTaskFromOldRegionCopyInfo(ConfigDataOldRegionCopyInfo _1, UIIntent _1 = null, Action _1 = null)
	{
		if (_1 == null || _1.CopyType != OldRegionCopyType.OldRegionCopyType_Buddha)
		{
			return null;
		}
		int lastChanllengeLevelId = BuddhaUIUtil.GetLastChanllengeLevelId(_1.TypeParam);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BuddhaOldRegionUITask).Name);
		uIIntentReturnable.SetParam("level", lastChanllengeLevelId);
		uIIntentReturnable.SetParam("OldRegionCopyInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as BuddhaOldRegionUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetPipeLineCtx();
		InitPipeline(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnStop();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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

	private void InitPipeline(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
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

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BuddhaNormal);
	}

	private void OnChapterInfoBtnClick(UIControllerBase _1)
	{
		Debug.Log("BuddhaUITask.OnChapterInfoBtnClick");
		BuddhaMissionInfoUITask.StartBuddhaMissionInfoUITask(m_currIntent, m_curLevelId);
	}

	private void OnAchBtnClick(UIControllerBase _1)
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

	private void OnShopBtnClick(UIControllerBase _1)
	{
	}

	private void OnRankBtnClick(UIControllerBase _1)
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

	private void OnBattleBtnClick(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (!projectUPlayerContext.GamePlayer._0024ZiD(m_curLevelInfo.Energy))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(2005);
				return;
			}
			BuddhaBattleStartNetwork buddhaBattleStartNetwork = new BuddhaBattleStartNetwork(curLevelId, m_parameter.GetSelectOurAffixs(), m_parameter.GetSelectEnemyAffixs());
			buddhaBattleStartNetwork.EventOnStop += BattleStartNetworkOnStop;
			buddhaBattleStartNetwork.Start();
		}
	}

	private void BattleStartNetworkOnStop(Task _1)
	{
		BuddhaBattleStartNetwork btask = _1 as BuddhaBattleStartNetwork;
		if (btask == null)
		{
			Debug.LogError($"BattleStartNetworkOnStop networkError {_1.GetType().Name}");
			RefreshBuddhaLevel(curLevelId);
		}
		else if (btask.Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(btask.Result);
			RefreshBuddhaLevel(curLevelId);
		}
		else
		{
			PlayUIProcess(m_mainCtrl.CreateBattleEffect(), _1: true, delegate
			{
				StartBattle(btask.m_ourAffixIds, btask.m_enemyAffixIds);
			});
		}
	}

	private void StartBattle(List<int> _1, List<int> _1)
	{
		m_mainCtrl.m_battleEffectCtrl.SetActiveSafely(_1: false);
		List<int> list = new List<int>(m_parameter.selectAffixIds);
		m_parameter.SetLevelAffixList(m_curLevelInfo.LevelType, m_curLevelInfo.ID, list);
		Singleton<BattleManager>.Instance.StartBattle(m_curLevelInfo.BattleSceneId, false, true);
	}

	private void OnResetBtnClick(UIControllerBase _1)
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BuddhaTips3);
		m_mainCtrl.ResetSelectAffix(curLevelId);
	}

	private void OnCloseAffixTipPanel(UIControllerBase _1)
	{
		PlayUIProcess(m_affixTipCtrl.CreateUIProcess("Close"));
	}

	private void OnEventAffixItemClick(int _1, int _1)
	{
		if (_1 != curLevelId)
		{
			Debug.LogError($"浮屠城 OnEventAffixItemClick 错误 当前关卡={curLevelId}, 参数关卡={_1}, 不相等");
			return;
		}
		_ = GameManager.Instance.PlayerContext;
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		bool flag = m_parameter.selectAffixIds.Contains(_1);
		bool flag2 = BuddhaUIUtil.IsAffixUnLock(curLevelId, _1);
		if (!flag)
		{
			if (!flag2 && configDataBuddhaAffixInfo != null)
			{
				PlayUIProcess(m_affixTipCtrl.CreateUIProcess("Show"));
				m_affixTipCtrl.ShowAffix(_1, _1, m_parameter);
				return;
			}
			if (m_parameter.ExistMutexAffix(_1))
			{
				m_parameter.ResetMutexSelectAffix(_1);
			}
			int _2 = 0;
			if (!m_parameter.IsAffixCanSelect(_1, out _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
		}
		(m_currIntent as UIIntentReturnable).SetParam("changeaffix", _1);
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	private void RefreshBuddhaLevel(int _1 = 0)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			Debug.LogError($"[BuddhaOldRegionUITask] RefreshBuddhaLevel 错误 关卡Id={_1}");
			return;
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		if (m_currIntent != null)
		{
			(m_currIntent as UIIntentReturnable).SetParam("level", _1);
			StartUpdatePipeLine();
		}
	}

	public OldRegionCopyBattleType GetCopyBattleType(ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (_1 == null || _1.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return OldRegionCopyBattleType.OldRegionCopyBattleType_None;
		}
		return _1.CopyBattleType;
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
		BuddhaHighestInfo buddhaHighestInfo = m_playerContext.GamePlayer._0024RKD(copyBattleType);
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

	private void OnOpenSweepBtnClick(UIControllerBase _1)
	{
		if ((bool)m_sweepUICtrl)
		{
			m_sweepUICtrl.SetActive(true, true);
			RefreshSweepPanel();
		}
	}

	private void OnEventSweepBtnClicked()
	{
		Debug.Log("[BuddhaOldRegionSweepUICtrl] Click SweepBtn");
		if (m_curLevelInfo != null)
		{
			int num = curLevelId;
			if (!m_playerContext.GamePlayer._0024rKD(num, out var ))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial();
				return;
			}
			if (!m_playerContext.GamePlayer._0024ZiD(m_curLevelInfo.Energy))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(2005);
				return;
			}
			BuddhaOldRegionSweepNetTask buddhaOldRegionSweepNetTask = new BuddhaOldRegionSweepNetTask(num);
			buddhaOldRegionSweepNetTask.EventOnStop += OnBuddhaOldRegionSweepNetTaskEvent;
			buddhaOldRegionSweepNetTask.Start();
		}
	}

	private void OnBuddhaOldRegionSweepNetTaskEvent(Task _1)
	{
		if (_1 is BuddhaOldRegionSweepNetTask { IsNetworkError: false, Result: var result } buddhaOldRegionSweepNetTask)
		{
			if (result == 0)
			{
				m_sweepUICtrl.SetActive(false, true);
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

	private void OnUITaskStopOrPause(string _1)
	{
		if (_1 == CommonActivityAchievementUITask.TaskName && State == TaskState.Running)
		{
			m_currPipeLineCtx.SetUpdateMask(3);
			StartUpdatePipeLine();
		}
	}
}
