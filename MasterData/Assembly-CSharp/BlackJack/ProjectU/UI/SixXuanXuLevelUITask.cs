using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	public const string ParamKey_LevelId = "LevelId";

	private SixXuanXuLevelUIController m_mainCtrl;

	private ConfigDataSixXuanXuEntryInfo m_entryConfig;

	private IEnumerable<ConfigDataSixXuanXuLevelInfo> m_layerLevelConfigs = new List<ConfigDataSixXuanXuLevelInfo>();

	private List<int> m_equippedTalismanIds = new List<int>();

	private int m_entryId;

	private int m_openLevelId;

	private int m_currentLayer;

	private int m_maxLayer;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanXuTaNeiUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuLevelUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuLevelUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuLevelUIController")
		}
	};

	public const string ParamKey_UnlockedTalismanIds = "unlockedTalismanIds";

	public const string ParamKey_UnlockedSlotCount = "unlockedSlotCount";

	private List<int> m_pendingUnlockedTalismanIds;

	private int m_pendingUnlockedSlotCount;

	private bool m_unlockEffectSequenceStarted = true;

	private bool m_isWaitingCommonVisibleGateForBattleUnlock;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuLevelUITask StartUITask(UIIntent p1, int p2, int p3 = 0, IEnumerable<int> p4 = null, Action<bool> p5 = null, int p6 = 0)
	{
		UIIntent p7 = BuildIntent(p1, p2, p3, p4, p6);
		return UIManager.Instance.StartUITask(p7, p2: true, p3: false, null, p5) as SixXuanXuLevelUITask;
	}

	public static SixXuanXuLevelUITask StartUITaskFromBattle(UIIntent p1, int p2, int p3, IEnumerable<int> p4, int p5)
	{
		return StartUITask(p1, p2, p3, p4, null, p5);
	}

	private static UIIntent BuildIntent(UIIntent p1, int p2, int p3, IEnumerable<int> p4, int p5)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuLevelUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p2);
		if (p3 > 0)
		{
			uIIntentReturnable.SetParam("LevelId", p3);
		}
		SetBattleUnlockParams(uIIntentReturnable, p4, p5);
		return uIIntentReturnable;
	}

	public SixXuanXuLevelUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1, p2: true);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1, p2: true);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnLevelNodeClick += OnLevelNodeClick;
			m_mainCtrl.EventOnSlotClick += OnSlotClick;
			m_mainCtrl.EventOnRecordHeroItemClick += OnRecordHeroItemClick;
			m_mainCtrl.SetButtonClickListener("m_magnifierButton", OnMagnifierButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_helpButton", OnHelpButtonClick);
			m_mainCtrl.SetButtonClickListener("m_prevLayerButton", OnPrevLayerButtonClick);
			m_mainCtrl.SetButtonClickListener("m_nextLayerButton", OnNextLayerButtonClick);
			m_mainCtrl.SetButtonClickListener("m_formationButton", OnFormationButtonClick);
			m_mainCtrl.SetButtonClickListener("m_changeTalismanButton", OnChangeTalismanButtonClick);
			m_mainCtrl.SetButtonClickListener("m_challengeDamageRewardButton", OnDamageRewardButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnLevelNodeClick -= OnLevelNodeClick;
			m_mainCtrl.EventOnSlotClick -= OnSlotClick;
			m_mainCtrl.EventOnRecordHeroItemClick -= OnRecordHeroItemClick;
			m_mainCtrl.SetButtonClickListener("m_magnifierButton", null);
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_helpButton", null);
			m_mainCtrl.SetButtonClickListener("m_prevLayerButton", null);
			m_mainCtrl.SetButtonClickListener("m_nextLayerButton", null);
			m_mainCtrl.SetButtonClickListener("m_formationButton", null);
			m_mainCtrl.SetButtonClickListener("m_changeTalismanButton", null);
			m_mainCtrl.SetButtonClickListener("m_challengeDamageRewardButton", null);
		}
		ClearBattleUnlockVisibleGateWait();
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.HideChallengeRecord();
		}
		base.OnPause();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_currentLayer = Math.Max(1, Math.Min(Math.Max(1, m_maxLayer), m_currentLayer));
		m_layerLevelConfigs = SixXuanXuUtil.GetLayerLevelConfigs(m_entryId, m_currentLayer);
		m_equippedTalismanIds = SixXuanXuUtil.GetEquippedTalismanIds(m_entryId);
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateLayerView(m_entryId, m_currentLayer, m_maxLayer, m_layerLevelConfigs, m_equippedTalismanIds);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
				PlayLevelNodeShowProcess();
				TryPlayBattleUnlockSequence();
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1, bool p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_openLevelId = uIIntentCustom.GetStructParam<int>("LevelId");
			m_entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(m_entryId);
			m_maxLayer = SixXuanXuUtil.GetMaxLayer(m_entryId);
			if (p2)
			{
				m_currentLayer = SixXuanXuUtil.GetDefaultLayer(m_entryId, m_openLevelId);
			}
			InitBattleUnlockParam(uIIntentCustom);
		}
	}

	private void PlayLevelNodeShowProcess()
	{
		UIProcess levelNodeShowUIProcess = m_mainCtrl.GetLevelNodeShowUIProcess();
		if (levelNodeShowUIProcess != null)
		{
			PlayUIProcess(levelNodeShowUIProcess);
		}
	}

	private void OnLevelNodeClick(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (SixXuanXuUtil.IsLevelUnlockTimeLocked(m_entryId, p1))
		{
			string levelUnlockTimeLockTip = SixXuanXuUtil.GetLevelUnlockTimeLockTip(m_entryId, p1);
			if (string.IsNullOrEmpty(levelUnlockTimeLockTip))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelLockTip);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(levelUnlockTimeLockTip);
			}
		}
		else if (SixXuanXuUtil.IsLevelLocked(m_entryId, p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelLockTip);
		}
		else
		{
			SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, m_entryId, p1.ID);
		}
	}

	private void OnSlotClick(SixXuanXuLevelTalismanSlotUIController p1, SixXuanXuTalismanSlotViewData p2)
	{
		if (p2 == null)
		{
			return;
		}
		if (!p2.IsUnlocked)
		{
			if (!string.IsNullOrEmpty(p2.LockDesc))
			{
				TipWindowUITask.ShowTipWindow(p2.LockDesc);
			}
		}
		else if (p2.TalismanId > 0)
		{
			SixXuanXuTalismanTipsUITask.StartUITask(p2.TalismanId, (p1 != null) ? p1.gameObject : null, SixXuanXuTalismanTipsShowSide.Right);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl == null)
		{
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnPrevLayerButtonClick(UIControllerBase p1)
	{
		if (m_currentLayer > 1)
		{
			m_currentLayer--;
			StartUpdatePipeLine();
			PlayLevelNodeShowProcess();
		}
	}

	private void OnNextLayerButtonClick(UIControllerBase p1)
	{
		if (m_currentLayer < m_maxLayer)
		{
			m_currentLayer++;
			StartUpdatePipeLine();
			PlayLevelNodeShowProcess();
		}
	}

	private void OnFormationButtonClick(UIControllerBase p1)
	{
		if (m_entryConfig == null)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(m_entryConfig.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnChangeTalismanButtonClick(UIControllerBase p1)
	{
		SixXuanXuTalismanEquipUITask.StartUITask(m_currIntent, m_entryId);
		Pause();
	}

	private void OnMagnifierButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl == null || GameStaticVar.gamePlayer == null || SixXuanXuUtil.GetBossLevelDamage(m_entryId) <= 0)
		{
			return;
		}
		new SixXuanXuRankDetailQueryNetTask(m_entryId, GameStaticVar.gamePlayer._0024qkD()).Send((SixXuanXuRankDetailQueryNetTask sixXuanXuRankDetailQueryNetTask) =>
		{
			if (sixXuanXuRankDetailQueryNetTask.Result == 0 && State == TaskState.Running && !(m_mainCtrl == null))
			{
				SixXuanXuRankDetailInfo detailInfo = sixXuanXuRankDetailQueryNetTask.DetailInfo;
				if (detailInfo == null || detailInfo.ChallengeRecords == null || detailInfo.ChallengeRecords.Count == 0)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
				}
				else
				{
					ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(m_entryId);
					m_mainCtrl.ShowChallengeRecord(detailInfo, configDataSixXuanXuEntryInfo);
				}
			}
		});
	}

	private void OnRecordHeroItemClick(CharSimpleInfo p1)
	{
		if (p1 != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(p1, null, p3: false);
		}
	}

	private void OnDamageRewardButtonClick(UIControllerBase p1)
	{
		DamageAchievementUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_PuDi_YuanChuangQu");
		PostDelayTimeExecuteAction(() =>
		{
			AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		}, 2f);
	}

	private static void SetBattleUnlockParams(UIIntentCustom p1, IEnumerable<int> p2, int p3)
	{
		if (p1 == null)
		{
			return;
		}
		if (p2 != null)
		{
			List<int> list = new List<int>(p2);
			if (list.Count > 0)
			{
				p1.SetParam("unlockedTalismanIds", list);
			}
		}
		if (p3 > 0)
		{
			p1.SetParam("unlockedSlotCount", p3);
		}
	}

	private void InitBattleUnlockParam(UIIntentCustom p1)
	{
		if (p1 == null)
		{
			return;
		}
		List<int> classParam = p1.GetClassParam<List<int>>("unlockedTalismanIds");
		if (classParam != null)
		{
			List<int> visibleUnlockedTalismanIds = GetVisibleUnlockedTalismanIds(classParam);
			if (visibleUnlockedTalismanIds.Count > 0)
			{
				m_pendingUnlockedTalismanIds = visibleUnlockedTalismanIds;
				m_unlockEffectSequenceStarted = false;
			}
			p1.RemoveParam("unlockedTalismanIds");
		}
		int structParam = p1.GetStructParam<int>("unlockedSlotCount");
		if (structParam > 0)
		{
			m_pendingUnlockedSlotCount = structParam;
			m_unlockEffectSequenceStarted = false;
			p1.RemoveParam("unlockedSlotCount");
		}
	}

	private List<int> GetVisibleUnlockedTalismanIds(IEnumerable<int> p1)
	{
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(item);
			if (configDataSixXuanXuTalismanInfo != null && !configDataSixXuanXuTalismanInfo.IsDeriveTalisman && !ConfigDataLoader.Instance.IsSixXuanXuDeriveTalisman(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void TryPlayBattleUnlockSequence()
	{
		if (!m_unlockEffectSequenceStarted && !m_isWaitingCommonVisibleGateForBattleUnlock)
		{
			PreparePendingUnlockedSlotAnimation();
			if (CommonUITask.Instance != null && CommonUITask.Instance.IsCommonVisibleGateBlocked())
			{
				m_isWaitingCommonVisibleGateForBattleUnlock = true;
				CommonUITask.Instance.WaitCommonVisibleGate(OnCommonVisibleGateReadyForBattleUnlock);
			}
			else
			{
				PlayBattleUnlockSequence();
			}
		}
	}

	private void OnCommonVisibleGateReadyForBattleUnlock()
	{
		m_isWaitingCommonVisibleGateForBattleUnlock = false;
		if (State != TaskState.Running)
		{
			if (m_mainCtrl != null)
			{
				m_mainCtrl.RestorePreparedUnlockedSlotState();
			}
		}
		else
		{
			TryPlayBattleUnlockSequence();
		}
	}

	private void PlayBattleUnlockSequence()
	{
		m_unlockEffectSequenceStarted = true;
		if (HasPendingUnlockedTalismans())
		{
			m_pendingUnlockedTalismanIds.Sort(CompareUnlockedTalismanIds);
			SixXuanXuTalismanPopUpUITask.ShowUnlockTalismanList(m_currIntent, m_pendingUnlockedTalismanIds, null, PlayPendingUnlockedSlotAnimation);
			m_pendingUnlockedTalismanIds = null;
		}
		else
		{
			PlayPendingUnlockedSlotAnimation();
		}
	}

	private void ClearBattleUnlockVisibleGateWait()
	{
		m_isWaitingCommonVisibleGateForBattleUnlock = false;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.RestorePreparedUnlockedSlotState();
		}
	}

	private bool HasPendingUnlockedTalismans()
	{
		if (m_pendingUnlockedTalismanIds != null)
		{
			return m_pendingUnlockedTalismanIds.Count > 0;
		}
		return false;
	}

	private int CompareUnlockedTalismanIds(int p1, int p2)
	{
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1);
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo2 = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p2);
		if (configDataSixXuanXuTalismanInfo == null && configDataSixXuanXuTalismanInfo2 == null)
		{
			return p2.CompareTo(p1);
		}
		if (configDataSixXuanXuTalismanInfo == null)
		{
			return 1;
		}
		if (configDataSixXuanXuTalismanInfo2 == null)
		{
			return -1;
		}
		int num = configDataSixXuanXuTalismanInfo2.Weight.CompareTo(configDataSixXuanXuTalismanInfo.Weight);
		if (num == 0)
		{
			return configDataSixXuanXuTalismanInfo2.ID.CompareTo(configDataSixXuanXuTalismanInfo.ID);
		}
		return num;
	}

	private void PreparePendingUnlockedSlotAnimation()
	{
		if (!(m_mainCtrl == null) && m_pendingUnlockedSlotCount > 0)
		{
			m_mainCtrl.PrepareUnlockedSlotUIProcess(m_pendingUnlockedSlotCount);
		}
	}

	private void PlayPendingUnlockedSlotAnimation()
	{
		if (m_mainCtrl == null)
		{
			m_pendingUnlockedSlotCount = 0;
			return;
		}
		if (m_pendingUnlockedSlotCount <= 0)
		{
			m_mainCtrl.RestorePreparedUnlockedSlotState();
			return;
		}
		int pendingUnlockedSlotCount = m_pendingUnlockedSlotCount;
		m_pendingUnlockedSlotCount = 0;
		m_mainCtrl.PrepareUnlockedSlotUIProcess(pendingUnlockedSlotCount);
		UIProcess unlockedSlotUIProcess = m_mainCtrl.GetUnlockedSlotUIProcess();
		if (unlockedSlotUIProcess == null)
		{
			m_mainCtrl.RestorePreparedUnlockedSlotState();
		}
		else
		{
			PlayUIProcess(unlockedSlotUIProcess, p2: true, OnPendingUnlockedSlotAnimationEnd);
		}
	}

	private void OnPendingUnlockedSlotAnimationEnd(UIProcess p1, bool p2)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.RestorePreparedUnlockedSlotState();
		}
	}
}
