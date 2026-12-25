using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class GDTribulationMainType4UITaskBase : UITask
{
	protected enum PipeLineStateMaskType
	{
		ShowLevelDesc,
		ShowLevelAchievement
	}

	private static readonly string ParamKey_EntryId = "EntryId";

	private static readonly string ParamKey_LevelFromBattle = "levelFromBattle";

	private GDTribulationMainType4UIController m_mainCtrl;

	private GDTribulationMainType4SceneController m_sceneCtrl;

	private RankingListInfo m_rankInfo;

	protected int m_entryId;

	private int m_curSelectLevelId;

	private int m_curLevelId;

	private int m_nextLevelId;

	private float m_tickCounter;

	private int m_levelFromBattleId;

	private int m_activityId;

	private bool m_isSwitchingScene;

	private bool m_isWaitingGuideForMapState;

	private bool m_isWaitingCommonVisibleGateForMapState;

	private readonly LayerDesc[] m_layerDescArray;

	private readonly UIControllerDesc[] m_uiCtrlDescArray;

	public int EntryId => m_entryId;

	protected string TaskName { get; private set; }

	protected GDTribulationMainType4SceneType SceneType { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected GDTribulationMainType4UITaskBase(string p1, GDTribulationMainType4SceneType p2, string p3, string p4, string p5)
		: base(p1)
	{
		TaskName = p1;
		SceneType = p2;
		m_layerDescArray = new LayerDesc[2]
		{
			new LayerDesc
			{
				m_layerName = p3,
				m_layerResPath = p5,
				m_isUILayer = true
			},
			new LayerDesc
			{
				m_layerName = p4,
				m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5Hero3DPrefab.prefab",
				m_isUILayer = false
			}
		};
		m_uiCtrlDescArray = new UIControllerDesc[2]
		{
			new UIControllerDesc
			{
				m_attachLayerName = p3,
				m_attachPath = "./",
				m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationMainType4UIController"),
				m_ctrlName = "GDTribulationMainType4UIController"
			},
			new UIControllerDesc
			{
				m_attachLayerName = p4,
				m_attachPath = "./",
				m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationMainType4SceneController"),
				m_ctrlName = "GDTribulationMainType4SceneController"
			}
		};
	}

	protected static T StartSceneUITask<T>(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null, Action p5 = null) where T : GDTribulationMainType4UITaskBase
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null)
		{
			Debug.Log($"[GDTribulationMainType4UITask] Start scene failed: entry config missing, entryId={p2}");
			return null;
		}
		if (!GDTribulationMainUtil.IsFuncOpen(p2, p2: true))
		{
			return null;
		}
		string name = typeof(T).Name;
		if (UIManager.Instance.FindUITaskWithName(name) is GDTribulationMainType4UITaskBase gDTribulationMainType4UITaskBase && gDTribulationMainType4UITaskBase.EntryId != p2)
		{
			Debug.Log($"[GDTribulationMainType4UITask] Stop stale task taskName={name}, oldEntryId={gDTribulationMainType4UITaskBase.EntryId}, newEntryId={p2}");
			gDTribulationMainType4UITaskBase.Stop();
		}
		Debug.Log($"[GDTribulationMainType4UITask] Start scene task taskName={name}, entryId={p2}, levelFromBattle={p3}");
		EquipSeparatorWrapper.SendEnterEquipSeparator(configDataGDTribulationEntryInfo.ESType);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelFromBattle, p3);
		T val = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p5, p4) as T;
		if (val == null)
		{
			Debug.LogError($"start {name} failed.");
		}
		return val;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		LogFlow($"OnStart entryId={m_entryId}, levelFromBattle={m_levelFromBattleId}, sceneType={SceneType}");
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			LogFlow("OnStart failed: function closed");
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		LogFlow($"OnResume entryId={m_entryId}, levelFromBattle={m_levelFromBattleId}, sceneType={SceneType}");
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			LogFlow("OnResume failed: function closed");
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnPathPointClick -= OnPathPointClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationMainType4UIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_sceneCtrl = m_uiCtrlArray[1] as GDTribulationMainType4SceneController;
			m_sceneCtrl?.Init(OnLeaderHudRootReady, m_layerArray[1] as ThreeDSceneLayer);
		}
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", (UIControllerBase p1) =>
			{
				OnBackButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_descButton", (UIControllerBase p1) =>
			{
				OnDescButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_setOutButton", (UIControllerBase p1) =>
			{
				OnSetOutButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", (UIControllerBase p1) =>
			{
				OnEquipSeparatorButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_faBaoButton", (UIControllerBase p1) =>
			{
				OnFaBaoButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_jump2ActivityBtn", (UIControllerBase p1) =>
			{
				OnJump2ActivityButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_residentRewardBtn", (UIControllerBase p1) =>
			{
				OnResidentRewardButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_heroButton", (UIControllerBase p1) =>
			{
				OnHeroButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_leaderButton", (UIControllerBase p1) =>
			{
				OnLeaderButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_houShanButton", (UIControllerBase p1) =>
			{
				OnSceneSwitchButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_bossButton", (UIControllerBase p1) =>
			{
				OnBossButtonClick();
			});
			m_mainCtrl.EventOnPathPointClick += OnPathPointClick;
			GDTribulationMainUtil.InitRedPointComponent(m_entryId, m_mainCtrl.gameObject);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray != null && m_layerArray.Length > 1)
		{
			ThreeDSceneLayer threeDSceneLayer = m_layerArray[1] as ThreeDSceneLayer;
			if (!(threeDSceneLayer == null) && threeDSceneLayer.State != SceneLayerBase.LayerState.InStack)
			{
				LogFlow("Push leader ThreeDSceneLayer");
				SceneManager.Instance.PushLayer(threeDSceneLayer);
			}
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_activityId = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId)?.ActivityID ?? 0;
			GDTribulationMainType4Util.GetProgressLevelIds(m_entryId, out m_curLevelId, out m_nextLevelId);
			m_curSelectLevelId = ((m_levelFromBattleId != 0) ? m_levelFromBattleId : GDTribulationMainType4Util.GetDefaultSelectLevelIdOfScene(m_entryId, SceneType));
			LogFlow($"UpdateDataCache progress entryId={m_entryId}, curLevelId={m_curLevelId}, nextLevelId={m_nextLevelId}, selectLevelId={m_curSelectLevelId}, levelFromBattle={m_levelFromBattleId}");
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
			if (iLBOperationalActivityBase != null && ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out var value))
			{
				string p = RankingListHelper._0024Elb(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				m_rankInfo = GameStaticVar.gamePlayer._0024NaD(p);
			}
		}
		m_tickCounter = 1f;
	}

	protected override void PostOnLoadAllResCompleted()
	{
		LogFlow("PostOnLoadAllResCompleted create map");
		m_mainCtrl?.CreateMap(m_entryId, SceneType);
		base.PostOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			return;
		}
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		LogFlow($"UpdateView isInit={flag}, selectLevelId={m_curSelectLevelId}, nextLevelId={m_nextLevelId}");
		m_mainCtrl.UpdateMap(m_curSelectLevelId, m_nextLevelId, flag);
		m_mainCtrl.UpdatePanel(m_entryId, m_activityId, m_rankInfo, SceneType);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo != null)
		{
			m_sceneCtrl?.ShowLeader(GetCurrentLeaderId(configDataGDTribulationEntryInfo));
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowLevelDesc))
		{
			LogFlow("UpdateView open level desc from pipeline mask");
			OpenLevelDesc();
		}
		if (flag)
		{
			EnableUIInput(p1: false);
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(p1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess, p2: true, (UIProcess p1, bool p2) =>
				{
					OnShowProcessFinished();
				});
			}
			else
			{
				OnShowProcessFinished();
			}
		}
		else
		{
			LogFlow("Refresh map process state from pipeline");
			TryPlayMapProcessState();
		}
		GDTribulationMainUtil.UpdateRedPoint(m_entryId);
	}

	protected override void UpdateViewEnd()
	{
		base.PostUpdateView();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo != null && !configDataGDTribulationEntryInfo.IsResident)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationLS, m_entryId, (bool p1) =>
			{
			}, p4: false);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && IsUIInputEnable)
		{
			m_tickCounter -= Time.unscaledDeltaTime;
			if (m_tickCounter < 0f)
			{
				m_tickCounter = 1f;
				m_mainCtrl?.UpdateFaBaoDynamicInfo(m_entryId);
			}
		}
	}

	private void OnShowProcessFinished()
	{
		LogFlow("Show process finished");
		EnableUIInput(p1: true);
		Singleton<EventManager>.Instance._0024cOb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
		TryPlayMapProcessState();
	}

	private void OnPathPointClick(int p1)
	{
		OnPathPointClick(p1, p2: false);
	}

	private void OnPathPointClick(int p1, bool p2)
	{
		LogFlow($"OnPathPointClick levelId={p1}, strictSameLevel={p2}, selectLevelId={m_curSelectLevelId}, curLevelId={m_curLevelId}, nextLevelId={m_nextLevelId}");
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			return;
		}
		if (p1 == m_curSelectLevelId)
		{
			OpenLevelDesc();
			return;
		}
		if (p2 && !GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelTimeLockTIp);
			return;
		}
		ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
		GDTribulationMainUtil.GetGDTribulationLevelInfo(p1);
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1).LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			OpenDialogLevel(p1);
		}
		else if (p1 == m_nextLevelId && !GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, p1))
		{
			LogFlow("OnPathPointClick next level time locked");
			if (GDTribulationMainType4Util.IsChallengeLevelNotCompleted(m_curLevelId))
			{
				OpenCurrentLevelDesc();
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelTimeLockTIp);
			}
		}
		else
		{
			m_curSelectLevelId = p1;
			OpenSelectedLevel();
		}
	}

	private void OpenSelectedLevel()
	{
		GDTribulationMainType4SceneType openSceneType = GDTribulationMainType4Util.GetOpenSceneType(m_curSelectLevelId);
		LogFlow($"OpenSelectedLevel selectLevelId={m_curSelectLevelId}, targetScene={openSceneType}, currentScene={SceneType}");
		if (openSceneType == GDTribulationMainType4SceneType.Boss)
		{
			OpenBossChallenge(m_curSelectLevelId);
			return;
		}
		if (openSceneType != SceneType)
		{
			SwitchToScene(openSceneType, m_curSelectLevelId);
			return;
		}
		EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
		StartUpdatePipeLine();
	}

	private void OpenCurrentLevelDesc()
	{
		if (m_curLevelId <= 0)
		{
			LogFlow("OpenCurrentLevelDesc ignored: curLevelId invalid");
			return;
		}
		m_curSelectLevelId = m_curLevelId;
		LogFlow($"OpenCurrentLevelDesc curLevelId={m_curLevelId}");
		OpenSelectedLevel();
	}

	private void OnSetOutButtonClick()
	{
		LogFlow($"OnSetOutButtonClick nextLevelId={m_nextLevelId}");
		OnPathPointClick(m_nextLevelId);
	}

	private void OnFaBaoButtonClick()
	{
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			GDTribulationFaBaoDevelopUITask.StartUITask(m_entryId, m_currIntent);
			Pause();
		}
	}

	private void OnEquipSeparatorButtonClick()
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo == null || !GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataGDTribulationEntryInfo.ESType, m_currIntent, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void OnResidentRewardButtonClick()
	{
		GDTribulationResidentRewardUITask.StartUITask(m_entryId, m_currIntent);
	}

	private void OnBackButtonClick()
	{
		UIProcess p = m_mainCtrl?.CreateShowPanelState(p1: false);
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevAndStop();
		});
	}

	private void ReturnPrevAndStop()
	{
		ReturnPrevUITask((bool p1) =>
		{
			if (p1)
			{
				Stop();
			}
		});
	}

	private void OnDescButtonClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulation);
	}

	private void OnJump2ActivityButtonClick()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		OperateActivityUITask.StartTask(CurrentIntent, iLBOperationalActivityBase, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
			Stop();
		});
	}

	private void OnLeaderButtonClick()
	{
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			GDTribulationLeaderUITask.StartUITask(m_currIntent, m_entryId);
		}
	}

	private void OnHeroButtonClick()
	{
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			GDTribulationSpListUITask.StartUITask(m_entryId, m_currIntent);
		}
	}

	private void OnQianShanButtonClick()
	{
		SwitchToScene(GDTribulationMainType4SceneType.QianShan, 0);
	}

	private void OnSceneSwitchButtonClick()
	{
		if (SceneType == GDTribulationMainType4SceneType.HouShan)
		{
			OnQianShanButtonClick();
		}
		else
		{
			OnHouShanButtonClick();
		}
	}

	private void OnHouShanButtonClick()
	{
		if (!GDTribulationMainType4Util.IsHouShanUnlocked(m_entryId))
		{
			LogFlow("OnHouShanButtonClick blocked: HouShan locked");
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTPathPointCannotReachTip);
		}
		else
		{
			LogFlow("OnHouShanButtonClick switch");
			SwitchToScene(GDTribulationMainType4SceneType.HouShan, 0);
		}
	}

	private void OnBossButtonClick()
	{
		int firstBossLevelId = GDTribulationMainType4Util.GetFirstBossLevelId(m_entryId);
		if (firstBossLevelId <= 0 || !GDTribulationMainUtil.IsLevelUnlock(m_entryId, firstBossLevelId))
		{
			LogFlow($"OnBossButtonClick blocked firstBossLevelId={firstBossLevelId}");
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTPathPointCannotReachTip);
		}
		else
		{
			LogFlow($"OnBossButtonClick open boss firstBossLevelId={firstBossLevelId}");
			OpenBossChallenge(firstBossLevelId);
		}
	}

	private void OnEventMoveToLevel(int p1)
	{
		LogFlow($"OnEventMoveToLevel levelId={p1}");
		OnPathPointClick(p1);
	}

	private void OnEventMoveToLevelAndCheckAchievement(int p1)
	{
		LogFlow($"OnEventMoveToLevelAndCheckAchievement levelId={p1}");
		EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelAchievement);
		OnPathPointClick(p1, p2: true);
	}

	private void OnLeaderHudRootReady(Camera p1, Transform p2)
	{
		m_mainCtrl?.UpdateLeaderButtonHudPosition(p1, p2);
	}

	private void OpenLevelDesc()
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curSelectLevelId);
		if (configDataGDTribulationLevelInfo == null)
		{
			LogFlow($"OpenLevelDesc ignored: level config missing selectLevelId={m_curSelectLevelId}");
			return;
		}
		bool openAchievement = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowLevelAchievement);
		LogFlow($"OpenLevelDesc selectLevelId={m_curSelectLevelId}, levelType={configDataGDTribulationLevelInfo.LevelType}, openAchievement={openAchievement}");
		m_mainCtrl?.LocateToLevel(m_curSelectLevelId);
		Action<bool> action = (bool p1) =>
		{
			if (p1)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.GDTribulation_CheckAchievement);
			}
		};
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			m_mainCtrl.PlayDetailState(p1: false);
			GDTribulationLevelDetailUITask.StartUITask(m_currIntent, m_entryId, m_curSelectLevelId, (bool p1) =>
			{
				if (openAchievement)
				{
					action(p1);
				}
				m_mainCtrl.PlayDetailState(!p1);
			});
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			GDChallengeBattleUITask.StartTask(m_curSelectLevelId, openAchievement ? action : null);
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			OpenBossChallenge(m_curSelectLevelId);
		}
		ClearPipelineStateMask(PipeLineStateMaskType.ShowLevelAchievement);
		ClearPipelineStateMask(PipeLineStateMaskType.ShowLevelDesc);
	}

	private void OpenDialogLevel(int p1)
	{
		LogFlow($"OpenDialogLevel start net levelId={p1}");
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, p1);
		gDBattleStartNetTask.EventOnStop += (Task task) =>
		{
			GDBattleStartNetTask startNet = task as GDBattleStartNetTask;
			if (startNet != null && !startNet.IsNetworkError)
			{
				if (startNet.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(startNet.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					ConfigDataGDTribulationDialogInfo configDataGDTribulationDialogInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(p1);
					if (configDataGDTribulationDialogInfo != null)
					{
						DialogUITask.StartDialogUITask(configDataGDTribulationDialogInfo.DialogId, DialogCallType.Normal, (int num) =>
						{
							if (startNet.Rewards != null && startNet.Rewards.Count > 0)
							{
								ShowRewardUITask.StartUITask(startNet.Rewards);
							}
						});
					}
					StartUpdatePipeLine();
				}
			}
		};
		gDBattleStartNetTask.Start();
	}

	private void OpenBossChallenge(int p1)
	{
		if (m_isSwitchingScene)
		{
			LogFlow($"OpenBossChallenge ignored: switching levelId={p1}");
		}
		else if (GDTribulationMainUtil.CanEnterBossBattle(m_entryId))
		{
			LogFlow($"OpenBossChallenge start levelId={p1}");
			UIIntent currentIntent = m_currIntent;
			int entryId = m_entryId;
			m_isSwitchingScene = true;
			GDTribulationTransitionUITask.StartTransitionPipeline(currentIntent, typeof(GDTribulationBossChallengeMainUITask), () =>
			{
				Pause();
				m_isSwitchingScene = false;
			}, (Action p2) =>
			{
				LogFlow($"OpenBossChallenge target load completed levelId={p1}");
				return GDTribulationBossChallengeMainUITask.StartUITask(currentIntent, entryId, -1, p2);
			}, () =>
			{
				LogFlow($"OpenBossChallenge failed levelId={p1}");
				m_isSwitchingScene = false;
			});
		}
	}

	private void SwitchToScene(GDTribulationMainType4SceneType p1, int p2)
	{
		if (m_isSwitchingScene)
		{
			LogFlow($"SwitchToScene ignored: switching targetScene={p1}, levelId={p2}");
			return;
		}
		if (p1 == SceneType)
		{
			LogFlow($"SwitchToScene same scene targetScene={p1}, levelId={p2}");
			if (p2 > 0)
			{
				m_curSelectLevelId = p2;
			}
			StartUpdatePipeLine();
			return;
		}
		LogFlow($"SwitchToScene start currentScene={SceneType}, targetScene={p1}, levelId={p2}");
		Type sceneTaskType = GetSceneTaskType(p1);
		if (sceneTaskType == null)
		{
			LogFlow($"SwitchToScene unsupported targetScene={p1}");
			return;
		}
		UIIntent returnIntent = GetReturnIntentForSceneSwitch();
		int entryId = m_entryId;
		m_isSwitchingScene = true;
		GDTribulationTransitionUITask.StartTransitionPipeline(m_currIntent, sceneTaskType, () =>
		{
			m_isSwitchingScene = false;
			Stop();
		}, (Action p3) => StartTargetSceneUITask(p1, returnIntent, entryId, p2, p3), () =>
		{
			LogFlow($"SwitchToScene failed targetScene={p1}, levelId={p2}");
			m_isSwitchingScene = false;
		});
	}

	private static GDTribulationMainType4UITaskBase StartTargetSceneUITask(GDTribulationMainType4SceneType p1, UIIntent p2, int p3, int p4, Action p5)
	{
		return p1 switch
		{
			GDTribulationMainType4SceneType.HouShan => (GDTribulationMainType4UITaskBase)GDTribulationMainType4HouShanUITask.StartUITask(p2, p3, p4, null, p5), 
			GDTribulationMainType4SceneType.QianShan => GDTribulationMainType4UITask.StartQianShanUITask(p2, p3, p4, null, p5), 
			_ => null, 
		};
	}

	private static Type GetSceneTaskType(GDTribulationMainType4SceneType p1)
	{
		return p1 switch
		{
			GDTribulationMainType4SceneType.HouShan => typeof(GDTribulationMainType4HouShanUITask), 
			GDTribulationMainType4SceneType.QianShan => typeof(GDTribulationMainType4UITask), 
			_ => null, 
		};
	}

	private UIIntent GetReturnIntentForSceneSwitch()
	{
		if (!(m_currIntent is UIIntentReturnable uIIntentReturnable))
		{
			return m_currIntent;
		}
		return uIIntentReturnable.PrevTaskIntent;
	}

	private int GetCurrentLeaderId(ConfigDataGDTribulationEntryInfo p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			return gDTribulationEntryInfo.LeaderCharId;
		}
		return p1.DefaultLeaderId;
	}

	private void TryPlayMapProcessState()
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			m_mainCtrl?.FinishMapFxProcessStateByConfig();
			m_isWaitingGuideForMapState = true;
			Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		}
		else
		{
			WaitCommonVisibleGateForMapState();
		}
	}

	private void WaitCommonVisibleGateForMapState()
	{
		if (CommonUITask.Instance == null || !CommonUITask.Instance.IsCommonVisibleGateBlocked())
		{
			PlayMapProcessState();
		}
		else if (!m_isWaitingCommonVisibleGateForMapState)
		{
			m_isWaitingCommonVisibleGateForMapState = true;
			CommonUITask.Instance.WaitCommonVisibleGate(OnCommonVisibleGateReadyForMapState);
		}
	}

	private void OnCommonVisibleGateReadyForMapState()
	{
		m_isWaitingCommonVisibleGateForMapState = false;
		if (State == TaskState.Running)
		{
			if (Singleton<GuideManager>.Instance.isGuiding)
			{
				TryPlayMapProcessState();
			}
			else
			{
				PlayMapProcessState();
			}
		}
	}

	private void PlayMapProcessState()
	{
		m_isWaitingGuideForMapState = false;
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		if (!(m_mainCtrl == null))
		{
			EnableUIInput(p1: false, p2: true);
			m_mainCtrl.PlayMapProcessState(OnMapProcessStateEnd);
		}
	}

	private void OnMapProcessStateEnd()
	{
		EnableUIInput(p1: true, p2: true);
	}

	private void OnGuideStepGroupFinished(int p1)
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		if (m_isWaitingGuideForMapState)
		{
			TryPlayMapProcessState();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_levelFromBattleId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelFromBattle);
			uIIntentCustom.SetParam(ParamKey_LevelFromBattle, 0);
		}
	}

	private void LogFlow(string p1)
	{
		Debug.Log($"[GDTribulationMainType4UITask] task={TaskName}, scene={SceneType}, {p1}");
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GDTribulation_MoveToLevel, OnEventMoveToLevel);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GDTribulation_MoveToLevel, OnEventMoveToLevel);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		m_isWaitingGuideForMapState = false;
		m_isWaitingCommonVisibleGateForMapState = false;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	protected void ClearPipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().ClearUpdateMask((int)p1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ChuanCheng");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
