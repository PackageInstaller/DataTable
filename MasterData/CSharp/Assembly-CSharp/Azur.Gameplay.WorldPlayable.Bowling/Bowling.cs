using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PhysicsSimulation;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.Bowling;

public class Bowling : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private sealed class PinCollisionContext
	{
		private readonly Bowling m_Owner;

		public int PinId { get; private set; }

		public Action<Collision> Callback { get; }

		public PinCollisionContext(Bowling owner, int pinId)
		{
			m_Owner = owner;
			PinId = pinId;
			Callback = OnCollisionEnter;
		}

		public void SetPinId(int pinId)
		{
			PinId = pinId;
		}

		private void OnCollisionEnter(Collision collision)
		{
			m_Owner.OnPinCollisionEnter(PinId, collision);
		}
	}

	private sealed class PinDisappearContext
	{
		private readonly Bowling m_Owner;

		private readonly string m_StateName;

		private readonly WorldUnitVirtualStateComponent m_VirtualStateComp;

		public int PinId { get; }

		public AzurUnitInstanceComponentBase InstanceComp { get; }

		private int CallbackKey { get; set; }

		public PinDisappearContext(Bowling owner, int pinId, string stateName, WorldUnitVirtualStateComponent virtualStateComp, AzurUnitInstanceComponentBase instanceComp)
		{
			m_Owner = owner;
			PinId = pinId;
			m_StateName = stateName;
			m_VirtualStateComp = virtualStateComp;
			InstanceComp = instanceComp;
		}

		public void Register()
		{
			CallbackKey = m_VirtualStateComp.RegisterCallbacks(OnAllPerformancesComplete, OnPerformancesCanceled);
		}

		public void Deregister()
		{
			if (CallbackKey != 0)
			{
				m_VirtualStateComp.DeregisterCallbacks(CallbackKey);
				CallbackKey = 0;
			}
		}

		private void OnAllPerformancesComplete(string controllerName, string stateName)
		{
			if (!(stateName != m_StateName))
			{
				m_Owner.OnPinDisappearStateComplete(this);
			}
		}

		private void OnPerformancesCanceled(string controllerName, string stateName)
		{
			if (!(stateName != m_StateName))
			{
				m_Owner.OnPinDisappearStateComplete(this);
			}
		}
	}

	private const string SfxSegmentStar = "Play_SFX_World_GPO_Puzzle_BSFJQ_Star";

	private const string SfxSegmentReach = "Play_SFX_World_GPO_Puzzle_BSFJQ_Reach";

	private const string MusicTransformKiboStart = "Play_Music_GamePlay_TransformKibo_Start";

	private const string MusicTransformKiboWin = "Stop_Music_GamePlay_TransformKibo_Win";

	private const string MusicTransformKiboStop = "Stop_Music_GamePlay_TransformKibo";

	private const float FallenTiltAngle = 45f;

	private const float NextWaveFallbackDelay = 10f;

	private BlackMaskHandle m_RestartMask;

	private int m_RestartVersion;

	private int m_RestartPhase;

	private float m_RestartDeadline;

	private readonly List<AzurUnitInstanceComponentBase> m_RestartPins = new List<AzurUnitInstanceComponentBase>();

	private readonly Dictionary<int, string> m_PinInitialStates = new Dictionary<int, string>();

	private List<PlayableObjectBase> m_CreatedBowlings = new List<PlayableObjectBase>();

	private readonly HashSet<int> m_HitBowlingIds = new HashSet<int>();

	private readonly HashSet<int> m_DisappearedBowlingIds = new HashSet<int>();

	private readonly Dictionary<TriggerCallback, PinCollisionContext> m_PinCollisionContexts = new Dictionary<TriggerCallback, PinCollisionContext>();

	private readonly Dictionary<int, PinDisappearContext> m_PinDisappearContexts = new Dictionary<int, PinDisappearContext>();

	private bool m_HasCastSkillThisWave;

	private bool m_HasStoppedSkillThisWave;

	private bool m_isChargeSkillRunning;

	private bool m_isLaunchSkillRunning;

	private int m_HitCountAtWaveStart;

	private int m_SettledWave = -1;

	private int m_FallbackWave = -1;

	private float m_NextWaveFallbackRemaining = -1f;

	private readonly BowlingTrajectoryPreview m_TrajectoryPreview = new BowlingTrajectoryPreview();

	private PlayableObjectBase m_StartObj;

	private List<PlayableObjectBase> m_ReboundObjs = new List<PlayableObjectBase>();

	private PlayableSegmentRewardsComponent m_SegmentRewardsComp;

	private List<int> m_SegmentRewardCounts;

	private PageBowlingOptions m_BowlingOptions;

	private PageBowling m_BowlingPage;

	private BowlingCfgData m_InitData;

	private PlayableObjectBase m_NpcObject;

	private PlayableObjectBase m_KiboObject;

	private bool m_NpcCreated;

	private bool m_KiboCreated;

	private bool m_RequestingEntranceInstances;

	private bool m_EntranceReady;

	private int m_WaitChangeMonsterID;

	private bool m_Changed;

	private PlayableUnit m_PlayableUnit;

	private int CurWave { get; set; }

	public int CurHitCount { get; private set; }

	public int MaxHitCount { get; private set; }

	public EBowlingState CurState { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool isUnique => false;

	public void Init(BowlingCfgData initData)
	{
		if (m_NpcObject != null)
		{
			return;
		}
		if (m_PlayableUnit?.node == null)
		{
			MJLog.LogError("【保龄球】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		if (!m_PlayableUnit.TryGetFirstPlayableObject(initData.tagNpc, out var target) || !m_PlayableUnit.TryGetFirstPlayableObject(initData.tagKibo, out var target2))
		{
			MJLog.LogError("【保龄球】入口初始化失败, 玩法:{0} 找不到入口对象, NPC Tag:{1} 奇波 Tag:{2}", m_PlayableUnit.id, initData.tagNpc, initData.tagKibo, ELogModule.Playable);
			return;
		}
		if (target == target2)
		{
			MJLog.LogError("【保龄球】入口初始化失败, 玩法:{0} NPC和奇波指向同一对象:{1}", m_PlayableUnit.id, target.id, ELogModule.Playable);
			return;
		}
		m_NpcObject = target;
		m_KiboObject = target2;
		m_RequestingEntranceInstances = true;
		m_NpcObject.RegisterInstanceDestroyCallback(OnEntranceInstanceDestroyed);
		m_KiboObject.RegisterInstanceDestroyCallback(OnEntranceInstanceDestroyed);
		m_NpcObject.RegisterInstanceCreateCallback(OnEntranceInstanceCreated, invokeCallbackIfCreated: true);
		m_KiboObject.RegisterInstanceCreateCallback(OnEntranceInstanceCreated, invokeCallbackIfCreated: true);
		m_NpcObject.CreateInstance();
		m_KiboObject.CreateInstance();
		m_RequestingEntranceInstances = false;
		TryCompleteEntranceInitialization();
	}

	private void OnEntranceInstanceCreated(AzurUnitInstanceComponentBase instance)
	{
		if (instance.belongObject == m_NpcObject)
		{
			m_NpcCreated = true;
		}
		else
		{
			m_KiboCreated = true;
		}
		if (!m_RequestingEntranceInstances)
		{
			TryCompleteEntranceInitialization();
		}
	}

	private void OnEntranceInstanceDestroyed(AzurUnitInstanceComponentBase instance)
	{
		if (instance.belongObject == m_NpcObject)
		{
			m_NpcCreated = false;
		}
		else
		{
			m_KiboCreated = false;
		}
		m_EntranceReady = false;
	}

	private void TryCompleteEntranceInitialization()
	{
		if (m_EntranceReady)
		{
			return;
		}
		EBowlingState curState = CurState;
		if ((curState == EBowlingState.None || curState == EBowlingState.Idle) && m_NpcCreated && m_KiboCreated)
		{
			m_EntranceReady = true;
			if (CurState == EBowlingState.None)
			{
				InitGameplayData();
			}
			m_InitData.onInit?.Invoke();
		}
	}

	private void InitGameplayData()
	{
		InitBowlingObjs(m_PlayableUnit);
		RegisterSkillEvents();
		SetState(EBowlingState.Idle);
	}

	private void ClearEntranceInstanceCallbacks()
	{
		m_NpcObject.UnregisterInstanceCreateCallback(OnEntranceInstanceCreated);
		m_KiboObject.UnregisterInstanceCreateCallback(OnEntranceInstanceCreated);
		m_NpcObject.UnregisterInstanceDestroyCallback(OnEntranceInstanceDestroyed);
		m_KiboObject.UnregisterInstanceDestroyCallback(OnEntranceInstanceDestroyed);
		m_NpcObject = null;
		m_KiboObject = null;
		m_NpcCreated = false;
		m_KiboCreated = false;
		m_RequestingEntranceInstances = false;
		m_EntranceReady = false;
	}

	private void OnStart()
	{
		if (CurState == EBowlingState.Idle)
		{
			CurWave = 0;
			m_HitCountAtWaveStart = CurHitCount;
			m_SettledWave = -1;
			CancelNextWaveFallback();
			ResetSkillRunningState();
			GetCurWaveTriggers(CurWave);
			StartKiBoTransform();
			OpenBowlingUI();
			OpenSegmentRewardsUI();
			RegisterChallengePagePosition();
			m_PlayableUnit?.AddComponent<PlayablePopupTextComponent>()?.SetVisible(visible: true);
			SetPhysicsMode(ESimulationMode.UnityFixedUpdate);
			SetState(EBowlingState.Start);
			AudioManager.Play("Play_Music_GamePlay_TransformKibo_Start");
			m_InitData?.onStart?.Invoke();
		}
	}

	public void Restart()
	{
		if (CurState != EBowlingState.Start)
		{
			return;
		}
		SetState(EBowlingState.Restarting);
		int restartVersion = ++m_RestartVersion;
		m_RestartPhase = 0;
		m_RestartDeadline = Time.realtimeSinceStartup + 12f;
		CancelNextWaveFallback();
		ResetSkillRunningState();
		m_TrajectoryPreview.Hide();
		m_InitData.onRestart?.Invoke();
		if (CurState != EBowlingState.Restarting || restartVersion != m_RestartVersion)
		{
			return;
		}
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0.3f, 0.3f, 0f, blockInput: true, isContinuous: false, isSkipFadeIn: false, autoClose: false, closeKiboLoading: true, (bool success) =>
		{
			if (restartVersion == m_RestartVersion && CurState == EBowlingState.Restarting)
			{
				if (!success)
				{
					AbortRestart();
				}
				else
				{
					BeginRestart();
				}
			}
		}, (bool success) =>
		{
			if (restartVersion == m_RestartVersion && CurState == EBowlingState.Restarting)
			{
				m_RestartMask = null;
				if (!success || m_RestartPhase != 3)
				{
					AbortRestart();
				}
				else
				{
					m_RestartPhase = 0;
					SetState(EBowlingState.Start);
					RefreshIdleTrajectoryPreview();
					InputManager.SetInputmap(EInputMapType.PageBowling, enableUI: true);
				}
			}
		});
		blackMaskRequest.Source = EBlackMaskSource.Playable;
		BlackMaskHandle blackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
		if (restartVersion == m_RestartVersion && CurState == EBowlingState.Restarting)
		{
			m_RestartMask = blackMaskHandle;
		}
		else
		{
			blackMaskHandle?.Close("BowlingRestartCancelled", 0f);
		}
	}

	private void BeginRestart()
	{
		ClearPinCollision();
		ClearPinDisappearContexts();
		MoveToStart();
		m_CreatedBowlings.Clear();
		m_HitBowlingIds.Clear();
		m_DisappearedBowlingIds.Clear();
		CurWave = 0;
		CurHitCount = 0;
		m_HitCountAtWaveStart = 0;
		m_SettledWave = -1;
		m_HasCastSkillThisWave = false;
		m_HasStoppedSkillThisWave = false;
		m_RestartPins.Clear();
		foreach (PlayableObjectBase newPlayableObject in m_PlayableUnit.NewPlayableObjects)
		{
			if (m_InitData.waveTagList.Contains(newPlayableObject.tag) && newPlayableObject is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
			{
				AzurUnitInstanceComponentBase component = sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
				if (component != null)
				{
					m_RestartPins.Add(component);
				}
			}
		}
		foreach (AzurUnitInstanceComponentBase restartPin in m_RestartPins)
		{
			restartPin.DestroyInstance();
		}
		m_RestartPhase = 1;
	}

	private void UpdateRestart()
	{
		if (Time.realtimeSinceStartup >= m_RestartDeadline)
		{
			MJLog.LogError("【保龄球】重开超时，退出本轮玩法", ELogModule.Playable);
			AbortRestart();
			return;
		}
		if (m_RestartPhase == 1)
		{
			foreach (AzurUnitInstanceComponentBase restartPin in m_RestartPins)
			{
				if (restartPin.createState != EPlayableObjInstanceCreateState.Idle && restartPin.createState != EPlayableObjInstanceCreateState.Destroy)
				{
					return;
				}
			}
			foreach (AzurUnitInstanceComponentBase restartPin2 in m_RestartPins)
			{
				PlayableObjectSpawner belongObject = restartPin2.belongObject;
				if (belongObject != null && belongObject.sealedUnit is WorldUnit worldUnit && m_PinInitialStates.TryGetValue(restartPin2.belongObject.id, out var value))
				{
					worldUnit.GetComponent<WorldUnitVirtualStateComponent>()?.SetVirtualStateDirectly2End(value, forcePlay: true);
				}
			}
			m_RestartPins.Clear();
			CreateWavePins(0);
			m_RestartPhase = 2;
		}
		if (m_RestartPhase != 2)
		{
			return;
		}
		foreach (PlayableObjectBase createdBowling in m_CreatedBowlings)
		{
			if (createdBowling is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
			{
				AzurUnitInstanceComponentBase component = sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
				if (component == null || component.createState != EPlayableObjInstanceCreateState.Created)
				{
					return;
				}
				continue;
			}
			return;
		}
		m_RestartPhase = 3;
		OpenSegmentRewardsUI();
		m_SegmentRewardsComp?.RefreshCount(0);
		m_InitData.onReset?.Invoke();
		if (CurState == EBowlingState.Restarting)
		{
			m_RestartMask?.Close("BowlingRestartReady");
		}
	}

	private void CancelRestart()
	{
		m_RestartVersion++;
		m_RestartPhase = 0;
		m_RestartPins.Clear();
		BlackMaskHandle restartMask = m_RestartMask;
		m_RestartMask = null;
		restartMask?.Close("BowlingStopped", 0f);
	}

	private void AbortRestart()
	{
		CancelRestart();
		SetState(EBowlingState.None);
		PlayableUnitHelper.ResetPlayableUnit(m_PlayableUnit);
	}

	private void ClearPinDisappearContexts()
	{
		foreach (PinDisappearContext value in m_PinDisappearContexts.Values)
		{
			value.Deregister();
		}
		m_PinDisappearContexts.Clear();
	}

	public void NextWave()
	{
		if (CurState == EBowlingState.Start && m_SettledWave == CurWave && CurWave < m_InitData.waveTagList.Count - 1)
		{
			CancelNextWaveFallback();
			CurWave++;
			m_HitCountAtWaveStart = CurHitCount;
			m_HasCastSkillThisWave = false;
			m_HasStoppedSkillThisWave = false;
			ResetSkillRunningState();
			CreateWavePins(CurWave);
			RefreshIdleTrajectoryPreview();
		}
	}

	public void MoveToStartPoint()
	{
		if (CurState == EBowlingState.Start)
		{
			MoveToStart();
		}
	}

	public void SettleCurrentWave()
	{
		if (CurState == EBowlingState.Start && m_SettledWave != CurWave)
		{
			m_SettledWave = CurWave;
			RecordFallenPins();
			SetDisappearState();
			UpdateRank();
			if (CurWave == m_InitData.waveTagList.Count - 1 || CurHitCount >= MaxHitCount)
			{
				OnSuccess();
			}
		}
	}

	public void SetDisappearState()
	{
		string skillEndVirtualState = m_InitData.skillEndVirtualState;
		if (string.IsNullOrEmpty(skillEndVirtualState))
		{
			return;
		}
		int num = 0;
		foreach (PlayableObjectBase createdBowling in m_CreatedBowlings)
		{
			if (m_HitBowlingIds.Contains(createdBowling.id) && !m_DisappearedBowlingIds.Contains(createdBowling.id) && SetDisappearVirtualState(createdBowling, skillEndVirtualState))
			{
				createdBowling.UnregisterInstanceCreateCallback(OnPinInstanceCreated);
				m_DisappearedBowlingIds.Add(createdBowling.id);
				num++;
			}
		}
	}

	private bool SetDisappearVirtualState(PlayableObjectBase po, string stateName)
	{
		if (!(po is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit }))
		{
			return false;
		}
		WorldUnitVirtualStateComponent component = sealedUnit.GetComponent<WorldUnitVirtualStateComponent>();
		AzurUnitInstanceComponentBase component2 = sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
		if (component == null || component2 == null)
		{
			MJLog.LogError("【保龄球】消失保龄球缺少必要组件, poId:{0}", po.id, ELogModule.Playable);
			return false;
		}
		RemovePinDisappearContext(po.id);
		PinDisappearContext pinDisappearContext = new PinDisappearContext(this, po.id, stateName, component, component2);
		m_PinDisappearContexts.Add(po.id, pinDisappearContext);
		pinDisappearContext.Register();
		component.SetVirtualState(stateName, forcePlay: true);
		return true;
	}

	private void OnPinDisappearStateComplete(PinDisappearContext context)
	{
		if (m_PinDisappearContexts.TryGetValue(context.PinId, out var value) && value == context)
		{
			m_PinDisappearContexts.Remove(context.PinId);
			context.Deregister();
			context.InstanceComp.DestroyInstance();
		}
	}

	private void RemovePinDisappearContext(int poId)
	{
		if (m_PinDisappearContexts.TryGetValue(poId, out var value))
		{
			m_PinDisappearContexts.Remove(poId);
			value.Deregister();
		}
	}

	private void GetCurWaveTriggers(int wave)
	{
		if (wave >= 0 && wave < m_InitData.waveTagList.Count)
		{
			string tag = m_InitData.waveTagList.get_Item(wave);
			int count = m_CreatedBowlings.Count;
			m_PlayableUnit.TryGetPlayableObjects(tag, ref m_CreatedBowlings);
			SetupBowlingCollision(count);
		}
	}

	private void CreateWavePins(int wave)
	{
		if (wave < 0 || wave >= m_InitData.waveTagList.Count)
		{
			return;
		}
		int count = m_CreatedBowlings.Count;
		GetCurWaveTriggers(wave);
		for (int i = count; i < m_CreatedBowlings.Count; i++)
		{
			if (m_CreatedBowlings.get_Item(i) is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
			{
				sealedUnit.GetComponent<AzurUnitInstanceComponentBase>()?.CreateInstance();
			}
		}
	}

	private void OnStop()
	{
		if (CurState != EBowlingState.Finished)
		{
			AudioManager.Play("Stop_Music_GamePlay_TransformKibo");
		}
		ClearData();
		SetState(EBowlingState.None);
		m_InitData?.onStop?.Invoke();
	}

	private void OnSuccess()
	{
		SetState(EBowlingState.Finished);
		RemoveListener();
		CancelNextWaveFallback();
		AudioManager.Play("Stop_Music_GamePlay_TransformKibo_Win");
		AzurWorld.ChallengeMgr?.CloseChallengeTarget(immediately: true, "", new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		ResetSkillRunningState();
		CloseBowlingUI();
		CloseSegmentRewardsUI();
		MoveToStart();
		m_TrajectoryPreview.Dispose();
		EndKiBoTransform();
		ClearPinCollision();
		UnregisterSkillEvents();
		m_InitData?.onFinish?.Invoke();
	}

	private void OnTransformExit()
	{
		if (m_Changed)
		{
			EBowlingState curState = CurState;
			if (curState == EBowlingState.Start || curState == EBowlingState.Restarting)
			{
				SetState(EBowlingState.Failed);
				m_Changed = false;
				m_WaitChangeMonsterID = 0;
				RemoveListener();
				CancelRestart();
				CancelNextWaveFallback();
				ResetSkillRunningState();
				UnregisterSkillEvents();
				ClearPinCollision();
				m_TrajectoryPreview.Dispose();
				CloseBowlingUI();
				CloseSegmentRewardsUI();
				AudioManager.Play("Stop_Music_GamePlay_TransformKibo");
				PlayableCommonSettleUIOptions playableCommonSettleUIOptions = ClassManager.Get<PlayableCommonSettleUIOptions>();
				playableCommonSettleUIOptions.IsSuccess = false;
				playableCommonSettleUIOptions.PlaySettleAudio = true;
				playableCommonSettleUIOptions.FailAction = OnTransformExitSettleClosed;
				m_PlayableUnit.AddComponent<PlayableCommonSettleComponent>().ShowCommonSettle(playableCommonSettleUIOptions);
			}
		}
	}

	private void OnTransformExitSettleClosed()
	{
		if (CurState == EBowlingState.Failed)
		{
			PlayableUnit playableUnit = m_PlayableUnit;
			if (playableUnit != null && playableUnit.isRunning)
			{
				SetState(EBowlingState.None);
				AzurWorld.PlayableUnitMgr.TryStopPlayable(m_PlayableUnit);
			}
		}
	}

	private void ResetAll()
	{
		ClearData();
		if (CurState == EBowlingState.Start)
		{
			AudioManager.Play("Stop_Music_GamePlay_TransformKibo");
		}
		SetState(EBowlingState.None);
	}

	private void ClearData()
	{
		ClearEntranceInstanceCallbacks();
		if (CurState == EBowlingState.Failed)
		{
			SetState(EBowlingState.None);
		}
		RemoveListener();
		CancelRestart();
		ClearPinDisappearContexts();
		SetPhysicsMode(ESimulationMode.SimpleRangeDetection);
		CloseSegmentRewardsUI();
		CloseBowlingUI();
		UnregisterChallengePagePosition();
		m_TrajectoryPreview.Dispose();
		EndKiBoTransform();
		ClearPinCollision();
		ClearAllReboundListeners();
		UnregisterSkillEvents();
		m_WaitChangeMonsterID = 0;
		m_HasCastSkillThisWave = false;
		m_HasStoppedSkillThisWave = false;
		m_SettledWave = -1;
		CancelNextWaveFallback();
		ResetSkillRunningState();
		CurWave = 0;
		CurHitCount = 0;
		m_HitCountAtWaveStart = 0;
		MaxHitCount = 0;
		m_PinInitialStates.Clear();
		m_CreatedBowlings.Clear();
		m_HitBowlingIds.Clear();
		m_DisappearedBowlingIds.Clear();
		m_PlayableUnit?.GetComponent<PlayablePopupTextComponent>()?.SetVisible(visible: false);
	}

	private void SetState(EBowlingState nextState)
	{
		if (nextState != CurState)
		{
			CurState = nextState;
		}
	}

	private void ResetSkillRunningState()
	{
		m_isChargeSkillRunning = false;
		m_isLaunchSkillRunning = false;
		m_TrajectoryPreview.SetCharging(isCharging: false);
	}

	private void SetupBowlingCollision(int startIndex)
	{
		for (int i = startIndex; i < m_CreatedBowlings.Count; i++)
		{
			PlayableObjectBase playableObject = m_CreatedBowlings.get_Item(i);
			playableObject.UnregisterInstanceCreateCallback(OnPinInstanceCreated);
			playableObject.RegisterInstanceCreateCallback(OnPinInstanceCreated, invokeCallbackIfCreated: true);
		}
	}

	private void OnPinInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (!(comp is WorldUnitInstanceComponent { entity: not null } worldUnitInstanceComponent) || !worldUnitInstanceComponent.entity.IsValid())
		{
			return;
		}
		int id = comp.belongObject.id;
		WorldUnitVirtualStateComponent component = worldUnitInstanceComponent.worldUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (!m_PinInitialStates.ContainsKey(id))
		{
			string value = component?.CurrentVirtualState;
			if (!string.IsNullOrEmpty(value))
			{
				m_PinInitialStates.Add(id, value);
			}
		}
		if (!string.IsNullOrEmpty(m_InitData.appearVirtualState))
		{
			component?.SetVirtualState(m_InitData.appearVirtualState, forcePlay: true);
		}
		if (CurState == EBowlingState.Restarting)
		{
			Transform rawTransform = worldUnitInstanceComponent.entity.data.transform.GetRawTransform();
			if ((bool)rawTransform)
			{
				Rigidbody[] componentsInChildren = rawTransform.GetComponentsInChildren<Rigidbody>(includeInactive: true);
				foreach (Rigidbody obj in componentsInChildren)
				{
					obj.velocity = Vector3.zero;
					obj.angularVelocity = Vector3.zero;
				}
			}
		}
		List<TriggerCallback> pinTriggerCallbacks = GetPinTriggerCallbacks(worldUnitInstanceComponent);
		if (pinTriggerCallbacks == null)
		{
			return;
		}
		worldUnitInstanceComponent.EventOnInstanceDestroy -= OnPinInstanceDestroyed;
		worldUnitInstanceComponent.EventOnInstanceDestroy += OnPinInstanceDestroyed;
		foreach (TriggerCallback item in pinTriggerCallbacks)
		{
			if ((bool)item)
			{
				if (m_PinCollisionContexts.TryGetValue(item, out var value2))
				{
					item.RemoveCollisionEnter(value2.Callback);
					value2.SetPinId(id);
				}
				else
				{
					value2 = new PinCollisionContext(this, id);
					m_PinCollisionContexts.Add(item, value2);
				}
				item.AddCollisionEnter(value2.Callback);
			}
		}
	}

	private static List<TriggerCallback> GetPinTriggerCallbacks(WorldUnitInstanceComponent wuc)
	{
		IModel model = wuc.entity?.model;
		if (model is ItemModelControl itemModelControl)
		{
			return itemModelControl.triggerCallbacks;
		}
		if (model is ModelControl modelControl)
		{
			return modelControl.triggerCallbacks;
		}
		return null;
	}

	private void OnPinInstanceDestroyed(AzurUnitInstanceComponentBase comp)
	{
		comp.EventOnInstanceDestroy -= OnPinInstanceDestroyed;
		RemovePinDisappearContext(comp.belongObject.id);
		if (comp is WorldUnitInstanceComponent wuc)
		{
			RemovePinCollision(wuc);
		}
	}

	private void RemovePinCollision(WorldUnitInstanceComponent wuc)
	{
		List<TriggerCallback> pinTriggerCallbacks = GetPinTriggerCallbacks(wuc);
		if (pinTriggerCallbacks == null)
		{
			return;
		}
		foreach (TriggerCallback item in pinTriggerCallbacks)
		{
			if ((bool)item && m_PinCollisionContexts.TryGetValue(item, out var value))
			{
				item.RemoveCollisionEnter(value.Callback);
				m_PinCollisionContexts.Remove(item);
			}
		}
	}

	private void OnPinCollisionEnter(int poId, Collision collision)
	{
		if (CurState != EBowlingState.Start)
		{
			return;
		}
		Rigidbody rigidbody = collision.rigidbody;
		if (!(rigidbody == null))
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && !(rigidbody.gameObject != controllingEntity.entity.data.transform.gameObject) && IsCreatedBowling(poId) && m_HitBowlingIds.Add(poId))
			{
				RecordHitPin(poId, isFallen: false);
				SetHitState(poId);
			}
		}
	}

	private bool IsCreatedBowling(int poId)
	{
		foreach (PlayableObjectBase createdBowling in m_CreatedBowlings)
		{
			if (createdBowling.id == poId)
			{
				return true;
			}
		}
		return false;
	}

	private void SetHitState(int poId)
	{
		if (m_PlayableUnit.TryGetPlayableObject(poId, out var target))
		{
			SetVirtualState(target, m_InitData.hitVirtualState);
		}
	}

	private void SetVirtualState(PlayableObjectBase po, string stateName)
	{
		if (po is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
		{
			WorldUnitVirtualStateComponent component = sealedUnit.GetComponent<WorldUnitVirtualStateComponent>();
			if (component != null)
			{
				component.SetVirtualState(stateName, forcePlay: true);
			}
			else
			{
				MJLog.LogError("【保龄球】被撞保龄球找不到虚拟状态组件, poId:{0}", po.id, ELogModule.Playable);
			}
		}
	}

	private void RecordHitPin(int poId, bool isFallen)
	{
		if (m_BowlingPage != null && m_BowlingPage.TryGetScorePopupScreenPos(out var screenPos))
		{
			ShowPopupText(screenPos, EPlayablePopupTextType.AddPoints);
		}
		CurHitCount++;
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Star");
		List<int> segmentRewardCounts = m_SegmentRewardCounts;
		if (segmentRewardCounts != null && segmentRewardCounts.Contains(CurHitCount))
		{
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Reach");
		}
		m_InitData.onHitCountChange?.Invoke(CurHitCount);
		m_SegmentRewardsComp?.RefreshCount(CurHitCount);
	}

	private void RecordFallenPins()
	{
		foreach (PlayableObjectBase createdBowling in m_CreatedBowlings)
		{
			if (!m_HitBowlingIds.Contains(createdBowling.id) && createdBowling.TryGetWorldEntity(out var entityHandle))
			{
				Transform transform = entityHandle?.entity?.transform?.GetRawTransform();
				if ((bool)transform && !(Vector3.Angle(transform.up, Vector3.up) <= 45f) && m_HitBowlingIds.Add(createdBowling.id))
				{
					RecordHitPin(createdBowling.id, isFallen: true);
				}
			}
		}
	}

	private void ClearPinCollision()
	{
		foreach (KeyValuePair<TriggerCallback, PinCollisionContext> pinCollisionContext in m_PinCollisionContexts)
		{
			if ((bool)pinCollisionContext.Key)
			{
				pinCollisionContext.Key.RemoveCollisionEnter(pinCollisionContext.Value.Callback);
			}
		}
		m_PinCollisionContexts.Clear();
		foreach (PlayableObjectBase createdBowling in m_CreatedBowlings)
		{
			createdBowling.UnregisterInstanceCreateCallback(OnPinInstanceCreated);
			if (createdBowling is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
			{
				WorldUnitInstanceComponent component = sealedUnit.GetComponent<WorldUnitInstanceComponent>();
				if (component != null)
				{
					component.EventOnInstanceDestroy -= OnPinInstanceDestroyed;
				}
			}
		}
	}

	private void MoveToStart()
	{
		if (m_StartObj == null)
		{
			return;
		}
		Entity entity = EntityManager.ControllingEntity.entity;
		if (entity != null)
		{
			if (entity is HeroEntity heroEntity)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				heroEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
			}
			if (entity is AliveEntity aliveEntity)
			{
				aliveEntity.characterMovement.SetPosition(m_StartObj.GetWorldPosition());
			}
		}
	}

	private void InitBowlingObjs(PlayableUnit unit)
	{
		InitStartObj(unit);
		InitTargetObjs(unit);
		InitReboundObjs(unit);
	}

	private void InitReboundObjs(PlayableUnit unit)
	{
		m_ReboundObjs.Clear();
		if (!unit.TryGetPlayableObjects(m_InitData.tagRebound, ref m_ReboundObjs))
		{
			return;
		}
		foreach (PlayableObjectBase reboundObj in m_ReboundObjs)
		{
			reboundObj.RegisterInstanceCreateCallback(OnReboundObjCreated, invokeCallbackIfCreated: true);
		}
	}

	private void OnReboundObjCreated(AzurUnitInstanceComponentBase comp)
	{
		if (comp is WorldUnitInstanceComponent { entityHandle: { } entityHandle } && entityHandle.IsValid())
		{
			Transform rawTransform = entityHandle.entity.transform.GetRawTransform();
			if (!rawTransform)
			{
				MJLog.LogError("【保龄球】反弹物件transform无效, entityId:{0}", entityHandle.entity.data.entityId, ELogModule.Playable);
			}
			else
			{
				InitRebound(comp, rawTransform);
			}
		}
	}

	private void InitTargetObjs(PlayableUnit unit)
	{
		foreach (PlayableObjectBase newPlayableObject in unit.NewPlayableObjects)
		{
			if (newPlayableObject.tag != null && newPlayableObject.tag.StartsWith(m_InitData.tagBowling) && m_InitData.waveTagList.Contains(newPlayableObject.tag))
			{
				MaxHitCount++;
			}
		}
	}

	private void InitStartObj(PlayableUnit unit)
	{
		foreach (KeyValuePair<int, PlayableObjectBase> item in unit.playableObjectDic)
		{
			PlayableObjectBase value = item.Value;
			if (value != null && value.tag == m_InitData.tagStart)
			{
				m_StartObj = value;
				break;
			}
		}
		if (m_StartObj == null)
		{
			MJLog.LogError("【保龄球】初始化中发现,找不到起点,请检查配置,tag:{0}", m_InitData.tagStart, ELogModule.Playable);
		}
	}

	private void InitRebound(AzurUnitInstanceComponentBase comp, Transform transform)
	{
		Collider componentInChildren = transform.GetComponentInChildren<Collider>();
		CollisionSoundTag collisionSoundTag = null;
		if ((object)componentInChildren == null)
		{
			MJLog.LogError("【保龄球】BowlingCollisionTrigger 物件未添加 :{0}", transform.name, ELogModule.Playable);
		}
		else
		{
			collisionSoundTag = componentInChildren.gameObject.GetOrAddComponent<CollisionSoundTag>();
			collisionSoundTag.colliderType = EColliderDefinitionType.ReboundObstacle;
		}
		if (!collisionSoundTag)
		{
			return;
		}
		GameObject gameObject = ((!(comp is WorldUnitInstanceComponent { entity: var entity })) ? null : entity?.transform?.gameObject);
		if (gameObject == null)
		{
			return;
		}
		IModel component = gameObject.GetComponent<IModel>();
		if (component is ModelControl modelControl)
		{
			if (!modelControl.components.Contains(collisionSoundTag))
			{
				modelControl.components.Add(collisionSoundTag);
			}
		}
		else if (component is ItemModelControl itemModelControl && !itemModelControl.otherComponents.Contains(collisionSoundTag))
		{
			itemModelControl.otherComponents.Add(collisionSoundTag);
		}
	}

	private void ClearAllReboundListeners()
	{
		foreach (PlayableObjectBase reboundObj in m_ReboundObjs)
		{
			reboundObj.UnregisterInstanceCreateCallback(OnReboundObjCreated);
		}
	}

	private void StartKiBoTransform()
	{
		AddListener();
		m_Changed = false;
		m_WaitChangeMonsterID = m_InitData.transformId;
		if (!AzurWorld.playerMgr.ReqStartKiBoTransform((uint)m_WaitChangeMonsterID))
		{
			m_WaitChangeMonsterID = 0;
		}
	}

	private void EndKiBoTransform()
	{
		if (m_Changed)
		{
			m_WaitChangeMonsterID = 0;
			m_Changed = false;
			AzurWorld.playerMgr.ReqEndKiBoTransform();
		}
	}

	private void AddListener()
	{
		RemoveListener();
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformMonsterStart);
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
	}

	private void RemoveListener()
	{
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformMonsterStart);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
	}

	private void OnTransformMonster(EPlayerEvent id, VarList args = null)
	{
		if (id == EPlayerEvent.ETransformMonsterEvent && args != null)
		{
			int num = args.GetInt(0);
			if (num == 0)
			{
				OnTransformExit();
			}
			else if (m_WaitChangeMonsterID != 0 && m_WaitChangeMonsterID == num)
			{
				m_Changed = true;
				m_WaitChangeMonsterID = 0;
				MoveToStart();
				m_TrajectoryPreview.SetConfig(m_InitData.trajectoryInitialLength, m_InitData.trajectoryTotalLength, m_InitData.trajectoryReboundCount);
				m_TrajectoryPreview.Start(m_InitData.showTrajectoryBeforeCharging);
				m_InitData?.onTransform?.Invoke();
			}
		}
	}

	private void OnTransformMonsterStart(EPlayerEvent id, VarList args = null)
	{
		if (id != EPlayerEvent.EKIBoTransformServerEvent || args == null)
		{
			return;
		}
		if (args.GetBool(0))
		{
			if (m_WaitChangeMonsterID != 0 && args.GetInt(2) == m_WaitChangeMonsterID)
			{
				m_Changed = true;
			}
		}
		else
		{
			OnTransformExit();
		}
	}

	private void RegisterSkillEvents()
	{
		ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.AddEvent(EExternalEventType.OnStopSkill, OnStopSkill);
	}

	private void UnregisterSkillEvents()
	{
		ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.RemoveEvent(EExternalEventType.OnStopSkill, OnStopSkill);
	}

	private void OnCastSkill(BaseEventArgs baseEventArgs)
	{
		if (CurState != EBowlingState.Start || !(baseEventArgs is CommonIntEventArgs { entityId: var entityId } e) || !m_Changed)
		{
			return;
		}
		int valueOrDefault = (AzurWorld.playerMgr?.myPlayerData?.mainControlEntityId).GetValueOrDefault();
		if (entityId == valueOrDefault)
		{
			if (e.intArg == m_InitData.XULiSkillId)
			{
				m_isChargeSkillRunning = true;
				m_TrajectoryPreview.SetCharging(isCharging: true);
				m_TrajectoryPreview.Show();
			}
			if (e.intArg == m_InitData.TansheSkillID && !m_HasCastSkillThisWave)
			{
				m_isChargeSkillRunning = false;
				m_isLaunchSkillRunning = true;
				m_TrajectoryPreview.SetCharging(isCharging: false);
				m_TrajectoryPreview.Hide();
				m_HasCastSkillThisWave = true;
				m_InitData?.onSkillStart?.Invoke();
			}
		}
	}

	private void OnStopSkill(BaseEventArgs baseEventArgs)
	{
		if (CurState != EBowlingState.Start || !(baseEventArgs is CommonTwoIntEventArgs { entityId: var entityId } e) || !m_Changed)
		{
			return;
		}
		int valueOrDefault = (AzurWorld.playerMgr?.myPlayerData?.mainControlEntityId).GetValueOrDefault();
		if (entityId == valueOrDefault)
		{
			if (e.int1Arg == m_InitData.XULiSkillId)
			{
				m_isChargeSkillRunning = false;
				m_TrajectoryPreview.SetCharging(isCharging: false);
				RefreshIdleTrajectoryPreview();
			}
			if (e.int1Arg == m_InitData.TansheSkillID && !m_HasStoppedSkillThisWave && e.int2Arg == 1)
			{
				m_isLaunchSkillRunning = false;
				m_HasStoppedSkillThisWave = true;
				StartNextWaveFallback();
				m_InitData?.onSkillEnd?.Invoke();
			}
		}
	}

	private void UpdateRank()
	{
		int num = m_CreatedBowlings.Count - m_HitCountAtWaveStart;
		if (num > 0)
		{
			float ratio = (float)(CurHitCount - m_HitCountAtWaveStart) / (float)num;
			EPlayablePopupTextType popupType = CalculateWaveRank(ratio);
			if (m_BowlingPage != null && m_BowlingPage.TryGetRankPopupScreenPos(out var screenPos))
			{
				ShowPopupText(screenPos, popupType);
			}
		}
	}

	private EPlayablePopupTextType CalculateWaveRank(float ratio)
	{
		if (ratio < 0.5f)
		{
			if (ratio <= 0f)
			{
				return EPlayablePopupTextType.MissV3;
			}
			return EPlayablePopupTextType.Normal;
		}
		if (ratio < 1f)
		{
			return EPlayablePopupTextType.Good;
		}
		return EPlayablePopupTextType.Perfect;
	}

	private void StartNextWaveFallback()
	{
		m_FallbackWave = CurWave;
		m_NextWaveFallbackRemaining = 10f;
	}

	private void RefreshIdleTrajectoryPreview()
	{
		if (m_InitData.showTrajectoryBeforeCharging)
		{
			m_TrajectoryPreview.Show();
		}
		else
		{
			m_TrajectoryPreview.Hide();
		}
	}

	private void CancelNextWaveFallback()
	{
		m_FallbackWave = -1;
		m_NextWaveFallbackRemaining = -1f;
	}

	private void UpdateNextWaveFallback(float deltaTime)
	{
		if (m_NextWaveFallbackRemaining < 0f)
		{
			return;
		}
		if (CurState != EBowlingState.Start || CurWave != m_FallbackWave)
		{
			CancelNextWaveFallback();
			return;
		}
		m_NextWaveFallbackRemaining -= deltaTime;
		if (!(m_NextWaveFallbackRemaining > 0f))
		{
			int fallbackWave = m_FallbackWave;
			CancelNextWaveFallback();
			SettleCurrentWave();
			if (CurState == EBowlingState.Start && CurWave == fallbackWave)
			{
				NextWave();
			}
		}
	}

	private void ShowPopupText(Vector3 pos, EPlayablePopupTextType popupType)
	{
		float duration = 1f;
		m_PlayableUnit?.AddComponent<PlayablePopupTextComponent>()?.ShowPopupText(pos, Vector2.zero, string.Empty, isLangStr: false, duration, popupType);
	}

	private void OpenSegmentRewardsUI()
	{
		List<int> playScore = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(m_PlayableUnit.id).playScore;
		if (playScore == null || playScore.Count < 3)
		{
			MJLog.LogError("【保龄球】playable表 获取playScore数据失败 玩法id:{0}", m_PlayableUnit.id, ELogModule.Playable);
			return;
		}
		m_SegmentRewardCounts = playScore;
		m_SegmentRewardsComp = m_PlayableUnit?.GetComponent<PlayableSegmentRewardsComponent>();
		if (m_SegmentRewardsComp == null)
		{
			m_SegmentRewardsComp = m_PlayableUnit?.AddComponent<PlayableSegmentRewardsComponent>();
		}
		m_SegmentRewardsComp?.InitSegmentRewards(MaxHitCount, playScore, ESegmentRewardsMode.Normal);
	}

	private void CloseSegmentRewardsUI()
	{
		m_SegmentRewardsComp = null;
		m_SegmentRewardCounts = null;
	}

	private void RegisterChallengePagePosition()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnChallengePageShowed);
		UIManager.RegisterEvent(EUIStatus.Showed, OnChallengePageShowed);
		TrySetChallengeContentPosition();
	}

	private void UnregisterChallengePagePosition()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnChallengePageShowed);
	}

	private void OnChallengePageShowed(EUIStatus status, VarList args)
	{
		if (args != null && !(args.GetString(0) != "pageChallengeMain"))
		{
			TrySetChallengeContentPosition();
		}
	}

	private void TrySetChallengeContentPosition()
	{
		Page page = UIManager.GetPage("pageChallengeMain");
		if (page is PageChallengeMain pageChallengeMain && page.bOpen)
		{
			pageChallengeMain.SetBowlingChallengeContentLayout();
		}
	}

	private void OpenBowlingUI()
	{
		Page page = UIManager.GetPage("PageBowling");
		if (page is PageBowling pageBowling && page.bOpen)
		{
			m_BowlingPage = pageBowling;
			m_BowlingOptions = CreateBowlingOptions();
			pageBowling.RefreshOptions(m_BowlingOptions);
		}
		else
		{
			m_BowlingOptions = CreateBowlingOptions();
			UIManager.Open<PageBowling>(m_BowlingOptions);
			m_BowlingPage = UIManager.GetPage("PageBowling") as PageBowling;
		}
	}

	private PageBowlingOptions CreateBowlingOptions()
	{
		PageBowlingOptions pageBowlingOptions = ClassManager.Get<PageBowlingOptions>();
		pageBowlingOptions.onExit = OnBowlingExit;
		pageBowlingOptions.getChargeState = GetChargeState;
		pageBowlingOptions.getChargeValue = GetChargeValue;
		return pageBowlingOptions;
	}

	private int GetChargeState()
	{
		if (CurState != EBowlingState.Start)
		{
			return 0;
		}
		if (m_isLaunchSkillRunning)
		{
			return 0;
		}
		if (m_isChargeSkillRunning)
		{
			return 2;
		}
		return 1;
	}

	private float GetChargeValue()
	{
		AliveData aliveData = EntityManager.ControllingEntity?.GetData<AliveData>();
		if (aliveData?.skillSyncInfo != null)
		{
			return Mathf.Clamp01(aliveData.skillSyncInfo.chargingValue);
		}
		return 0f;
	}

	private void OnBowlingExit()
	{
		if (m_PlayableUnit != null && !m_PlayableUnit.IsFinish())
		{
			PlayableUnitHelper.ResetPlayableUnit(m_PlayableUnit);
		}
	}

	private void CloseBowlingUI()
	{
		Page page = UIManager.GetPage("pageChallengeMain");
		if (page is PageChallengeMain pageChallengeMain && page.bOpen)
		{
			pageChallengeMain.ResetChallengeContentLayout();
		}
		UIManager.Close<PageBowling>();
		m_BowlingPage = null;
		m_BowlingOptions = null;
	}

	private void SetPhysicsMode(ESimulationMode mode)
	{
		if (Singleton<PhysicsSimulationManager>.Instance.simulationMode != mode)
		{
			Singleton<PhysicsSimulationManager>.Instance.SetSimulationMode(mode);
		}
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		OnStart();
	}

	public void OnPlayableStop()
	{
		OnStop();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (CurState != EBowlingState.Failed)
		{
			if (CurState == EBowlingState.Restarting)
			{
				UpdateRestart();
				return;
			}
			m_TrajectoryPreview.Update(deltaTime);
			UpdateNextWaveFallback(deltaTime);
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}
}
