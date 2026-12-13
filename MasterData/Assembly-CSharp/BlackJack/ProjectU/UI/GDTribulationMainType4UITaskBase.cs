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

	protected GDTribulationMainType4UITaskBase(string _1, GDTribulationMainType4SceneType _1, string _1, string _1, string _1)
		: base(_1)
	{
		TaskName = _1;
		SceneType = _1;
		m_layerDescArray = new LayerDesc[2]
		{
			new LayerDesc
			{
				m_layerName = _1,
				m_layerResPath = _1,
				m_isUILayer = true
			},
			new LayerDesc
			{
				m_layerName = _1,
				m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5Hero3DPrefab.prefab",
				m_isUILayer = false
			}
		};
		m_uiCtrlDescArray = new UIControllerDesc[2]
		{
			new UIControllerDesc
			{
				m_attachLayerName = _1,
				m_attachPath = "./",
				m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationMainType4UIController"),
				m_ctrlName = "GDTribulationMainType4UIController"
			},
			new UIControllerDesc
			{
				m_attachLayerName = _1,
				m_attachPath = "./",
				m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationMainType4SceneController"),
				m_ctrlName = "GDTribulationMainType4SceneController"
			}
		};
	}

	protected static T StartSceneUITask<T>(UIIntent _1, int _1, int _1 = 0, Action<bool> _1 = null, Action _1 = null) where T : GDTribulationMainType4UITaskBase
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			Debug.Log($"[GDTribulationMainType4UITask] Start scene failed: entry config missing, entryId={_1}");
			return null;
		}
		if (!GDTribulationMainUtil.IsFuncOpen(_1, _1: true))
		{
			return null;
		}
		string name = typeof(T).Name;
		if (UIManager.Instance.FindUITaskWithName(name) is GDTribulationMainType4UITaskBase gDTribulationMainType4UITaskBase && gDTribulationMainType4UITaskBase.EntryId != _1)
		{
			Debug.Log($"[GDTribulationMainType4UITask] Stop stale task taskName={name}, oldEntryId={gDTribulationMainType4UITaskBase.EntryId}, newEntryId={_1}");
			gDTribulationMainType4UITaskBase.Stop();
		}
		Debug.Log($"[GDTribulationMainType4UITask] Start scene task taskName={name}, entryId={_1}, levelFromBattle={_1}");
		EquipSeparatorWrapper.SendEnterEquipSeparator(configDataGDTribulationEntryInfo.ESType);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam(ParamKey_LevelFromBattle, _1);
		T val = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as T;
		if (val == null)
		{
			Debug.LogError($"start {name} failed.");
		}
		return val;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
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
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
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
		return base.OnResume(_1, _1);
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
			m_mainCtrl.SetButtonClickListener("m_backButton", delegate
			{
				OnBackButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_descButton", delegate
			{
				OnDescButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_setOutButton", delegate
			{
				OnSetOutButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", delegate
			{
				OnEquipSeparatorButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_faBaoButton", delegate
			{
				OnFaBaoButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_jump2ActivityBtn", delegate
			{
				OnJump2ActivityButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_residentRewardBtn", delegate
			{
				OnResidentRewardButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_heroButton", delegate
			{
				OnHeroButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_leaderButton", delegate
			{
				OnLeaderButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_houShanButton", delegate
			{
				OnSceneSwitchButtonClick();
			});
			m_mainCtrl.SetButtonClickListener("m_bossButton", delegate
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
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
			if (iLBOperationalActivityBase != null && ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
			{
				string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				m_rankInfo = GameStaticVar.gamePlayer._0024Lzd(text);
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
			EnableUIInput(_1: false);
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(_1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess, _1: true, delegate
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
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationLS, m_entryId, delegate
			{
			}, _1: false);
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
		EnableUIInput(_1: true);
		Singleton<EventManager>.Instance._0024wNb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
		TryPlayMapProcessState();
	}

	private void OnPathPointClick(int _1)
	{
		OnPathPointClick(_1, _1: false);
	}

	private void OnPathPointClick(int _1, bool _1)
	{
		LogFlow($"OnPathPointClick levelId={_1}, strictSameLevel={_1}, selectLevelId={m_curSelectLevelId}, curLevelId={m_curLevelId}, nextLevelId={m_nextLevelId}");
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			return;
		}
		if (_1 == m_curSelectLevelId)
		{
			OpenLevelDesc();
			return;
		}
		if (_1 && !GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, _1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelTimeLockTIp);
			return;
		}
		ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
		GDTribulationMainUtil.GetGDTribulationLevelInfo(_1);
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1).LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			OpenDialogLevel(_1);
		}
		else if (_1 == m_nextLevelId && !GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, _1))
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
			m_curSelectLevelId = _1;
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
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			GDTribulationFaBaoDevelopUITask.StartUITask(m_entryId, m_currIntent);
			Pause();
		}
	}

	private void OnEquipSeparatorButtonClick()
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo == null || !GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataGDTribulationEntryInfo.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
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
		UIProcess uIProcess = m_mainCtrl?.CreateShowPanelState(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			ReturnPrevAndStop();
		});
	}

	private void ReturnPrevAndStop()
	{
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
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
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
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
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			GDTribulationLeaderUITask.StartUITask(m_currIntent, m_entryId);
		}
	}

	private void OnHeroButtonClick()
	{
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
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

	private void OnEventMoveToLevel(int _1)
	{
		LogFlow($"OnEventMoveToLevel levelId={_1}");
		OnPathPointClick(_1);
	}

	private void OnEventMoveToLevelAndCheckAchievement(int _1)
	{
		LogFlow($"OnEventMoveToLevelAndCheckAchievement levelId={_1}");
		EnablePipelineStateMask(PipeLineStateMaskType.ShowLevelAchievement);
		OnPathPointClick(_1, _1: true);
	}

	private void OnLeaderHudRootReady(Camera _1, Transform _1)
	{
		m_mainCtrl?.UpdateLeaderButtonHudPosition(_1, _1);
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
		Action<bool> action = (bool flag) =>
		{
			if (flag)
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.GDTribulation_CheckAchievement);
			}
		};
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			m_mainCtrl.PlayDetailState(_1: false);
			GDTribulationLevelDetailUITask.StartUITask(m_currIntent, m_entryId, m_curSelectLevelId, (bool flag) =>
			{
				if (openAchievement)
				{
					action(flag);
				}
				m_mainCtrl.PlayDetailState(!flag);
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

	private void OpenDialogLevel(int _1)
	{
		LogFlow($"OpenDialogLevel start net levelId={_1}");
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, _1);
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
					ConfigDataGDTribulationDialogInfo configDataGDTribulationDialogInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(_1);
					if (configDataGDTribulationDialogInfo != null)
					{
						DialogUITask.StartDialogUITask(configDataGDTribulationDialogInfo.DialogId, DialogCallType.Normal, delegate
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

	private void OpenBossChallenge(int _1)
	{
		if (m_isSwitchingScene)
		{
			LogFlow($"OpenBossChallenge ignored: switching levelId={_1}");
		}
		else if (GDTribulationMainUtil.CanEnterBossBattle(m_entryId))
		{
			LogFlow($"OpenBossChallenge start levelId={_1}");
			UIIntent currentIntent = m_currIntent;
			int entryId = m_entryId;
			m_isSwitchingScene = true;
			GDTribulationTransitionUITask.StartTransitionPipeline(currentIntent, typeof(GDTribulationBossChallengeMainUITask), () =>
			{
				Pause();
				m_isSwitchingScene = false;
			}, (Action action) =>
			{
				LogFlow($"OpenBossChallenge target load completed levelId={_1}");
				return GDTribulationBossChallengeMainUITask.StartUITask(currentIntent, entryId, -1, action);
			}, () =>
			{
				LogFlow($"OpenBossChallenge failed levelId={_1}");
				m_isSwitchingScene = false;
			});
		}
	}

	private void SwitchToScene(GDTribulationMainType4SceneType _1, int _1)
	{
		if (m_isSwitchingScene)
		{
			LogFlow($"SwitchToScene ignored: switching targetScene={_1}, levelId={_1}");
			return;
		}
		if (_1 == SceneType)
		{
			LogFlow($"SwitchToScene same scene targetScene={_1}, levelId={_1}");
			if (_1 > 0)
			{
				m_curSelectLevelId = _1;
			}
			StartUpdatePipeLine();
			return;
		}
		LogFlow($"SwitchToScene start currentScene={SceneType}, targetScene={_1}, levelId={_1}");
		Type sceneTaskType = GetSceneTaskType(_1);
		if (sceneTaskType == null)
		{
			LogFlow($"SwitchToScene unsupported targetScene={_1}");
			return;
		}
		UIIntent returnIntent = GetReturnIntentForSceneSwitch();
		int entryId = m_entryId;
		m_isSwitchingScene = true;
		GDTribulationTransitionUITask.StartTransitionPipeline(m_currIntent, sceneTaskType, () =>
		{
			m_isSwitchingScene = false;
			Stop();
		}, (Action action) => StartTargetSceneUITask(_1, returnIntent, entryId, _1, action), () =>
		{
			LogFlow($"SwitchToScene failed targetScene={_1}, levelId={_1}");
			m_isSwitchingScene = false;
		});
	}

	private static GDTribulationMainType4UITaskBase StartTargetSceneUITask(GDTribulationMainType4SceneType _1, UIIntent _1, int _1, int _1, Action _1)
	{
		return _1 switch
		{
			GDTribulationMainType4SceneType.HouShan => (GDTribulationMainType4UITaskBase)GDTribulationMainType4HouShanUITask.StartUITask(_1, _1, _1, null, _1), 
			GDTribulationMainType4SceneType.QianShan => GDTribulationMainType4UITask.StartQianShanUITask(_1, _1, _1, null, _1), 
			_ => null, 
		};
	}

	private static Type GetSceneTaskType(GDTribulationMainType4SceneType _1)
	{
		return _1 switch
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

	private int GetCurrentLeaderId(ConfigDataGDTribulationEntryInfo _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(m_entryId);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			return gDTribulationEntryInfo.LeaderCharId;
		}
		return _1.DefaultLeaderId;
	}

	private void TryPlayMapProcessState()
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			m_mainCtrl?.FinishMapFxProcessStateByConfig();
			m_isWaitingGuideForMapState = true;
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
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
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		if (!(m_mainCtrl == null))
		{
			EnableUIInput(false, true);
			m_mainCtrl.PlayMapProcessState(OnMapProcessStateEnd);
		}
	}

	private void OnMapProcessStateEnd()
	{
		EnableUIInput(true, true);
	}

	private void OnGuideStepGroupFinished(int _1)
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		if (m_isWaitingGuideForMapState)
		{
			TryPlayMapProcessState();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_levelFromBattleId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelFromBattle);
			uIIntentCustom.SetParam(ParamKey_LevelFromBattle, 0);
		}
	}

	private void LogFlow(string _1)
	{
		Debug.Log($"[GDTribulationMainType4UITask] task={TaskName}, scene={SceneType}, {_1}");
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.GDTribulation_MoveToLevel, OnEventMoveToLevel);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GDTribulation_MoveToLevel, OnEventMoveToLevel);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		m_isWaitingGuideForMapState = false;
		m_isWaitingCommonVisibleGateForMapState = false;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	protected void ClearPipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().ClearUpdateMask((int)_1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ChuanCheng");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
