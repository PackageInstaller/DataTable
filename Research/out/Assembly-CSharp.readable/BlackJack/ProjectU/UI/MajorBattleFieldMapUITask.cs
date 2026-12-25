using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapUITask : UITask
{
	private enum BubbleCompletionMode
	{
		AfterStarted,
		AfterVoiceFinished
	}

	private sealed class BubbleRequest
	{
		public ConfigDataMajorBattleFieldPresentationInfo m_presentation;

		public int m_commanderId;

		public Action<bool> m_onCompleted;

		public uint m_playingId;

		public volatile bool m_voiceFinished;
	}

	private readonly Queue<BubbleRequest> m_bubbleQueue = new Queue<BubbleRequest>();

	private BubbleRequest m_activeBubble;

	private bool m_initializeBubbleDisplay;

	private readonly Queue<KeyValuePair<UIProcess, bool>> m_presentationQueue = new Queue<KeyValuePair<UIProcess, bool>>();

	private UIProcess m_presentationProcess;

	private Action m_pendingPresentationAfterRefresh;

	private int m_entryId;

	private int m_selectedTeam;

	private bool m_pendingTeamFocus;

	private MajorBattleFieldRunInfo m_run;

	private MajorBattleFieldMap m_map;

	private readonly HashSet<int> m_reachable = new HashSet<int>();

	private MajorBattleFieldMapUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldMap",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoBattleMapUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldMapModels",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoMapModels3DPrefab.prefab",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldMap",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldMapUIController"),
			m_ctrlName = "MajorBattleFieldMapUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldMapModels",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldMapModelUIController"),
			m_ctrlName = "MajorBattleFieldMapModelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	private void InitializeBubbleDisplay()
	{
		ConfigDataMajorBattleFieldPresentationInfo configDataMajorBattleFieldPresentationInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPresentationInfo(108);
		if (configDataMajorBattleFieldPresentationInfo != null && ValidatePresentation(configDataMajorBattleFieldPresentationInfo) && configDataMajorBattleFieldPresentationInfo.PresentationType == 2 && configDataMajorBattleFieldPresentationInfo.P1 == 0)
		{
			m_ctrl.ApplyBubble(configDataMajorBattleFieldPresentationInfo, 0);
		}
		else
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场气泡] 默认表现108必须是猫旁白", LogType.Error);
		}
	}

	private UIProcess CreateBubbleProcess(ConfigDataMajorBattleFieldPresentationInfo p1, int p2, BubbleCompletionMode p3)
	{
		return new CustomUIProcess((Action<bool> action) =>
		{
			BubbleRequest item = new BubbleRequest
			{
				m_presentation = p1,
				m_commanderId = p2,
				m_onCompleted = ((p3 == BubbleCompletionMode.AfterVoiceFinished) ? action : null)
			};
			m_bubbleQueue.Enqueue(item);
			PumpBubbles();
			if (p3 == BubbleCompletionMode.AfterStarted)
			{
				action(obj: true);
			}
		}, UIProcess.ProcessExecMode.Serial);
	}

	private void PumpBubbles()
	{
		while (true)
		{
			if (m_activeBubble != null)
			{
				if (!m_activeBubble.m_voiceFinished)
				{
					break;
				}
				BubbleRequest activeBubble = m_activeBubble;
				m_activeBubble = null;
				if (activeBubble.m_onCompleted != null)
				{
					activeBubble.m_onCompleted(obj: true);
				}
				continue;
			}
			if (m_bubbleQueue.Count == 0)
			{
				break;
			}
			BubbleRequest request = m_bubbleQueue.Dequeue();
			m_activeBubble = request;
			m_ctrl.ApplyBubble(request.m_presentation, request.m_commanderId);
			if (!string.IsNullOrEmpty(request.m_presentation.Voice) && AudioManager4Wwise.Instance != null && AudioManager4Wwise.Instance.GetProvider() != null)
			{
				request.m_playingId = AudioManager4Wwise.Instance.PlayVoice(request.m_presentation.Voice, m_ctrl.m_narrationPanel, () =>
				{
					request.m_voiceFinished = true;
				});
				if (request.m_playingId == 0)
				{
					MajorBattleFieldLogUtil.LogRelease("[大战场气泡] 语音启动失败 Id:" + request.m_presentation.ID + " Voice:" + request.m_presentation.Voice, LogType.Warning);
				}
			}
			if (request.m_playingId == 0)
			{
				request.m_voiceFinished = true;
			}
		}
	}

	private void CancelBubbles()
	{
		BubbleRequest activeBubble = m_activeBubble;
		m_activeBubble = null;
		m_bubbleQueue.Clear();
		if (activeBubble != null && activeBubble.m_playingId != 0 && AudioManager4Wwise.Instance != null && AudioManager4Wwise.Instance.GetProvider() != null)
		{
			AudioManager4Wwise.Instance.StopPlayingID(activeBubble.m_playingId);
		}
	}

	private void EnqueueProcess(UIProcess p1, bool p2)
	{
		if (p1 != null)
		{
			m_presentationQueue.Enqueue(new KeyValuePair<UIProcess, bool>(p1, p2));
		}
	}

	private UIProcess CreatePresentation(ConfigDataMajorBattleFieldPresentationInfo p1, int p2, BubbleCompletionMode p3)
	{
		if (p1.PresentationType == 4)
		{
			return m_ctrl.CreateGridGuideProcess(p1.P1, p1.P2);
		}
		if (p1.PresentationType == 2)
		{
			return CreateBubbleProcess(p1, p2, p3);
		}
		if (p1.PresentationType == 3)
		{
			return new CustomUIProcess((Action<bool> p4) =>
			{
				MajorBattleFieldNotificationUITask.Open(p1, p4);
			}, UIProcess.ProcessExecMode.Serial);
		}
		if (p1.PresentationType == 1)
		{
			if (p1.P1 > 0)
			{
				return ProjectUUIProcessFactory.CreateDialogProcess(this, p1.P1);
			}
			MajorBattleFieldLogUtil.LogRelease("[大战场] 剧情 Dialog ID 无效 PresentationId:" + p1.ID + " P1:" + p1.P1, LogType.Error);
			return null;
		}
		MajorBattleFieldLogUtil.LogRelease("[大战场] 未支持的表现类型 PresentationId:" + p1.ID + " Type:" + p1.PresentationType, LogType.Error);
		return null;
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		PlayNextPresentation();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running)
		{
			PumpBubbles();
			PlayNextPresentation();
		}
	}

	private void PlayNextPresentation()
	{
		if (State != TaskState.Running || m_currPipeLineCtx.m_isRuning || m_presentationProcess != null || m_presentationQueue.Count == 0 || (CommonUITask.Instance != null && CommonUITask.Instance.IsCommonVisibleGateBlocked()))
		{
			return;
		}
		KeyValuePair<UIProcess, bool> keyValuePair = m_presentationQueue.Dequeue();
		m_presentationProcess = keyValuePair.Key;
		PlayUIProcess(keyValuePair.Key, keyValuePair.Value, (UIProcess p1, bool p2) =>
		{
			if (m_presentationProcess == p1)
			{
				m_presentationProcess = null;
				if (!p2)
				{
					MajorBattleFieldLogUtil.LogRelease("[大战场表现][未完成] EntryId:" + m_entryId + " Process:" + p1.GetType().Name + " TaskState:" + State.ToString() + " DiscardCount:" + m_presentationQueue.Count, LogType.Warning);
					m_presentationQueue.Clear();
					CancelBubbles();
					FinishMapPresentation();
				}
				else
				{
					MajorBattleFieldLogUtil.LogRelease("[大战场表现][播放完成] EntryId:" + m_entryId + " Process:" + p1.GetType().Name + " RemainingCount:" + m_presentationQueue.Count);
					PlayNextPresentation();
				}
			}
		});
	}

	private void StopPresentationProcesses()
	{
		UIProcess presentationProcess = m_presentationProcess;
		if (presentationProcess != null || m_presentationQueue.Count > 0)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场表现][取消] EntryId:" + m_entryId + " Process:" + ((presentationProcess == null) ? "None" : presentationProcess.GetType().Name) + " TaskState:" + State.ToString() + " DiscardCount:" + m_presentationQueue.Count);
		}
		m_presentationProcess = null;
		m_presentationQueue.Clear();
		CancelBubbles();
		MajorBattleFieldMapUIController.PresentationGroup.Cancel(presentationProcess);
		UIManager.Instance.StopUITask("MajorBattleFieldSwitchDaysUITask");
		UIManager.Instance.StopUITask("MajorBattleFieldNotificationUITask");
		if (m_ctrl != null)
		{
			FinishMapPresentation();
		}
	}

	private void FinishMapPresentation()
	{
		if (!(m_ctrl == null))
		{
			m_ctrl.ClearMapPresentation();
			MajorBattleFieldRunInfo p = m_playerContext.GamePlayer._0024pDe(m_entryId);
			m_ctrl.ApplyCurrentMapDisplay(p);
		}
	}

	private static bool ValidatePresentation(ConfigDataMajorBattleFieldPresentationInfo p1)
	{
		if (p1.ID <= 0 || p1.PresentationType < 1 || p1.PresentationType > 4 || p1.PlayMode < 0 || p1.PlayMode > 1)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 客户端表现类型或播放方式非法：" + p1.ID, LogType.Error);
			return false;
		}
		if (p1.PresentationType == 2 && (p1.P1 < 0 || p1.P1 > 1 || p1.P2 < 0 || p1.P2 > 1))
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 客户端气泡头像或样式参数非法：" + p1.ID, LogType.Error);
			return false;
		}
		if (p1.PresentationType == 4 && (p1.P1 <= 0 || p1.P2 < 0 || p1.P2 > 4))
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 手指表现参数非法 PresentationId:" + p1.ID, LogType.Error);
			return false;
		}
		return true;
	}

	private void PresentNewRunEntered()
	{
		MajorBattleFieldPresentationEvaluation evaluation = MajorBattleFieldPresentationResolver.Resolve(m_entryId, MajorBattleFieldPresentationSource.NewRun);
		m_initializeBubbleDisplay = true;
		m_pendingPresentationAfterRefresh = () =>
		{
			int day = m_run.Day;
			EnqueueProcess(new CustomUIProcess((Action<bool> p1) =>
			{
				MajorBattleFieldSwitchDaysUITask.Open(0, day, p1);
			}, UIProcess.ProcessExecMode.Serial), p2: true);
			EnqueueConfiguredPresentations(evaluation);
			EnqueueMapPresentationEnd();
		};
	}

	private void PresentExistingRunEntered()
	{
		MajorBattleFieldPresentationEvaluation evaluation = MajorBattleFieldPresentationResolver.Resolve(m_entryId, MajorBattleFieldPresentationSource.Entry);
		m_initializeBubbleDisplay = true;
		m_pendingPresentationAfterRefresh = () =>
		{
			EnqueueConfiguredPresentations(evaluation);
			EnqueueMapPresentationEnd();
		};
	}

	private void PresentMoveSucceeded(int p1, List<int> p2, int p3, MajorBattleFieldOperationResultInfo p4)
	{
		MajorBattleFieldPresentationEvaluation evaluation = MajorBattleFieldPresentationResolver.Resolve(m_entryId, MajorBattleFieldPresentationSource.MoveCompleted, p4, p1, p3);
		evaluation.SplitMoveRules(out var moveRuleIds, out var resultRuleIds);
		MajorBattleFieldLocalRecord.TryRecordArrival(m_entryId, p3);
		m_selectedTeam = 0;
		m_pendingPresentationAfterRefresh = () =>
		{
			EnqueueConfiguredPresentations(evaluation, moveRuleIds);
			EnqueueProcess(m_ctrl.CreateMoveProcess(p1, p2, p3), p2: true);
			EnqueueMapEffects(p4);
			EnqueueConfiguredPresentations(evaluation, resultRuleIds);
			EnqueueMapPresentationEnd();
		};
		StartUpdatePipeLine();
	}

	private void PresentBattleReturned(int p1, List<int> p2, int p3, MajorBattleFieldOperationResultInfo p4)
	{
		MajorBattleFieldPresentationEvaluation evaluation = MajorBattleFieldPresentationResolver.Resolve(m_entryId, MajorBattleFieldPresentationSource.BattleReturned, p4, p1, p3);
		if (p3 > 0)
		{
			MajorBattleFieldLocalRecord.TryRecordArrival(m_entryId, p3);
		}
		m_selectedTeam = 0;
		m_pendingPresentationAfterRefresh = () =>
		{
			EnqueueProcess(m_ctrl.CreateMoveProcess(p1, p2, p3), p2: true);
			EnqueueMapEffects(p4);
			EnqueueConfiguredPresentations(evaluation);
			EnqueueMapPresentationEnd();
		};
	}

	private void PresentDayChanged(int p1, MajorBattleFieldOperationResultInfo p2)
	{
		int nextDay = m_playerContext.GamePlayer._0024pDe(m_entryId).Day;
		MajorBattleFieldPresentationEvaluation evaluation = MajorBattleFieldPresentationResolver.Resolve(m_entryId, MajorBattleFieldPresentationSource.DayEnded, p2);
		m_presentationProcess = new CustomUIProcess((Action<bool> p3) =>
		{
			MajorBattleFieldSwitchDaysUITask.Open(p1, nextDay, p3);
		}, UIProcess.ProcessExecMode.Serial);
		PlayUIProcess(m_presentationProcess, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_presentationProcess == uIProcess)
			{
				m_presentationProcess = null;
				m_selectedTeam = 0;
				m_pendingPresentationAfterRefresh = null;
				if (flag)
				{
					m_pendingPresentationAfterRefresh = () =>
					{
						EnqueueMapEffects(p2);
						EnqueueConfiguredPresentations(evaluation);
						EnqueueMapPresentationEnd();
					};
				}
				StartUpdatePipeLine();
			}
		});
	}

	public void PresentBeforeBattle(int p1, int p2, int p3, int p4, UIIntent p5)
	{
		if (State != TaskState.Running || m_entryId != p1 || m_ctrl == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场战前] 成功回执对应地图已失效 EntryId:" + p1, LogType.Error);
			return;
		}
		EnqueueConfiguredPresentations(MajorBattleFieldPresentationResolver.Resolve(p1, MajorBattleFieldPresentationSource.BeforeBattle, null, p2, 0, p3));
		EnqueueProcess(new CustomUIProcess((Action<bool> action) =>
		{
			BattleStaticVar.PreIntent = p5;
			action(obj: true);
			Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_MajorBattleField, p4, null);
		}, UIProcess.ProcessExecMode.Serial), p2: true);
	}

	private void PresentReconnected()
	{
		CancelPresentation();
		m_selectedTeam = 0;
		MajorBattleFieldPresentationEvaluation evaluation = MajorBattleFieldPresentationResolver.Resolve(m_entryId, MajorBattleFieldPresentationSource.Entry);
		m_pendingPresentationAfterRefresh = () =>
		{
			EnqueueConfiguredPresentations(evaluation);
			EnqueueMapPresentationEnd();
		};
		StartUpdatePipeLine();
	}

	private void CancelPresentation()
	{
		m_pendingPresentationAfterRefresh = null;
		m_pendingTeamFocus = false;
		StopPresentationProcesses();
	}

	private void EnqueuePresentationAfterRefresh()
	{
		if (m_initializeBubbleDisplay)
		{
			InitializeBubbleDisplay();
			m_initializeBubbleDisplay = false;
		}
		Action pendingPresentationAfterRefresh = m_pendingPresentationAfterRefresh;
		m_pendingPresentationAfterRefresh = null;
		pendingPresentationAfterRefresh?.Invoke();
	}

	private void EnqueueMapPresentationEnd()
	{
		EnqueueProcess(new CustomUIProcess((Action<bool> p1) =>
		{
			FinishMapPresentation();
			p1(obj: true);
		}, UIProcess.ProcessExecMode.Serial), p2: true);
	}

	private void EnqueueMapEffects(MajorBattleFieldOperationResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_ctrl.PrepareMapPresentation(p1, m_run.Difficulty);
		EnqueueProcess(m_ctrl.CreateAutomaticChanges(p1, 0, m_run.Difficulty), p2: true);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int triggeredEventId in p1.TriggeredEventIds)
		{
			if (hashSet.Add(triggeredEventId))
			{
				EnqueueProcess(m_ctrl.CreateAutomaticChanges(p1, triggeredEventId, m_run.Difficulty), p2: true);
				ConfigDataMajorBattleFieldEventInfo configDataMajorBattleFieldEventInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEventInfo(triggeredEventId);
				ConfigDataMajorBattleFieldEventEffectInfo configDataMajorBattleFieldEventEffectInfo = ((configDataMajorBattleFieldEventInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEventEffectInfo(configDataMajorBattleFieldEventInfo.EffectId));
				if (configDataMajorBattleFieldEventEffectInfo != null && configDataMajorBattleFieldEventEffectInfo.Type == MajorBattleFieldEventEffectType.MajorBattleFieldEventEffectType_Dialog)
				{
					EnqueueProcess(ProjectUUIProcessFactory.CreateDialogProcess(this, configDataMajorBattleFieldEventEffectInfo.P1), p2: false);
				}
			}
		}
	}

	private void EnqueueConfiguredPresentations(MajorBattleFieldPresentationEvaluation p1, IEnumerable<int> p2 = null, BubbleCompletionMode p3 = BubbleCompletionMode.AfterStarted)
	{
		foreach (ConfigDataMajorBattleFieldPresentationInfo presentation in p1.GetSortedPresentations(p2))
		{
			if (!ValidatePresentation(presentation))
			{
				continue;
			}
			UIProcess uIProcess = CreatePresentation(presentation, p1.CommanderId, p3);
			if (uIProcess != null)
			{
				MajorBattleFieldMapUIController.PresentationGroup presentationGroup = new MajorBattleFieldMapUIController.PresentationGroup();
				presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
				{
					MajorBattleFieldLogUtil.LogRelease("[大战场配置表现][开始] Source:" + p1.Source.ToString() + " Id:" + presentation.ID + " SortId:" + presentation.SortId + " Type:" + presentation.PresentationType + " BubbleMode:" + p3);
					action(obj: true);
				}, UIProcess.ProcessExecMode.Serial));
				presentationGroup.AddChild(uIProcess);
				EnqueueProcess(presentationGroup, presentation.PresentationType != 1 && presentation.PresentationType != 2);
			}
		}
	}

	public MajorBattleFieldMapUITask(string p1)
		: base(p1)
	{
	}

	public static void StartUITask(UIIntent p1, int p2, MajorBattleFieldOperationResultInfo p3 = null, Action<bool> p4 = null, bool p5 = false)
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldMapUITask.StartUITask EntryId:" + p2);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "MajorBattleFieldMapUITask");
		uIIntentReturnable.SetParam("EntryId", p2);
		uIIntentReturnable.SetParam("OpeningChanges", p3);
		uIIntentReturnable.SetParam("IsNewRun", p5);
		uIIntentReturnable.SetParam("InitializePresentation", true);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_initializeBubbleDisplay = true;
		ReadIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ReadIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		ReadIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void ReadIntent(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)p1;
		bool flag = uIIntentCustom.GetStructParam<bool>("InitializePresentation") || m_initializeBubbleDisplay;
		uIIntentCustom.SetParam("InitializePresentation", false);
		m_initializeBubbleDisplay = flag;
		bool structParam = uIIntentCustom.GetStructParam<bool>("IsNewRun");
		uIIntentCustom.SetParam("IsNewRun", false);
		int structParam2 = uIIntentCustom.GetStructParam<int>("EntryId");
		if (m_entryId != structParam2)
		{
			CancelPresentation();
			m_selectedTeam = 0;
		}
		m_entryId = structParam2;
		if (m_selectedTeam != 0 && !m_playerContext.GamePlayer._0024fDe(m_entryId, m_selectedTeam, out var p2))
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 清理失效移动选择 EntryId:" + m_entryId + " TeamId:" + m_selectedTeam + " Error:" + p2);
			m_selectedTeam = 0;
		}
		MajorBattleFieldOperationResultInfo classParam = uIIntentCustom.GetClassParam<MajorBattleFieldOperationResultInfo>("BattleChanges");
		if (classParam != null)
		{
			int structParam3 = uIIntentCustom.GetStructParam<int>("BattleArrivedGridId");
			int structParam4 = uIIntentCustom.GetStructParam<int>("BattleMoveTeam");
			List<int> classParam2 = uIIntentCustom.GetClassParam<List<int>>("BattleMovePath");
			uIIntentCustom.SetParam("BattleMoveTeam", 0);
			uIIntentCustom.SetParam("BattleMovePath", null);
			PresentBattleReturned(structParam4, classParam2, structParam3, classParam);
			uIIntentCustom.SetParam("BattleChanges", null);
			uIIntentCustom.SetParam("BattleArrivedGridId", 0);
		}
		else if (structParam)
		{
			PresentNewRunEntered();
		}
		else if (flag)
		{
			PresentExistingRunEntered();
		}
		uIIntentCustom.SetParam("OpeningChanges", null);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		SceneLayerBase sceneLayerBase = m_layerArray[1];
		if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(sceneLayerBase);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldMapUIController)m_uiCtrlArray[0];
		m_ctrl.SetModelLayer((MajorBattleFieldMapModelUIController)m_uiCtrlArray[1]);
		m_ctrl.SetButtonClickListener("m_back", OnBack);
		m_ctrl.SetButtonClickListener("m_help", OnHelp);
		m_ctrl.SetButtonClickListener("m_endDay", OnEndDay);
		m_ctrl.SetButtonClickListener("m_deploy", OnDeploy);
		m_ctrl.SetButtonClickListener("m_difficulty", OnDifficulty);
		m_ctrl.SetButtonClickListener("m_supplyButton", OnSupply);
		m_ctrl.EventOnTeam += OnTeam;
		m_ctrl.EventOnGrid += OnGrid;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_reachable.Clear();
		m_run = m_playerContext.GamePlayer._0024pDe(m_entryId);
		m_map = null;
		int p;
		if (m_run == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P04 missing run EntryId:" + m_entryId, LogType.Error);
		}
		else if (!m_playerContext.GamePlayer._0024kDe(m_entryId, out m_map, out p) || m_map == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 刷新地图查询失败 EntryId:" + m_entryId + " Error:" + p, LogType.Error);
		}
		else
		{
			if (m_selectedTeam == 0)
			{
				return;
			}
			if (m_map._0024dbc(m_selectedTeam, out var p2, out p))
			{
				foreach (MajorBattleFieldReachableGridInfo item in p2)
				{
					if (item.PathGridCount > 0)
					{
						m_reachable.Add(item.GridId);
					}
				}
				return;
			}
			MajorBattleFieldLogUtil.LogRelease("[大战场] 刷新可达范围失败 EntryId:" + m_entryId + " TeamId:" + m_selectedTeam + " Error:" + p, LogType.Error);
		}
	}

	protected override void UpdateView()
	{
		if (m_run == null)
		{
			return;
		}
		bool p = TryGetEndDayWarnings(out var p2, out var p3, p3: false) && !p2 && !p3;
		m_ctrl.Refresh(m_run, m_selectedTeam, m_reachable, m_playerContext.GamePlayer._0024jDe(m_entryId), p3, p);
		if (m_pendingTeamFocus)
		{
			EnqueueProcess(m_ctrl.CreateTeamFocusProcess(m_selectedTeam), p2: true);
			m_pendingTeamFocus = false;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_currPipeLineCtx.m_isTaskResume && m_selectedTeam != 0)
			{
				EnqueueProcess(m_ctrl.CreateTeamFocusProcess(m_selectedTeam), p2: true);
			}
			else
			{
				ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId);
				m_ctrl.FocusGridImmediately(ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapInfo(configDataMajorBattleFieldEntryInfo.MapId).HomeGridId);
			}
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
		}
		EnqueuePresentationAfterRefresh();
	}

	private void OnTeam(int p1)
	{
		if (p1 != 0)
		{
			if (!m_playerContext.GamePlayer._0024fDe(m_entryId, p1, out var p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				return;
			}
			if (!m_playerContext.GamePlayer._0024nDe(m_entryId, p1, out var _, out p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				return;
			}
			m_pendingTeamFocus = true;
		}
		m_selectedTeam = p1;
		if (p1 == 0)
		{
			m_pendingTeamFocus = false;
		}
		StartUpdatePipeLine();
	}

	private void OnGrid(int p1)
	{
		MajorBattleFieldMap p2;
		int p3;
		MajorBattleFieldPathInfo p4;
		if (m_selectedTeam == 0)
		{
			MajorBattleFieldGridInfo majorBattleFieldGridInfo = m_playerContext.GamePlayer._0024qDe(m_entryId, p1);
			if (majorBattleFieldGridInfo != null && majorBattleFieldGridInfo.Owner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy)
			{
				MajorBattleFieldLevelDetailUITask.OpenPreview(m_entryId, p1);
			}
		}
		else if (!m_playerContext.GamePlayer._0024kDe(m_entryId, out p2, out p3) || !p2._0024Cbc(m_selectedTeam, p1, out p4, out p3))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
		}
		else
		{
			if (p4.PathGridCount == 0)
			{
				return;
			}
			if (p4.RequiresBattle)
			{
				MajorBattleFieldLevelDetailUITask.Open(m_entryId, m_selectedTeam, p4.PathGridIds, m_currIntent);
				return;
			}
			if (!m_playerContext.GamePlayer._0024FDe(m_entryId, m_selectedTeam, p4.PathGridIds, out p3))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
				return;
			}
			int destination = p1;
			int movingTeam = m_selectedTeam;
			List<int> movingPath = new List<int>(p4.PathGridIds);
			new MajorBattleFieldTeamMoveReqNetTask(m_entryId, m_selectedTeam, p4.PathGridIds).Send((MajorBattleFieldTeamMoveReqNetTask majorBattleFieldTeamMoveReqNetTask) =>
			{
				if (majorBattleFieldTeamMoveReqNetTask.Result == 0 && State == TaskState.Running)
				{
					PresentMoveSucceeded(movingTeam, movingPath, destination, majorBattleFieldTeamMoveReqNetTask.Changes);
				}
			});
		}
	}

	private void OnEndDay(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024gDe(m_entryId, out var p2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
		}
		else
		{
			if (!TryGetEndDayWarnings(out var p3, out var p4))
			{
				return;
			}
			if ((!p3 && !p4) || !MessageBox.NeedConfirm(ENMessageBoxConfirmMask.MajorBattleFieldEndDay))
			{
				SendEndDay();
				return;
			}
			bool skipNext = false;
			StringTableId p5;
			if (p3 & p4)
			{
				p5 = StringTableId.StringTableId_MajorBattleFieldEndDayBothConfirm;
			}
			else
			{
				p5 = (p3 ? StringTableId.StringTableId_MajorBattleFieldEndDayActionConfirm : StringTableId.StringTableId_MajorBattleFieldEndDayDeployConfirm);
			}
			MessageBox.Show(ConfigDataUtils._0024thb(p5), () =>
			{
				if (State == TaskState.Running)
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.MajorBattleFieldEndDay, !skipNext);
					SendEndDay();
				}
			}, null, (bool flag) =>
			{
				skipNext = flag;
			}, ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldDoNotRemind));
		}
	}

	private bool TryGetEndDayWarnings(out bool p1, out bool p2, bool p3 = true)
	{
		p1 = false;
		p2 = false;
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = m_playerContext.GamePlayer._0024pDe(m_entryId);
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId);
		if (majorBattleFieldRunInfo == null || configDataMajorBattleFieldEntryInfo == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (MajorBattleFieldTeamInfo value in majorBattleFieldRunInfo.Teams.Values)
		{
			if (!value.IsDeployed)
			{
				continue;
			}
			foreach (int deputyCharId in value.DeputyCharIds)
			{
				hashSet.Add(deputyCharId);
			}
			if (!m_playerContext.GamePlayer._0024lDe(m_entryId, value.TeamId, out var p4, out var p5))
			{
				if (p3)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(p5);
				}
				return false;
			}
			if (p4 > 0)
			{
				p1 = true;
			}
		}
		List<int> list = new List<int>();
		foreach (int deputyCharId2 in majorBattleFieldRunInfo.DeputyCharIds)
		{
			if (!hashSet.Contains(deputyCharId2) && list.Count < configDataMajorBattleFieldEntryInfo.MinDeployDeputyCount)
			{
				list.Add(deputyCharId2);
			}
		}
		foreach (MajorBattleFieldTeamInfo value2 in majorBattleFieldRunInfo.Teams.Values)
		{
			if (!value2.IsDeployed && m_playerContext.GamePlayer._0024GDe(m_entryId, value2.TeamId, list, out var _))
			{
				p2 = true;
				break;
			}
		}
		return true;
	}

	private void SendEndDay()
	{
		if (State != TaskState.Running)
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024gDe(m_entryId, out var p))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p);
			return;
		}
		int previousDay = m_playerContext.GamePlayer._0024pDe(m_entryId).Day;
		new MajorBattleFieldDayEndReqNetTask(m_entryId).Send((MajorBattleFieldDayEndReqNetTask majorBattleFieldDayEndReqNetTask) =>
		{
			if (majorBattleFieldDayEndReqNetTask.Result == 0 && State == TaskState.Running)
			{
				PresentDayChanged(previousDay, majorBattleFieldDayEndReqNetTask.Changes);
			}
		});
	}

	private void OnBack(UIControllerBase p1)
	{
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnHelp(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_MajorBattleField);
	}

	private void OnDeploy(UIControllerBase p1)
	{
		MajorBattleFieldDeployUITask.Open(m_entryId, m_currIntent);
	}

	private void OnDifficulty(UIControllerBase p1)
	{
		MajorBattleFieldDifficultyUITask.Open(m_entryId, m_currIntent);
	}

	private void OnSupply(UIControllerBase p1)
	{
		MajorBattleFieldBattleSupplyUITask.Show(m_entryId);
	}

	protected override void OnReconnectInitEnd()
	{
		PresentReconnected();
	}

	protected override void OnPause()
	{
		if (m_ctrl != null)
		{
			m_ctrl.CancelPanelPresentation();
		}
		CancelPresentation();
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (m_ctrl != null)
		{
			m_ctrl.CancelPanelPresentation();
		}
		CancelPresentation();
		if (m_ctrl != null)
		{
			m_ctrl.EventOnTeam -= OnTeam;
			m_ctrl.EventOnGrid -= OnGrid;
		}
		m_selectedTeam = 0;
		base.OnStop();
		m_ctrl = null;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_Menu_Loading");
	}
}
