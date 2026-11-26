using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.BlackMask;
using Runtime.Collision;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.WorldPlayable.KiboTransform;

public class KiboTransformModule : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private struct SeedDetectorInfo
	{
		public ItemModelControl imc;

		public ECollisionMask collisionMask;

		public Action<ICollisionProbe> callback;
	}

	private ChallengeOperateHandle m_ChallengeHandle;

	private const string LOG_TAG = "【奇波变身】";

	private const float QUICK_RESTART_MASK_FADE_TIME = 0.5f;

	private const float QUICK_RESTART_TIMEOUT = 12f;

	private const float TRANSFORM_START_TIMEOUT = 30f;

	private static readonly HashSet<EAOICheckType> m_DisableCheckTypes = new HashSet<EAOICheckType>
	{
		EAOICheckType.ImportantNpc,
		EAOICheckType.OtherNpc,
		EAOICheckType.ImportantMonster,
		EAOICheckType.RandomEvt,
		EAOICheckType.FlyMonster,
		EAOICheckType.OtherMonster
	};

	private IGraphTarget m_GraphTarget;

	private PlayableUnit m_PlayableUnit;

	private KiboTransformInitData m_InitData;

	private int m_GoalCount;

	private int m_ChallengeTargetItemId;

	private bool m_IsTransformed;

	private int m_TransformStartTimeoutTimer;

	private Timer m_TransformStartTimerOwner;

	private bool m_HasForbidInput;

	private bool m_IsInPlayCamera;

	private bool m_IsWaitingForCameraShow;

	private bool m_IsCleanWorld;

	private EffectPool.EffectHandleRef m_OutlineEffect;

	private bool m_IsSuccess;

	private int m_Timer;

	private int m_Timer2;

	private int m_SeedTimer;

	private int m_BgmTimer;

	private int m_DoCleanupTimer;

	private int m_ResetVersion;

	private int m_QuickRestartTimeoutTimer;

	private int m_SeedShowTimer;

	private bool m_HasQuickRestartMask;

	private Vector3 m_FallbackRestartPosition;

	private bool m_HasFallbackRestartPosition;

	private BlackMaskRequest m_QuickRestartFadeInRequest;

	private BlackMaskRequest m_QuickRestartFadeOutRequest;

	private HashSet<int> m_TriggeredSeedIds = new HashSet<int>();

	private readonly HashSet<int> m_PendingSeedCreateIds = new HashSet<int>();

	private readonly HashSet<int> m_SeedTimelineTimerIds = new HashSet<int>();

	private readonly Dictionary<AzurUnitInstanceComponentBase, Action<AzurUnitInstanceComponentBase>> m_SeedCreateAfterDestroyHandlers = new Dictionary<AzurUnitInstanceComponentBase, Action<AzurUnitInstanceComponentBase>>();

	private Action m_OnAllSeedsCreated;

	private PlayableSegmentRewardsComponent m_SegmentRewardsComp;

	private Dictionary<int, SeedDetectorInfo> m_SeedDetectorHandlers = new Dictionary<int, SeedDetectorInfo>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	bool IPlayableModule.isUnique => true;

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

	public EKiboTransformState curState { get; private set; }

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		}
		return m_ChallengeHandle;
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
		if (curState == EKiboTransformState.Idle)
		{
			Start();
		}
	}

	public void OnPlayableStop()
	{
		StopInternal();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void Init(KiboTransformInitData initData, IGraphTarget graphTarget)
	{
		m_GraphTarget = graphTarget;
		m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		m_IsCleanWorld = false;
		if (curState == EKiboTransformState.None || curState == EKiboTransformState.Idle)
		{
			m_InitData = initData;
			m_GoalCount = 0;
			m_IsSuccess = false;
			m_IsTransformed = false;
			AddOutline();
			SetState(EKiboTransformState.Idle);
		}
	}

	public void Start()
	{
		if (curState != EKiboTransformState.Idle)
		{
			return;
		}
		if (m_InitData.isInitCompleted)
		{
			m_IsSuccess = true;
			SetState(EKiboTransformState.Finished);
			m_InitData.onSuccess?.Invoke();
			m_InitData.onFinish?.Invoke();
			return;
		}
		CacheFallbackRestartPosition();
		SetForbidInput(isForbid: true);
		SetState(EKiboTransformState.WaitTransform);
		m_IsWaitingForCameraShow = true;
		AddTransformListener();
		m_TransformStartTimerOwner = AzurWorld.Instance.worldTimer;
		m_TransformStartTimeoutTimer = m_TransformStartTimerOwner.Once(OnTransformStartTimeout, 30f, "KiboTransformStart");
		if (!AzurWorld.playerMgr.ReqStartKiBoTransform((uint)m_InitData.monsterId))
		{
			MJLog.LogError("{0}请求变身失败, monsterId:{1}", "【奇波变身】", m_InitData.monsterId, ELogModule.Playable);
			FailTransformStart(requestTransformOut: false);
		}
		else if (m_PlayableUnit != null && m_PlayableUnit.node != null)
		{
			m_PlayableUnit.node.RemoveOnCustomEvent(OnCameraEndEvent);
			m_PlayableUnit.node.AddOnCustomEvent(OnCameraEndEvent);
		}
	}

	public void QuickRestart()
	{
		if (curState == EKiboTransformState.Playing)
		{
			m_ResetVersion++;
			ClearQuickRestartRegisteredCallbacks();
			StopQuickRestartRelatedTimers();
			UnregisterAllSeedDetectors();
			SetState(EKiboTransformState.Restarting);
			CloseChallengeUI();
			SetForbidInput(isForbid: true);
			m_GoalCount = 0;
			m_ChallengeTargetItemId = 0;
			m_IsSuccess = false;
			if (m_SegmentRewardsComp != null && m_InitData.chestCounts != null && m_InitData.chestCounts.Count > 0)
			{
				m_SegmentRewardsComp.InitSegmentRewards(m_InitData.maxGoals, m_InitData.chestCounts, m_InitData.segmentRewardsMode);
			}
			m_SegmentRewardsComp = null;
			m_TriggeredSeedIds.Clear();
			m_InitData.onScoreChanged?.Invoke(0);
			m_QuickRestartTimeoutTimer = AzurWorld.Instance.worldTimer.Once((float _) =>
			{
				OnQuickRestartTimeout();
			}, 12f, "KiboTransform.QuickRestart");
			m_QuickRestartFadeInRequest = BlackMaskHelper.CreateWorldAdapterPro(0.5f, 0f, 0f, forbidInput: true, pauseTime: false, completeClose: false);
			m_QuickRestartFadeInRequest.Source = EBlackMaskSource.Playable;
			m_QuickRestartFadeInRequest.OnFadeIn = (bool _) =>
			{
				BeginQuickRestartUnderMask();
			};
			m_HasQuickRestartMask = true;
			BlackMaskManager.Instance.Play(m_QuickRestartFadeInRequest);
		}
	}

	public void OnCameraShowOverTime()
	{
		if (!m_IsWaitingForCameraShow || curState != EKiboTransformState.Playing)
		{
			return;
		}
		m_IsWaitingForCameraShow = false;
		m_PlayableUnit.node.RemoveOnCustomEvent(OnCameraEndEvent);
		int resetVersion = m_ResetVersion;
		AzurWorld.WorldCameraMgr.ExitCamera(2f, () =>
		{
			if (resetVersion == m_ResetVersion)
			{
				ExitCameraShow();
			}
		});
	}

	private void SetState(EKiboTransformState newState)
	{
		if (curState != newState)
		{
			_ = curState;
			curState = newState;
		}
	}

	private void OnTransformStartTimeout(float deltaTime)
	{
		m_TransformStartTimeoutTimer = 0;
		m_TransformStartTimerOwner = null;
		if (curState == EKiboTransformState.WaitTransform)
		{
			MJLog.LogError("{0}变身启动超时, monsterId:{1}", "【奇波变身】", m_InitData.monsterId, ELogModule.Playable);
			FailTransformStart(requestTransformOut: true);
		}
	}

	private void StopTransformStartTimeout()
	{
		m_TransformStartTimerOwner?.Stop(m_TransformStartTimeoutTimer);
		m_TransformStartTimeoutTimer = 0;
		m_TransformStartTimerOwner = null;
	}

	private void RestoreTransformStartInput()
	{
		SetForbidInput(isForbid: false);
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.QQSpeedGameStart);
		InputManager.SetUIActionEnabled(v: true);
	}

	private void FailTransformStart(bool requestTransformOut)
	{
		if (curState != EKiboTransformState.WaitTransform)
		{
			return;
		}
		SetState(EKiboTransformState.Finished);
		StopTransformStartTimeout();
		RemoveTransformListener();
		m_IsWaitingForCameraShow = false;
		m_PlayableUnit?.node?.RemoveOnCustomEvent(OnCameraEndEvent);
		RestoreTransformStartInput();
		FreeOutlineEffect();
		m_IsTransformed = false;
		try
		{
			if (requestTransformOut)
			{
				AzurWorld.playerMgr.ReqEndKiBoTransform();
			}
		}
		finally
		{
			m_InitData.onStop?.Invoke();
		}
	}

	private void AddTransformListener()
	{
		RemoveTransformListener();
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformServerEvent);
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonsterEvent);
	}

	private void RemoveTransformListener()
	{
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformServerEvent);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonsterEvent);
	}

	private void OnTransformServerEvent(EPlayerEvent id, VarList args = null)
	{
		if (id == EPlayerEvent.EKIBoTransformServerEvent && args != null && curState == EKiboTransformState.WaitTransform)
		{
			if (!args.GetBool(0))
			{
				FailTransformStart(requestTransformOut: false);
			}
			else
			{
				m_IsTransformed = true;
			}
		}
	}

	private void OnTransformMonsterEvent(EPlayerEvent id, VarList args = null)
	{
		if (id == EPlayerEvent.ETransformMonsterEvent && args != null)
		{
			int num = args.GetInt(0);
			if (num == 0 && (curState == EKiboTransformState.Playing || curState == EKiboTransformState.Restarting))
			{
				RemoveTransformListener();
				OnGameEnd(success: false);
			}
			else if (curState == EKiboTransformState.WaitTransform && num == m_InitData.monsterId)
			{
				StopTransformStartTimeout();
				AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnTransformServerEvent);
				m_IsTransformed = true;
				m_IsCleanWorld = true;
				SetAoiCheckDisable(isDisable: true);
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnModuleTransformationSystemSkillOpen, OnModuleTransformationSystemSkillOpen);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOperationBtnShow, VarList.Get() > value: false);
				EnterPlayCamera();
				RegisterObjectCompleteEvent();
				SetState(EKiboTransformState.Playing);
				m_OnStartEvent?.Invoke(this);
			}
			else if (curState == EKiboTransformState.WaitTransform)
			{
				RemoveTransformListener();
				MJLog.LogError("{0}变身回调monsterId不匹配, 期望:{1}, 实际:{2}", "【奇波变身】", m_InitData.monsterId, num, ELogModule.Playable);
				FailTransformStart(requestTransformOut: true);
			}
		}
	}

	private void OnGameStart()
	{
		ShowChallengeUI();
		AzurWorld.ChallengeMgr.PlayStartAnim(ChallengeConst.EChallengeStartPageType.StartThreeTwoOne_Q, isShowTopTip: true, m_InitData.challengeTime, () =>
		{
			AudioManager.Play(m_InitData.playAudioName);
		});
		AzurWorld.Instance.worldTimer.Stop(m_Timer2);
		m_Timer2 = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_Timer2 = 0;
			SetForbidInput(isForbid: false);
			ShowChallengeCountDownUI();
			float num = (float)m_InitData.challengeTime / 2f;
			AzurWorld.Instance.worldTimer.Stop(m_BgmTimer);
			m_BgmTimer = AzurWorld.Instance.worldTimer.Once((float _) =>
			{
				m_BgmTimer = 0;
				if (curState == EKiboTransformState.Playing && !string.IsNullOrEmpty(m_InitData.sfxSpeedUp))
				{
					AudioManager.Play(m_InitData.sfxSpeedUp);
				}
			}, num - 2f);
		}, 4f);
	}

	private void RemoveTransformationSystemSkillListener()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnModuleTransformationSystemSkillOpen, OnModuleTransformationSystemSkillOpen);
	}

	private void OnModuleTransformationSystemSkillOpen(EWorldEvent id, VarList args)
	{
		RemoveTransformationSystemSkillListener();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOperationBtnShow, VarList.Get() > value: false);
	}

	private void EnterPlayCamera()
	{
		if (!m_IsInPlayCamera)
		{
			m_IsInPlayCamera = true;
			m_InitData.onCameraShow?.Invoke();
		}
	}

	private void DoPlayCameraDelay()
	{
		AzurWorld.Instance.worldTimer.Stop(m_Timer);
		m_Timer = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_Timer = 0;
			DoPlayCamera();
		}, 1f);
	}

	private void DoPlayCamera()
	{
		CameraManager.ActivateTactics((ECameraType)m_InitData.cameraType);
		CameraManager.PlayCopyCameraParam(ECameraType.NewWorld, onlyPOV: false, copyDefaultParam: true, copyPosition: false);
		CameraManager.PlayChangeCamDistance(new Vector3(9f, 9f, 9f));
		WorldCinemachineCollider worldCinemachineCollider = CameraManager.GetTactics(ECameraType.PlayAble)?.collider;
		if (worldCinemachineCollider != null)
		{
			worldCinemachineCollider.applyCollision = true;
		}
	}

	private void ExitPlayCamera()
	{
		if (m_IsInPlayCamera)
		{
			m_IsInPlayCamera = false;
			CameraManager.DeactivateTactics((ECameraType)m_InitData.cameraType);
		}
	}

	private void ExitCameraShow()
	{
		if (curState == EKiboTransformState.Playing)
		{
			AzurWorld.Instance.worldTimer.Stop(m_Timer);
			m_Timer = 0;
			OnGameStart();
			DoPlayCameraDelay();
		}
	}

	private void OnCameraEndEvent(int toIndex, int eventId, PlayableObjectData objData)
	{
		if (3002 == eventId && m_IsWaitingForCameraShow && curState == EKiboTransformState.Playing)
		{
			m_IsWaitingForCameraShow = false;
			m_PlayableUnit.node.RemoveOnCustomEvent(OnCameraEndEvent);
			ExitCameraShow();
		}
	}

	public void OnCreateNextCircleGroup()
	{
		OnCreateNextCircleGroup(null);
	}

	private void OnCreateNextCircleGroup(Action onAllSeedsCreated)
	{
		ClearPendingSeedCreationState();
		m_OnAllSeedsCreated = onAllSeedsCreated;
		m_TriggeredSeedIds.Clear();
		UnregisterAllSeedDetectors();
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		if (m_PlayableUnit == null || !m_PlayableUnit.TryGetPlayableObjects("zz", ref resultList))
		{
			AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
			CompleteSeedCreationIfReady();
			return;
		}
		foreach (PlayableObjectBase item in resultList)
		{
			if (item is PlayableObjectSpawner { sealedUnit: var sealedUnit } && sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>() != null)
			{
				m_PendingSeedCreateIds.Add(item.id);
			}
		}
		foreach (PlayableObjectBase item2 in resultList)
		{
			if (!(item2 is PlayableObjectSpawner { sealedUnit: var sealedUnit2 } playableObjectSpawner2))
			{
				continue;
			}
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit2?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				continue;
			}
			if (azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Idle && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Destroy)
			{
				(playableObjectSpawner2.sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
			}
			if (azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created)
			{
				OnSeedInstanceCreated(azurUnitInstanceComponentBase);
				continue;
			}
			azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnSeedInstanceCreated;
			azurUnitInstanceComponentBase.EventOnInstanceCreated += OnSeedInstanceCreated;
			switch (azurUnitInstanceComponentBase.createState)
			{
			case EPlayableObjInstanceCreateState.Idle:
			case EPlayableObjInstanceCreateState.Destroy:
				azurUnitInstanceComponentBase.CreateInstance();
				break;
			case EPlayableObjInstanceCreateState.Remove:
				ScheduleCreateAfterDestroy(azurUnitInstanceComponentBase);
				break;
			default:
				azurUnitInstanceComponentBase.CreateInstance();
				break;
			case EPlayableObjInstanceCreateState.AoiItemAdded:
			case EPlayableObjInstanceCreateState.Creating:
			case EPlayableObjInstanceCreateState.WaitingServerVerify:
				break;
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		CompleteSeedCreationIfReady();
		AzurWorld.Instance.worldTimer.Stop(m_SeedTimer);
		m_SeedTimer = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_SeedTimer = 0;
			if (curState == EKiboTransformState.Playing && m_PlayableUnit != null && m_PlayableUnit.node != null)
			{
				List<PlayableObjectBase> resultList2 = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
				resultList2.Clear();
				m_PlayableUnit.TryGetPlayableObjects("zz", ref resultList2);
				foreach (PlayableObjectBase item3 in resultList2)
				{
					if (item3 is PlayableObjectSpawner playableObject && playableObject.TryGetWorldEntity(out var entityHandle) && entityHandle != null && entityHandle.IsValid())
					{
						AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle);
					}
				}
				AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList2);
			}
		}, m_InitData.showTargetUIDelay);
	}

	private void ScheduleCreateAfterDestroy(AzurUnitInstanceComponentBase comp)
	{
		if (comp != null)
		{
			if (m_SeedCreateAfterDestroyHandlers.TryGetValue(comp, out var value))
			{
				comp.EventOnInstanceDestroy -= value;
			}
			Action<AzurUnitInstanceComponentBase> onDestroy = null;
			onDestroy = (AzurUnitInstanceComponentBase c) =>
			{
				c.EventOnInstanceDestroy -= onDestroy;
				m_SeedCreateAfterDestroyHandlers.Remove(c);
				c.CreateInstance();
			};
			m_SeedCreateAfterDestroyHandlers.set_Item(comp, onDestroy);
			comp.EventOnInstanceDestroy += onDestroy;
		}
	}

	private void OnSeedInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (comp != null)
		{
			comp.EventOnInstanceCreated -= OnSeedInstanceCreated;
			PlayableObjectSpawner belongObject = comp.belongObject;
			int num = belongObject?.id ?? 0;
			if (num != 0 && m_PendingSeedCreateIds.Contains(num))
			{
				Transform spawnerRoot = GetSpawnerRoot(belongObject);
				StopAllDirectors(spawnerRoot);
				RefreshRangeItemPositions(spawnerRoot);
				RegisterSeedDetector(belongObject);
				m_PendingSeedCreateIds.Remove(num);
				CompleteSeedCreationIfReady();
			}
		}
	}

	private void CompleteSeedCreationIfReady()
	{
		if (m_PendingSeedCreateIds.Count == 0)
		{
			Action onAllSeedsCreated = m_OnAllSeedsCreated;
			m_OnAllSeedsCreated = null;
			onAllSeedsCreated?.Invoke();
		}
	}

	private void RegisterSeedDetector(PlayableObjectSpawner spawnerObj)
	{
		if (spawnerObj.sealedUnit == null || !(spawnerObj.sealedUnit is WorldUnit { WorldInstance: { } worldInstance }))
		{
			return;
		}
		ItemModelControl itemModelControl = null;
		if (worldInstance is WorldInstance worldInstance2)
		{
			itemModelControl = worldInstance2.GetComponent<ItemModelControl>();
		}
		else if (worldInstance is WorldItemEntity worldItemEntity)
		{
			itemModelControl = worldItemEntity.model as ItemModelControl;
		}
		if (itemModelControl == null)
		{
			return;
		}
		ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(EEntityType.ControllableEntity, logErrorWhenCantGet: true);
		if (collisionLayerFromEntityType != ECollisionMask.None)
		{
			UnregisterSeedDetector(spawnerObj.id);
			Action<ICollisionProbe> action = (ICollisionProbe _) =>
			{
				OnSeedHit(spawnerObj);
			};
			m_SeedDetectorHandlers.set_Item(spawnerObj.id, new SeedDetectorInfo
			{
				imc = itemModelControl,
				collisionMask = collisionLayerFromEntityType,
				callback = action
			});
			itemModelControl.AddCollisionProbeEnterHandler(null, isTrigger: false, collisionLayerFromEntityType, action);
		}
	}

	private void OnSeedHit(PlayableObjectSpawner spawnerObj)
	{
		if (curState != EKiboTransformState.Playing || !m_TriggeredSeedIds.Add(spawnerObj.id))
		{
			return;
		}
		Transform root = GetSpawnerRoot(spawnerObj);
		bool flag = false;
		if (root != null)
		{
			int capturedVersion = m_ResetVersion;
			Action onComplete = () =>
			{
				if (m_ResetVersion == capturedVersion && curState == EKiboTransformState.Playing)
				{
					ResetDirectorByName(root, "[Playable0]");
					if (root != null)
					{
						root.gameObject.SetActive(value: false);
					}
					DestroySeed(spawnerObj);
				}
			};
			flag = TryPlayWorldItemTimelineBehaviourWithCallback(root, "[Playable0]", onComplete);
			if (!flag)
			{
				flag = TryPlayPlayableDirectorWithCallback(root, "[Playable0]", onComplete);
			}
		}
		if (!flag)
		{
			DestroySeed(spawnerObj);
		}
		if (spawnerObj.TryGetWorldEntity(out var entityHandle) && entityHandle != null && entityHandle.IsValid())
		{
			int entityId = entityHandle.entity.data.entityId;
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
			entityHandle.entity.Transmit(ETransmitType.HideAllHud, commonArgs);
			ClassManager.Free(commonArgs);
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityId);
		}
		m_PlayableUnit?.node?.DoObjectComplete(spawnerObj.id);
		if (spawnerObj.TryGetWorldEntity(out var entityHandle2) && entityHandle2 != null && entityHandle2.IsValid())
		{
			m_InitData.onSeedHit?.Invoke(entityHandle2);
		}
		else
		{
			m_InitData.onSeedHit?.Invoke(null);
		}
	}

	private void DestroySeed(PlayableObjectSpawner spawnerObj)
	{
		UnregisterSeedDetector(spawnerObj.id);
		(spawnerObj.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>())?.DestroyInstance();
	}

	private void UnregisterSeedDetector(int seedId)
	{
		if (m_SeedDetectorHandlers.TryGetValue(seedId, out var value))
		{
			value.imc?.RemoveCollisionProbeEnterHandler(null, value.collisionMask, value.callback);
			m_SeedDetectorHandlers.Remove(seedId);
		}
	}

	private void UnregisterAllSeedDetectors()
	{
		foreach (KeyValuePair<int, SeedDetectorInfo> seedDetectorHandler in m_SeedDetectorHandlers)
		{
			seedDetectorHandler.Value.imc?.RemoveCollisionProbeEnterHandler(null, seedDetectorHandler.Value.collisionMask, seedDetectorHandler.Value.callback);
		}
		m_SeedDetectorHandlers.Clear();
	}

	private static void StopAllDirectors(Transform root)
	{
		if (root == null)
		{
			return;
		}
		PlayableDirector[] componentsInChildren = root.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		foreach (PlayableDirector playableDirector in componentsInChildren)
		{
			if (!(playableDirector == null))
			{
				playableDirector.playOnAwake = false;
				if (playableDirector.playableGraph.IsValid() && playableDirector.playableAsset != null)
				{
					playableDirector.time = 0.0;
					playableDirector.RebuildGraph();
					playableDirector.Evaluate();
				}
				playableDirector.Stop();
			}
		}
	}

	private static void RefreshRangeItemPositions(Transform root)
	{
		if (root == null)
		{
			return;
		}
		TriggerCallback[] componentsInChildren = root.GetComponentsInChildren<TriggerCallback>(includeInactive: true);
		foreach (TriggerCallback triggerCallback in componentsInChildren)
		{
			if (!(triggerCallback == null))
			{
				triggerCallback.SetCollisionFieldActive(isActive: false);
				triggerCallback.SetCollisionFieldActive(isActive: true);
			}
		}
	}

	private static Transform GetSpawnerRoot(PlayableObjectSpawner spawnerObj)
	{
		if (spawnerObj.sealedUnit is WorldUnit { WorldInstance: var worldInstance })
		{
			if (worldInstance is WorldInstance worldInstance2 && worldInstance2 != null)
			{
				return worldInstance2.transform;
			}
			if (worldInstance is WorldEntity worldEntity && worldEntity.IsValid())
			{
				return worldEntity.transform.GetRawTransform();
			}
		}
		return null;
	}

	private bool TryPlayWorldItemTimelineBehaviourWithCallback(Transform root, string timelineName, Action onComplete)
	{
		WorldItemTimelineBehaviour[] componentsInChildren = root.GetComponentsInChildren<WorldItemTimelineBehaviour>(includeInactive: true);
		foreach (WorldItemTimelineBehaviour worldItemTimelineBehaviour in componentsInChildren)
		{
			if (!(worldItemTimelineBehaviour == null) && (worldItemTimelineBehaviour.HasPerform(timelineName) || string.Equals(worldItemTimelineBehaviour.gameObject.name, timelineName, StringComparison.Ordinal) || string.Equals(worldItemTimelineBehaviour.PlayableDirector?.gameObject.name, timelineName, StringComparison.Ordinal) || string.Equals(worldItemTimelineBehaviour.PlayableDirector?.playableAsset?.name, timelineName, StringComparison.Ordinal)) && worldItemTimelineBehaviour.HasPerform(timelineName))
			{
				worldItemTimelineBehaviour.Play(timelineName);
				ScheduleDurationCallback(worldItemTimelineBehaviour.PlayableDirector, onComplete);
				return true;
			}
		}
		return false;
	}

	private bool TryPlayPlayableDirectorWithCallback(Transform root, string timelineName, Action onComplete)
	{
		PlayableDirector[] componentsInChildren = root.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		foreach (PlayableDirector playableDirector in componentsInChildren)
		{
			if (!(playableDirector == null) && (string.Equals(playableDirector.gameObject.name, timelineName, StringComparison.Ordinal) || string.Equals(playableDirector.playableAsset?.name, timelineName, StringComparison.Ordinal)))
			{
				if (!playableDirector.gameObject.activeSelf)
				{
					playableDirector.gameObject.SetActive(value: true);
				}
				if (!playableDirector.enabled)
				{
					playableDirector.enabled = true;
				}
				playableDirector.Stop();
				playableDirector.time = 0.0;
				playableDirector.RebuildGraph();
				playableDirector.Evaluate();
				playableDirector.Play();
				ScheduleDurationCallback(playableDirector, onComplete);
				return true;
			}
		}
		return false;
	}

	private void ScheduleDurationCallback(PlayableDirector director, Action onComplete)
	{
		if (onComplete == null)
		{
			return;
		}
		if (director == null)
		{
			onComplete();
			return;
		}
		double duration = director.duration;
		if (duration <= 0.0)
		{
			onComplete();
			return;
		}
		int timerId = 0;
		timerId = AzurWorld.Instance.worldTimer.Once((float _) =>
		{
			m_SeedTimelineTimerIds.Remove(timerId);
			onComplete();
		}, (float)duration);
		m_SeedTimelineTimerIds.Add(timerId);
	}

	private static void ResetDirectorByName(Transform root, string timelineName)
	{
		if (root == null)
		{
			return;
		}
		PlayableDirector[] componentsInChildren = root.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		foreach (PlayableDirector playableDirector in componentsInChildren)
		{
			if (!(playableDirector == null) && (string.Equals(playableDirector.gameObject.name, timelineName, StringComparison.Ordinal) || string.Equals(playableDirector.playableAsset?.name, timelineName, StringComparison.Ordinal)))
			{
				playableDirector.time = 0.0;
				if (!playableDirector.playableGraph.IsValid() && playableDirector.playableAsset != null)
				{
					playableDirector.RebuildGraph();
				}
				if (playableDirector.playableGraph.IsValid())
				{
					playableDirector.Evaluate();
				}
				playableDirector.Stop();
			}
		}
	}

	private bool TryPlayWorldItemTimelineBehaviour(Transform root, string timelineName)
	{
		return TryPlayWorldItemTimelineBehaviourWithCallback(root, timelineName, null);
	}

	private bool TryPlayPlayableDirectorAndResetOnStop(Transform root, string timelineName)
	{
		return TryPlayPlayableDirectorWithCallback(root, timelineName, () =>
		{
		});
	}

	public void OnSeedShow()
	{
		if (m_PlayableUnit == null)
		{
			return;
		}
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		m_PlayableUnit.TryGetPlayableObjects("zz", ref resultList);
		List<PlayableObjectSpawner> targets = new List<PlayableObjectSpawner>();
		foreach (PlayableObjectBase item2 in resultList)
		{
			if (item2 is PlayableObjectSpawner item)
			{
				targets.Add(item);
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		AzurWorld.Instance.worldTimer.Stop(m_SeedShowTimer);
		m_SeedShowTimer = AzurWorld.Instance.worldTimer.Once((float _) =>
		{
			m_SeedShowTimer = 0;
			if (curState != EKiboTransformState.Playing && curState != EKiboTransformState.Restarting)
			{
				return;
			}
			foreach (PlayableObjectSpawner item3 in targets)
			{
				Transform spawnerRoot = GetSpawnerRoot(item3);
				if (!(spawnerRoot == null))
				{
					TryPlayPlayableDirectorAndResetOnStop(spawnerRoot, "[Playable1]");
				}
			}
		}, 1f);
	}

	private void ShowChallengeUI()
	{
		m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		m_ChallengeHandle.ClearTargets();
		TDWords data = TDWordsTable.GetData(m_InitData.challengeWordsKey);
		string content = ((data != null) ? data.words.value : (m_InitData.challengeWordsKey ?? ""));
		ChallengeItemCounterInitData data2 = new ChallengeItemCounterInitData
		{
			Content = content,
			MaxNum = m_InitData.maxGoals,
			StartNum = 0,
			itemGroup = EItemGroup.Main
		};
		m_ChallengeTargetItemId = EnsureChallengeHandle().AddItem(data2);
		m_ChallengeHandle.SetResetAction(() =>
		{
			PlayableUnitHelper.ResetPlayableUnit(m_PlayableUnit);
		});
		m_ChallengeHandle.SetReStartAction(QuickRestart);
	}

	private void CloseChallengeUI()
	{
		CloseChallengeCountDownUI();
		m_ChallengeHandle.StopTimer();
		m_ChallengeHandle.ClearTargets();
		m_ChallengeHandle.CloseChallengeTarget();
	}

	private void OnTimeEnd(float stopTime = 0f)
	{
		if (curState == EKiboTransformState.Playing)
		{
			m_PlayableUnit?.GetComponent<PlayableTimerComponent>()?.SetTimerUIVisible(visible: false);
			OnGameEnd(success: true);
		}
	}

	private void ShowChallengeCountDownUI()
	{
		m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(m_GraphTarget, out var _);
		PlayableTimerComponent playableTimerComponent = m_PlayableUnit?.GetComponent<PlayableTimerComponent>();
		if (playableTimerComponent == null)
		{
			playableTimerComponent = m_PlayableUnit?.AddComponent<PlayableTimerComponent>();
		}
		if (playableTimerComponent == null)
		{
			MJLog.LogError("{0}ShowChallengeCountDownUI失败, PlayableTimerComponent为null", "【奇波变身】", ELogModule.Playable);
			return;
		}
		playableTimerComponent.InitTimer(m_InitData.timerMode, m_InitData.challengeTime, m_InitData.warningTime, "");
		playableTimerComponent.RegisterOnTimerStop(OnTimeEnd);
		playableTimerComponent.StartTimer();
		if (m_InitData.chestCounts != null && m_InitData.chestCounts.Count > 0)
		{
			m_SegmentRewardsComp = m_PlayableUnit?.GetComponent<PlayableSegmentRewardsComponent>();
			if (m_SegmentRewardsComp == null)
			{
				m_SegmentRewardsComp = m_PlayableUnit?.AddComponent<PlayableSegmentRewardsComponent>();
			}
			if (m_SegmentRewardsComp != null)
			{
				m_SegmentRewardsComp.InitSegmentRewards(m_InitData.maxGoals, m_InitData.chestCounts, m_InitData.segmentRewardsMode);
			}
		}
	}

	private void CloseChallengeCountDownUI()
	{
		PlayableTimerComponent playableTimerComponent = m_PlayableUnit?.GetComponent<PlayableTimerComponent>();
		if (playableTimerComponent != null)
		{
			playableTimerComponent.UnregisterOnTimerStop(OnTimeEnd);
			playableTimerComponent.SetTimerUIVisible(visible: false);
			playableTimerComponent.StopTimer();
		}
	}

	private void RegisterObjectCompleteEvent()
	{
		if (m_PlayableUnit?.node != null)
		{
			m_PlayableUnit.node.RemoveOnObjectComplete(OnObjectComplete);
			m_PlayableUnit.node.AddOnObjectComplete(OnObjectComplete);
		}
	}

	private void UnregisterObjectCompleteEvent()
	{
		if (m_PlayableUnit?.node != null)
		{
			m_PlayableUnit.node.RemoveOnObjectComplete(OnObjectComplete);
		}
	}

	private void OnObjectComplete(int index, PlayableObjectData objData)
	{
		if (curState == EKiboTransformState.Playing)
		{
			m_GoalCount++;
			if (m_ChallengeTargetItemId != 0)
			{
				m_ChallengeHandle.UpdateItemData(new ChallengeItemCounterUpdateData
				{
					Id = m_ChallengeTargetItemId,
					DeltaNum = 1,
					UseNewNum = true,
					NewNum = m_GoalCount
				});
			}
			m_SegmentRewardsComp?.RefreshCount(m_GoalCount);
			m_InitData.onScoreChanged?.Invoke(m_GoalCount);
			if (m_GoalCount >= m_InitData.maxGoals)
			{
				OnGameEnd(success: true);
			}
		}
	}

	private void OnGameEnd(bool success)
	{
		if (curState == EKiboTransformState.Playing)
		{
			CancelQuickRestart();
			StopQuickRestartRelatedTimers();
			m_IsSuccess = success;
			SetState(EKiboTransformState.GameEnd);
			m_ChallengeHandle.StopTimer();
			m_ChallengeHandle.ClearTargets();
			if (success)
			{
				m_InitData.onSuccess?.Invoke();
			}
			m_OnStopEvent?.Invoke(this, success);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOperationBtnShow, VarList.Get() > value: true > value: true);
			RemoveTransformationSystemSkillListener();
			DelayDoCleanup();
		}
	}

	private void DelayDoCleanup()
	{
		AzurWorld.Instance.worldTimer.Stop(m_DoCleanupTimer);
		m_DoCleanupTimer = AzurWorld.Instance.worldTimer.Once(OnDoCleanupDelayFinished, 0.667f);
	}

	private void OnDoCleanupDelayFinished(float deltaTime)
	{
		m_DoCleanupTimer = 0;
		DoCleanup();
	}

	private void DoCleanup()
	{
		SetState(EKiboTransformState.Cleanup);
		AzurWorld.Instance.worldTimer.Stop(m_BgmTimer);
		m_BgmTimer = 0;
		AzurWorld.Instance.worldTimer.Stop(m_SeedTimer);
		m_SeedTimer = 0;
		m_PlayableUnit.node.RemoveOnCustomEvent(OnCameraEndEvent);
		UnregisterObjectCompleteEvent();
		RemoveTransformListener();
		UnregisterAllSeedDetectors();
		if (m_SegmentRewardsComp != null)
		{
			PlayableSegmentRewardsComponent segmentRewardsComp = m_SegmentRewardsComp;
			m_SegmentRewardsComp = null;
			segmentRewardsComp.OnPlayableStop();
			m_PlayableUnit?.RemoveComponent(segmentRewardsComp);
		}
		m_PlayableUnit?.ForceHideScreenUI();
		DestroyAllSeedInstances();
		CloseChallengeUI();
		if (m_IsTransformed)
		{
			AzurWorld.playerMgr.ReqEndKiBoTransform();
			m_IsTransformed = false;
		}
		FreeOutlineEffect();
		ExitPlayCamera();
		SetForbidInput(isForbid: false);
		if (m_IsCleanWorld)
		{
			m_IsCleanWorld = false;
			SetAoiCheckDisable(isDisable: false);
		}
		SetState(EKiboTransformState.Finished);
		if (!m_IsSuccess)
		{
			m_InitData.onFinish?.Invoke();
		}
	}

	private void StopInternal()
	{
		if (curState == EKiboTransformState.WaitTransform)
		{
			FailTransformStart(requestTransformOut: true);
			return;
		}
		StopTransformStartTimeout();
		CancelQuickRestart();
		StopQuickRestartRelatedTimers();
		RemoveTransformListener();
		UnregisterObjectCompleteEvent();
		UnregisterAllSeedDetectors();
		if (curState >= EKiboTransformState.Playing)
		{
			CloseChallengeCountDownUI();
			m_ChallengeHandle.StopTimer();
			m_ChallengeHandle.ClearTargets();
			m_ChallengeHandle.CloseChallengeTarget(immediately: true);
		}
		if (m_IsTransformed)
		{
			AzurWorld.playerMgr.ReqEndKiBoTransform();
			m_IsTransformed = false;
		}
		FreeOutlineEffect();
		ExitPlayCamera();
		SetForbidInput(isForbid: false);
		SetState(EKiboTransformState.Finished);
		if (m_SegmentRewardsComp != null)
		{
			PlayableSegmentRewardsComponent segmentRewardsComp = m_SegmentRewardsComp;
			m_SegmentRewardsComp = null;
			segmentRewardsComp.OnPlayableStop();
			m_PlayableUnit?.RemoveComponent(segmentRewardsComp);
		}
		m_InitData.onStop?.Invoke();
	}

	private void AddOutline()
	{
		if (string.IsNullOrEmpty(m_InitData.outlinePrefabPath))
		{
			return;
		}
		EntityHandle entity = AzurWorld.playerMgr.myPlayerData.kiBoTransformData.GetEntity();
		if (entity == null || entity.entity == null)
		{
			return;
		}
		RelativeTransform relativeTransform = entity.entity.transform;
		AliveEntity pet = entity.GetEntity<AliveEntity>();
		if (pet != null)
		{
			m_OutlineEffect = EffectManager.GetEffectHandleRef(m_InitData.outlinePrefabPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				e.transform.SetParent(relativeTransform.GetRawTransform());
				e.transform.localPosition = Vector3.zero;
				e.transform.localRotation = Quaternion.identity;
				e.transform.localScale = Vector3.one;
				e.Bind(pet.model, relativeTransform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, pet.data.campType, pet.data.entityType, effectRef);
				e.Play();
				e.gameObject.SetActive(value: true);
			});
		}
	}

	private void FreeOutlineEffect()
	{
		if (m_OutlineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_OutlineEffect, -1);
			m_OutlineEffect = default;
		}
	}

	private void SetForbidInput(bool isForbid)
	{
		if (isForbid && !m_HasForbidInput)
		{
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.KiboTransform);
			m_HasForbidInput = true;
		}
		else if (!isForbid && m_HasForbidInput)
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.KiboTransform);
			m_HasForbidInput = false;
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		}
	}

	private void CacheFallbackRestartPosition()
	{
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity != null)
		{
			m_FallbackRestartPosition = entity.transform.position;
			m_HasFallbackRestartPosition = true;
		}
	}

	private void BeginQuickRestartUnderMask()
	{
		if (curState != EKiboTransformState.Restarting)
		{
			return;
		}
		if (m_QuickRestartFadeInRequest != null)
		{
			m_QuickRestartFadeInRequest.OnFadeIn = null;
		}
		m_QuickRestartFadeInRequest = null;
		MoveKiboToRestartPosition();
		DestroyAllSeedInstances();
		OnCreateNextCircleGroup(() =>
		{
			if (curState == EKiboTransformState.Restarting)
			{
				OnSeedShow();
				CloseQuickRestartMask();
			}
		});
	}

	private void MoveKiboToRestartPosition()
	{
		Vector3 pos;
		if (m_InitData.getRestartPosition != null)
		{
			pos = m_InitData.getRestartPosition();
		}
		else
		{
			if (!m_HasFallbackRestartPosition)
			{
				MJLog.LogError("{0}快速重开失败：没有可用的重开位置", "【奇波变身】", ELogModule.Playable);
				return;
			}
			pos = m_FallbackRestartPosition;
		}
		EntityHandle entityHandle = AzurWorld.playerMgr.myPlayerData.kiBoTransformData.GetEntity();
		if (entityHandle == null || !entityHandle.IsValid())
		{
			entityHandle = EntityManager.ControllingEntity;
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			MJLog.LogError("{0}快速重开失败：找不到当前奇波实体", "【奇波变身】", ELogModule.Playable);
			return;
		}
		aliveEntity.state.ForceChangeState(EFsmStateType.Idle);
		aliveEntity.data.animator.CrossFadeInFixedTime("Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
		aliveEntity.SetPosition(pos);
	}

	private void StopQuickRestartRelatedTimers()
	{
		m_IsWaitingForCameraShow = false;
		m_PlayableUnit?.node?.RemoveOnCustomEvent(OnCameraEndEvent);
		AzurWorld.Instance.worldTimer.Stop(m_Timer);
		m_Timer = 0;
		AzurWorld.Instance.worldTimer.Stop(m_Timer2);
		m_Timer2 = 0;
		AzurWorld.Instance.worldTimer.Stop(m_SeedTimer);
		m_SeedTimer = 0;
		AzurWorld.Instance.worldTimer.Stop(m_BgmTimer);
		m_BgmTimer = 0;
		AzurWorld.Instance.worldTimer.Stop(m_SeedShowTimer);
		m_SeedShowTimer = 0;
		AzurWorld.Instance.worldTimer.Stop(m_DoCleanupTimer);
		m_DoCleanupTimer = 0;
		foreach (int seedTimelineTimerId in m_SeedTimelineTimerIds)
		{
			AzurWorld.Instance.worldTimer.Stop(seedTimelineTimerId);
		}
		m_SeedTimelineTimerIds.Clear();
	}

	private void CloseQuickRestartMask()
	{
		if (curState != EKiboTransformState.Restarting)
		{
			return;
		}
		if (!m_HasQuickRestartMask)
		{
			CompleteQuickRestart();
			return;
		}
		m_HasQuickRestartMask = false;
		m_QuickRestartFadeOutRequest = BlackMaskHelper.CreateWorldAdapterPro(0f, 0f, 0.5f, forbidInput: true, pauseTime: false, completeClose: true, ELuaBlackMaskType.FadeOut);
		m_QuickRestartFadeOutRequest.OnClosed = (bool _) =>
		{
			CompleteQuickRestart();
		};
		BlackMaskManager.Instance.Play(m_QuickRestartFadeOutRequest);
	}

	private void CompleteQuickRestart()
	{
		if (curState == EKiboTransformState.Restarting)
		{
			AzurWorld.Instance.worldTimer.Stop(m_QuickRestartTimeoutTimer);
			m_QuickRestartTimeoutTimer = 0;
			if (m_QuickRestartFadeInRequest != null)
			{
				m_QuickRestartFadeInRequest.OnFadeIn = null;
			}
			if (m_QuickRestartFadeOutRequest != null)
			{
				m_QuickRestartFadeOutRequest.OnClosed = null;
			}
			m_QuickRestartFadeInRequest = null;
			m_QuickRestartFadeOutRequest = null;
			ClearPendingSeedCreationState();
			SetState(EKiboTransformState.Playing);
			OnGameStart();
		}
	}

	private void OnQuickRestartTimeout()
	{
		m_QuickRestartTimeoutTimer = 0;
		if (curState == EKiboTransformState.Restarting)
		{
			MJLog.LogError("{0}快速重开等待种子重建超时，执行兜底恢复", "【奇波变身】", ELogModule.Playable);
			ClearPendingSeedCreationState();
			CloseQuickRestartMask();
			CompleteQuickRestart();
		}
	}

	private void CancelQuickRestart()
	{
		ClearQuickRestartRegisteredCallbacks();
		if (m_HasQuickRestartMask)
		{
			m_HasQuickRestartMask = false;
			BlackMaskManager.Instance.Play(BlackMaskHelper.CreateWorldAdapterPro(0f, 0f, 0f, forbidInput: false, pauseTime: false, completeClose: true, ELuaBlackMaskType.FadeOut));
		}
	}

	private void ClearQuickRestartRegisteredCallbacks()
	{
		AzurWorld.Instance.worldTimer.Stop(m_QuickRestartTimeoutTimer);
		m_QuickRestartTimeoutTimer = 0;
		if (m_QuickRestartFadeInRequest != null)
		{
			m_QuickRestartFadeInRequest.OnFadeIn = null;
		}
		if (m_QuickRestartFadeOutRequest != null)
		{
			m_QuickRestartFadeOutRequest.OnClosed = null;
		}
		m_QuickRestartFadeInRequest = null;
		m_QuickRestartFadeOutRequest = null;
		ClearPendingSeedCreationState();
	}

	private void ClearPendingSeedCreationState()
	{
		m_OnAllSeedsCreated = null;
		m_PendingSeedCreateIds.Clear();
		foreach (KeyValuePair<AzurUnitInstanceComponentBase, Action<AzurUnitInstanceComponentBase>> seedCreateAfterDestroyHandler in m_SeedCreateAfterDestroyHandlers)
		{
			seedCreateAfterDestroyHandler.Key.EventOnInstanceDestroy -= seedCreateAfterDestroyHandler.Value;
		}
		m_SeedCreateAfterDestroyHandlers.Clear();
		if (m_PlayableUnit == null)
		{
			return;
		}
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		m_PlayableUnit.TryGetPlayableObjects("zz", ref resultList);
		foreach (PlayableObjectBase item in resultList)
		{
			if (item is PlayableObjectSpawner { sealedUnit: var sealedUnit })
			{
				AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
				if (azurUnitInstanceComponentBase != null)
				{
					azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnSeedInstanceCreated;
				}
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
	}

	private void DestroyAllSeedInstances()
	{
		if (m_PlayableUnit == null)
		{
			return;
		}
		UnregisterAllSeedDetectors();
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		m_PlayableUnit.TryGetPlayableObjects("zz", ref resultList);
		foreach (PlayableObjectBase item in resultList)
		{
			if (item is PlayableObjectSpawner { sealedUnit: var sealedUnit })
			{
				AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
				if (azurUnitInstanceComponentBase != null && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Idle && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Destroy && azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Remove)
				{
					azurUnitInstanceComponentBase.DestroyInstance();
				}
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
	}

	private void ResetAll()
	{
		bool flag = curState == EKiboTransformState.WaitTransform;
		StopTransformStartTimeout();
		if (flag)
		{
			RestoreTransformStartInput();
		}
		m_ResetVersion++;
		CancelQuickRestart();
		StopQuickRestartRelatedTimers();
		if (m_PlayableUnit?.node != null)
		{
			m_PlayableUnit.node.RemoveOnCustomEvent(OnCameraEndEvent);
		}
		DestroyAllSeedInstances();
		RemoveTransformListener();
		UnregisterObjectCompleteEvent();
		FreeOutlineEffect();
		ExitPlayCamera();
		SetForbidInput(isForbid: false);
		if (m_IsTransformed | flag)
		{
			AzurWorld.playerMgr.ReqEndKiBoTransform();
			m_IsTransformed = false;
		}
		if (curState >= EKiboTransformState.Playing)
		{
			CloseChallengeUI();
		}
		if (m_IsCleanWorld)
		{
			m_IsCleanWorld = false;
			SetAoiCheckDisable(isDisable: false);
		}
		SetState(EKiboTransformState.Idle);
		m_GoalCount = 0;
		m_ChallengeTargetItemId = 0;
		m_IsTransformed = false;
		m_HasForbidInput = false;
		m_IsInPlayCamera = false;
		m_IsSuccess = false;
		m_TriggeredSeedIds.Clear();
		m_SeedDetectorHandlers.Clear();
		m_SegmentRewardsComp = null;
		m_HasFallbackRestartPosition = false;
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	private void SetAoiCheckDisable(bool isDisable)
	{
		foreach (EAOICheckType disableCheckType in m_DisableCheckTypes)
		{
			AzurWorld.AOI.SetCheckTypeDisable(isDisable, disableCheckType, EAOIDisableType.ExceptIgnore, EAOIDisableReason.WorldPlayable);
		}
	}
}
