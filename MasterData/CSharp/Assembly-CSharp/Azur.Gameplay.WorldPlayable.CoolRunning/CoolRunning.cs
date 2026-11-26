using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Tools.RailEditor;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using Protocal.Cs;
using Runtime.Collision;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable.CoolRunning;

public class CoolRunning : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public enum EState
	{
		[Tooltip("未初始化时的默认状态")]
		None,
		[Tooltip("已经初始化,还未开始的静止状态")]
		Idle,
		[Tooltip("玩法开始状态,预加载,重置位置等等")]
		Start,
		[Tooltip("已经开始过一次,重新开始的开始状态")]
		Restart,
		[Tooltip("可以控制移动的游玩状态")]
		Playing,
		[Tooltip("正在播放玩法内剧情(非QTE)")]
		Story,
		[Tooltip("正在处于QTE表演中")]
		QTE,
		[Tooltip("失败暂停状态")]
		Fail,
		[Tooltip("已胜利")]
		Finished
	}

	public enum EStartMainControlResetState
	{
		None,
		CreatePlayerHandler,
		RideOnFakeMount,
		ResetTransform,
		Finish
	}

	private const float RESET_BLACKMASK_MAX_DURATION = 30f;

	private const float MIN_RESET_DURATION = 3f;

	private PlayableUnit m_PlayableUnit;

	private EStartMainControlResetState m_StartMainControlResetState;

	private bool m_IsInBreakableReset;

	private int m_BreakablePendingResetCount;

	private int m_BreakableResetVersion;

	private CoolRunningInitData m_InitData;

	private CoolRunningUiOption m_UiOption;

	private List<PlayableObjectBase> breakableObjList;

	private List<PlayableObjectBase> m_BtUnitObjList;

	private List<PlayableObjectBase> m_ThornsObjList;

	private List<PlayableObjectBase> m_AccelerateSeedObjList;

	private PlayableObjectBase m_AbandonPointPlayableObj;

	private RailConfig m_RailConfig;

	private AssetOperation m_RailConfigLoadOperation;

	private bool m_HasRegisterRailMoveListener;

	private BlackMaskHandle m_BlackMaskHandle;

	private int m_BlackMaskTimerId;

	private int m_RestartMinDurationTimerId;

	private int m_AoiExcludeRangeId;

	private bool m_ShouldAbandonOnFailUiClose;

	private bool m_IsWaitingBlackMaskFadeOut;

	private bool m_BlackMaskHandedOff;

	private bool m_BlackMaskReacquired;

	private int m_PendingBlackMaskFadeInFrame;

	private int m_PendingBlackMaskFadeInVersion;

	private Action m_PendingBlackMaskFadeInCallback;

	private EntityHandle m_StartCollisionMount;

	private Vector3 m_StartCollisionPosition;

	private int m_StartCollisionWaitFrame;

	private int m_StartResetVersion;

	private readonly Dictionary<int, float> m_LastElementInjectTimeByElementId = new Dictionary<int, float>();

	private List<EnemyGroupUnit> m_BtMonsterEnemyGroups = new List<EnemyGroupUnit>();

	private List<EnemyUnit> m_BtMonsterUnits = new List<EnemyUnit>();

	private List<EntityHandle> m_BtMonsterEntityHandles = new List<EntityHandle>();

	private readonly HashSet<int> m_KnockedBtUnitEntityIds = new HashSet<int>();

	private bool m_IsInBtMonsterReset;

	private int m_BtMonsterPendingCreateCount;

	private List<(EntityHandle handle, ColliderTriggerAction action, VirtualTriggerParam param)> m_RegisteredCollisionTriggers = new List<(EntityHandle, ColliderTriggerAction, VirtualTriggerParam)>();

	private bool m_HasRiddenLocalMount;

	public float curHeroHp { get; private set; }

	public float curBossHp { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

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

	public EState curState { get; private set; }

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		AzurWorld.positionMgr.CheckPlayerPos(check: true);
		if (curState != EState.Idle && curState != EState.None && curState != EState.Finished)
		{
			ResetPlayingBusinessStates();
		}
		DamageTextManager.SetDamageTextEnable(enable: true);
		UnloadRailConfig();
		UnregisterFailUiEventCb();
		UnregisterHeroDamageCallback();
		UnRegisterListener();
		RemoveTrackedEntity();
		RemoveAoiExcludeRange();
		DisposeResetTimer();
		if (m_BlackMaskTimerId != 0)
		{
			CloseUiBlackMask();
		}
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		ResetAllData();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		Start();
	}

	public void OnPlayableStop()
	{
		if (curState == EState.Start || curState == EState.Restart || curState == EState.Playing || curState == EState.Fail)
		{
			AbandonInternal();
			SetCurrentState(EState.Idle);
		}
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
		ProcessPendingBlackMaskFadeIn();
		if (m_StartCollisionMount != null && (curState == EState.Start || curState == EState.Restart))
		{
			CheckStartCollisionReady();
		}
		CheckReacquireBlackMask();
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void Initialize(CoolRunningInitData initData)
	{
		if (curState == EState.None && initData.railConfigID != 0 && !(TDBaseTable<TDPetTable, TDPet, int>.GetData(initData.fakeMountId) == null))
		{
			if (initData.heroHp <= 0f)
			{
				initData.heroHp = 30f;
			}
			breakableObjList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			m_BtUnitObjList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			m_ThornsObjList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			m_AccelerateSeedObjList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			if (!string.IsNullOrEmpty(initData.abandonPointTag))
			{
				m_PlayableUnit.TryGetFirstPlayableObject(initData.abandonPointTag, out m_AbandonPointPlayableObj);
			}
			_ = m_AbandonPointPlayableObj;
			if (!string.IsNullOrEmpty(initData.breakableItemTag))
			{
				m_PlayableUnit.TryGetPlayableObjects(initData.breakableItemTag, ref breakableObjList);
			}
			if (!string.IsNullOrEmpty(initData.thornsItemTag))
			{
				m_PlayableUnit.TryGetPlayableObjects(initData.thornsItemTag, ref m_ThornsObjList);
			}
			if (!string.IsNullOrEmpty(initData.rockItemTag))
			{
				m_PlayableUnit.TryGetPlayableObjects(initData.rockItemTag, ref breakableObjList);
			}
			if (!string.IsNullOrEmpty(initData.accelerateSeedTag))
			{
				m_PlayableUnit.TryGetPlayableObjects(initData.accelerateSeedTag, ref m_AccelerateSeedObjList);
			}
			if (!string.IsNullOrEmpty(initData.btUnitTag))
			{
				m_PlayableUnit.TryGetPlayableObjects(initData.btUnitTag, ref m_BtUnitObjList);
			}
			List<PlayableObjectBase> list = breakableObjList;
			if (list != null && list.Count == 0)
			{
				ResetAllData();
				return;
			}
			m_InitData = initData;
			SetCurrentState(EState.Idle);
		}
	}

	public void Start()
	{
		if (curState == EState.Idle)
		{
			if (m_InitData.debugMode)
			{
				RailCameraTacticsBase.EnterCamera(ERailCameraType.MountParkour);
			}
			UIManager.ShowOrHide(UIPageName.pageMainCity, showOrHide: false);
			SetCurrentState(EState.Start);
		}
	}

	public void ReStart()
	{
		ReStart(shouldAbandonOnFailUiClose: true);
	}

	private void ReStart(bool shouldAbandonOnFailUiClose)
	{
		if (curState != EState.None)
		{
			m_ShouldAbandonOnFailUiClose = shouldAbandonOnFailUiClose;
			RegisterFailUiEventCb();
			SetCurrentState(EState.Restart);
		}
	}

	public void Abandon()
	{
		Abandon(closeFailureUi: true);
	}

	public void AbandonFromResetButton()
	{
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0.75f, 0f, 0f, blockInput: true, isContinuous: true, isSkipFadeIn: false, autoClose: false, closeKiboLoading: true, (bool success) =>
		{
			if (success)
			{
				Abandon(closeFailureUi: true);
			}
		});
		blackMaskRequest.Source = EBlackMaskSource.Playable;
		m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
	}

	private void Abandon(bool closeFailureUi)
	{
		if (curState == EState.None || curState == EState.Idle || curState == EState.Finished)
		{
			return;
		}
		bool flag = AbandonInternal(closeFailureUi, continueBlackMaskOnTransfer: true);
		SetCurrentState(EState.Idle);
		int num;
		Vector3 vector;
		if (!flag)
		{
			num = ((m_AbandonPointPlayableObj != null) ? 1 : 0);
			if (num != 0)
			{
				vector = m_AbandonPointPlayableObj.GetWorldPosition();
				goto IL_004d;
			}
		}
		else
		{
			num = 0;
		}
		vector = Vector3.zero;
		goto IL_004d;
		IL_004d:
		Vector3 pos = vector;
		Quaternion quaternion = ((num != 0) ? m_AbandonPointPlayableObj.GetWorldRotation() : Quaternion.identity);
		PlayableUnitHelper.ResetPlayableUnit(m_PlayableUnit);
		if (num != 0)
		{
			AzurWorld.positionMgr.ClientTransferStartFlow(pos, quaternion.eulerAngles, ETranslateLoadingType.UIBlack);
		}
	}

	private bool AbandonInternal(bool closeFailureUi = true, bool continueBlackMaskOnTransfer = false)
	{
		if (closeFailureUi)
		{
			CloseUiPageCoolRunningFailure();
		}
		else
		{
			UnregisterFailUiEventCb();
		}
		TransmitStopTravelToEntities();
		bool flag = false;
		if (m_AbandonPointPlayableObj != null)
		{
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				flag = aliveEntity.SafeSetPosition(m_AbandonPointPlayableObj.GetWorldPosition());
				aliveEntity.SetRotation(m_AbandonPointPlayableObj.GetWorldRotation());
			}
		}
		if (continueBlackMaskOnTransfer && !flag && m_AbandonPointPlayableObj != null)
		{
			CloseUiBlackMask(null, isContinuous: true);
		}
		ResetPlayingBusinessStates(closeFailureUi: false);
		UnregisterHeroDamageCallback();
		UnRegisterListener();
		RemoveTrackedEntity();
		RemoveAoiExcludeRange();
		DisposeResetTimer();
		UnloadRailConfig();
		EntityManager.ControllingEntity?.entity.Transmit(ETransmitType.FreeAllElement, null);
		if (m_BlackMaskTimerId != 0)
		{
			CloseUiBlackMask();
		}
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		return flag;
	}

	private void ResetAllData()
	{
		m_PlayableUnit?.node?.SetAllowRebuildMonsterGroup(v: false);
		m_PlayableUnit = null;
		curState = EState.None;
		m_InitData = default;
		m_AbandonPointPlayableObj = null;
		breakableObjList?.Clear();
		m_BtUnitObjList?.Clear();
		m_ThornsObjList?.Clear();
		m_AccelerateSeedObjList?.Clear();
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(breakableObjList);
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(m_BtUnitObjList);
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(m_ThornsObjList);
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(m_AccelerateSeedObjList);
		breakableObjList = (m_BtUnitObjList = (m_ThornsObjList = (m_AccelerateSeedObjList = null)));
		m_StartMainControlResetState = EStartMainControlResetState.None;
		m_UiOption = null;
		m_HasRegisterRailMoveListener = false;
		m_BlackMaskTimerId = 0;
		m_RestartMinDurationTimerId = 0;
		m_AoiExcludeRangeId = 0;
		m_IsWaitingBlackMaskFadeOut = false;
		m_BlackMaskHandedOff = false;
		m_BlackMaskReacquired = false;
		m_StartCollisionMount = null;
		m_StartCollisionWaitFrame = 0;
		m_StartResetVersion++;
		m_IsInBreakableReset = false;
		m_BreakablePendingResetCount = 0;
		m_BreakableResetVersion++;
		m_BtMonsterEnemyGroups?.Clear();
		m_BtMonsterUnits?.Clear();
		m_BtMonsterEntityHandles?.Clear();
		m_KnockedBtUnitEntityIds.Clear();
		m_IsInBtMonsterReset = false;
		m_BtMonsterPendingCreateCount = 0;
		m_RegisteredCollisionTriggers?.Clear();
		m_LastElementInjectTimeByElementId.Clear();
		m_ShouldAbandonOnFailUiClose = false;
		curBossHp = 0f;
		curHeroHp = 0f;
	}

	private void ResetPlayingBusinessStates(bool closeFailureUi = true)
	{
		m_IsWaitingBlackMaskFadeOut = false;
		m_BlackMaskHandedOff = false;
		m_BlackMaskReacquired = false;
		m_StartCollisionMount = null;
		m_StartResetVersion++;
		AzurWorld.positionMgr.CheckPlayerPos(check: true);
		CloseUiBlackMask();
		UIManager.ShowOrHide(UIPageName.pageMainCity, showOrHide: true);
		ExitRailCamera();
		TransmitStopTravelToEntities();
		ResetPlayerHandler();
		CloseUiPageCoolRunning();
		if (closeFailureUi)
		{
			CloseUiPageCoolRunningFailure();
		}
		DeleteOverrideBornPos();
		DestroyBtMonsterInstances();
	}

	private void SetCurrentState(EState state)
	{
		if (curState == state)
		{
			return;
		}
		if (curState == EState.Restart && state != EState.Restart)
		{
			m_PlayableUnit?.node?.SetAllowRebuildMonsterGroup(v: false);
		}
		switch (state)
		{
		case EState.Start:
			InputManager.SetInputmap(EInputMapType.PageCoolRunning, enableUI: true);
			OverridePlayerResetPos();
			curState = state;
			AddAoiExcludeRange();
			BeginStartReset();
			break;
		case EState.Restart:
			curState = state;
			TransmitPauseTravelToEntities();
			BeginStartReset();
			break;
		case EState.Playing:
			if (curState == EState.Fail || curState == EState.Finished)
			{
				return;
			}
			break;
		case EState.Fail:
			curState = state;
			DamageTextManager.SetDamageTextEnable(enable: true);
			OpenUiPageCoolRunningFailure();
			SetCurrentState(EState.Restart);
			return;
		case EState.Finished:
		{
			curState = state;
			AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnCoolRunningSuccess, VarList.Get() < m_PlayableUnit.id);
			BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0.75f, 0f, 0f, blockInput: true, isContinuous: true, isSkipFadeIn: false, autoClose: false, closeKiboLoading: true, (bool success) =>
			{
				if (success)
				{
					Finish();
				}
			});
			blackMaskRequest.Source = EBlackMaskSource.Playable;
			m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
			break;
		}
		}
		curState = state;
	}

	private void Finish()
	{
		AzurWorld.positionMgr.CheckPlayerPos(check: true);
		UIManager.ShowOrHide(UIPageName.pageMainCity, showOrHide: true);
		ExitRailCamera();
		TransmitStopTravelToEntities();
		ResetPlayerHandler();
		CloseUiPageCoolRunning();
		DeleteOverrideBornPos();
		DestroyBtMonsterInstances();
		DamageTextManager.SetDamageTextEnable(enable: true);
		m_InitData.OnSuccess?.Invoke();
		m_OnStopEvent?.Invoke(this, arg2: true);
		m_IsWaitingBlackMaskFadeOut = false;
		m_BlackMaskHandedOff = false;
		m_BlackMaskReacquired = false;
		m_StartCollisionMount = null;
		m_StartResetVersion++;
	}

	private void OpenUiPageCoolRunning()
	{
		if (m_UiOption == null)
		{
			m_UiOption = new CoolRunningUiOption
			{
				bossHp = 0f,
				bossEntityId = 0,
				heroHp = m_InitData.heroHp,
				heroEntityId = (EntityManager.ControllingEntity.GetData<AliveData>()?.entityId ?? 0),
				playAudioEvent = m_InitData.playAudioEvent,
				stopAudioEvent = m_InitData.stopAudioEvent
			};
		}
		UIManager.Open<PageCoolRunning>(m_UiOption);
	}

	private void CloseUiPageCoolRunning()
	{
		UIManager.Close<PageCoolRunning>();
	}

	private void OpenUiPageCoolRunningFailure()
	{
		m_ShouldAbandonOnFailUiClose = false;
		RegisterFailUiEventCb();
		UIManager.Open(UIPageName.pagePlayableChallengeFailResult);
	}

	private void CloseUiPageCoolRunningFailure(bool ignoreAnimation = false)
	{
		UnregisterFailUiEventCb();
		UIManager.Close(UIPageName.pagePlayableChallengeFailResult, null, null, ignoreAnimation);
	}

	private void RegisterFailUiEventCb()
	{
		UnregisterFailUiEventCb();
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnCoolRunningFailUiClose, OnCoolRunningFailUiClose);
	}

	private void UnregisterFailUiEventCb()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnCoolRunningFailUiClose, OnCoolRunningFailUiClose);
	}

	private void OnCoolRunningFailUiClose(EPlayableEvent id, VarList args)
	{
		bool shouldAbandonOnFailUiClose = m_ShouldAbandonOnFailUiClose;
		m_ShouldAbandonOnFailUiClose = false;
		if (!shouldAbandonOnFailUiClose)
		{
			UnregisterFailUiEventCb();
		}
		else
		{
			Abandon(closeFailureUi: false);
		}
	}

	private void BeginStartReset()
	{
		AzurWorld.positionMgr.CheckPlayerPos(check: false);
		m_StartCollisionMount = null;
		int startResetVersion = ++m_StartResetVersion;
		m_IsWaitingBlackMaskFadeOut = false;
		m_StartMainControlResetState = EStartMainControlResetState.None;
		m_IsInBreakableReset = true;
		if (curState != EState.Start && curState != EState.Restart)
		{
			return;
		}
		OpenUiBlackMask(() =>
		{
			if (startResetVersion == m_StartResetVersion && (curState == EState.Start || curState == EState.Restart))
			{
				if (curState == EState.Restart && m_InitData.debugMode)
				{
					UnloadRailConfig();
				}
				StartResetTimer();
				CheckAndLoadRailConfig();
				LoadBreakableItems();
				LoadBtUnits();
				LoadThorns();
				LoadAccelerateSeeds();
				ResetHpDataToStart();
				AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnCoolRunningRestart, VarList.Get() < m_PlayableUnit.id);
				if (startResetVersion == m_StartResetVersion && (curState == EState.Start || curState == EState.Restart))
				{
					if (curState == EState.Restart)
					{
						m_InitData.OnRestart?.Invoke();
					}
					if (startResetVersion == m_StartResetVersion && (curState == EState.Start || curState == EState.Restart))
					{
						m_OnStartEvent?.Invoke(this);
						if (startResetVersion == m_StartResetVersion && (curState == EState.Start || curState == EState.Restart))
						{
							CheckAndResetMainControlToStart();
						}
					}
				}
			}
		});
	}

	private void CheckAndFinishStartReset()
	{
		if ((curState != EState.Start && curState != EState.Restart) || m_IsWaitingBlackMaskFadeOut || m_StartCollisionMount != null || m_RailConfig == null || m_StartMainControlResetState != EStartMainControlResetState.Finish || (m_InitData.debugMode && (m_IsInBreakableReset || m_IsInBtMonsterReset || m_RestartMinDurationTimerId != 0)))
		{
			return;
		}
		EState eState = curState;
		if (eState == EState.Restart && !m_InitData.debugMode)
		{
			TransmitResetTravelToEntities();
		}
		if (eState == EState.Start)
		{
			TransmitTravelStartToEntities();
		}
		TransmitPauseTravelToEntities();
		if (!m_InitData.debugMode && TryGetMountPetEntity(out var petEntity) && petEntity.characterMovement != null && petEntity.state != null)
		{
			RuntimeRail railControl = petEntity.data.moveProperty.railControl;
			if (railControl != null)
			{
				petEntity.data.moveProperty.railOffset = Vector3.zero;
				petEntity.SetWorldPosition(railControl.GetCurrentNoOffsetPosition());
				CharacterMovement characterMovement = petEntity.characterMovement;
				FsmGlobalData globalData = petEntity.state.globalData;
				characterMovement.ClearAccumulatedForces();
				characterMovement.velocity = Vector3.zero;
				globalData.gravityvelocity = Vector3.zero;
				m_StartCollisionMount = EntityManager.ControllingEntity;
				m_StartCollisionPosition = characterMovement.position;
				m_StartCollisionWaitFrame = Time.frameCount + 1;
			}
		}
		else if (m_InitData.debugMode)
		{
			CloseBlackMaskAndStartTravel();
		}
	}

	private void CheckStartCollisionReady()
	{
		if (curState != EState.Start && curState != EState.Restart)
		{
			m_StartCollisionMount = null;
			return;
		}
		if (m_StartCollisionMount != EntityManager.ControllingEntity || !TryGetMountPetEntity(out var petEntity))
		{
			m_StartCollisionMount = null;
			Abandon();
			return;
		}
		CharacterMovement characterMovement = petEntity.characterMovement;
		if (characterMovement == null || petEntity.state == null || m_IsWaitingBlackMaskFadeOut)
		{
			return;
		}
		if (!WorldSceneManager.IsInCollisionArea(m_StartCollisionPosition) || !characterMovement.detectCollisions || !characterMovement.collider.enabled)
		{
			if (characterMovement.position != m_StartCollisionPosition)
			{
				petEntity.SetWorldPosition(m_StartCollisionPosition);
			}
			characterMovement.ClearAccumulatedForces();
			characterMovement.velocity = Vector3.zero;
			petEntity.state.globalData.gravityvelocity = Vector3.zero;
			m_StartCollisionWaitFrame = Time.frameCount + 1;
		}
		else if (Time.frameCount > m_StartCollisionWaitFrame && characterMovement.isGrounded && !m_IsInBreakableReset && !m_IsInBtMonsterReset && m_RestartMinDurationTimerId == 0)
		{
			ResetStartCamera(petEntity);
			CloseBlackMaskAndStartTravel();
		}
	}

	private void ResetStartCamera(MountEntity mount)
	{
		Transform transform = CameraManager.GetFollowTransform();
		if (transform == null)
		{
			transform = mount.transform.GetRawTransform();
		}
		CameraManager.GetLookAtNode().transform.SetPositionAndRotation(transform.position, transform.rotation);
		CameraManager.GetFollowNode().transform.SetPositionAndRotation(transform.position, transform.rotation);
		RailCameraTacticsBase.EnterCamera(ERailCameraType.MountParkour);
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.MountParkour);
		if (!(tactics?.cineMachineCamera == null))
		{
			tactics.cineMachineCamera.PreviousStateIsValid = false;
			tactics.cineMachineCamera.InternalUpdateCameraState(CameraManager.GetMainCameraBrain().DefaultWorldUp, -1f);
		}
	}

	private void CloseBlackMaskAndStartTravel()
	{
		if (m_IsWaitingBlackMaskFadeOut || (curState != EState.Start && curState != EState.Restart) || m_ShouldAbandonOnFailUiClose)
		{
			return;
		}
		int resetVersion = m_StartResetVersion;
		m_IsWaitingBlackMaskFadeOut = true;
		CloseUiPageCoolRunningFailure(ignoreAnimation: true);
		CloseUiBlackMask((bool success) =>
		{
			if (resetVersion == m_StartResetVersion && m_IsWaitingBlackMaskFadeOut && (curState == EState.Start || curState == EState.Restart))
			{
				if (!success && !m_BlackMaskHandedOff)
				{
					Abandon();
				}
				else
				{
					m_BlackMaskHandedOff = false;
					m_IsWaitingBlackMaskFadeOut = false;
					m_StartCollisionMount = null;
					StartTravelAfterBlackMask();
				}
			}
		});
	}

	private void StartTravelAfterBlackMask()
	{
		int startResetVersion = m_StartResetVersion;
		AzurWorld.positionMgr.CheckPlayerPos(check: true);
		DamageTextManager.SetDamageTextEnable(enable: false);
		OpenUiPageCoolRunning();
		SetCurrentState(EState.Playing);
		RegisterListener();
		SetHeroHp(m_InitData.heroHp);
		m_InitData.OnStartPlay?.Invoke();
		if (startResetVersion == m_StartResetVersion && curState == EState.Playing)
		{
			TransmitResumeTravelToEntities();
		}
	}

	private void StartResetTimer()
	{
		if (m_RestartMinDurationTimerId == 0)
		{
			m_RestartMinDurationTimerId = TimerMgr.instance.Once(OnResetTimeUp, 3f, "coolRunningReset");
		}
	}

	private void OnResetTimeUp(float _)
	{
		m_RestartMinDurationTimerId = 0;
		CheckAndFinishStartReset();
	}

	private void DisposeResetTimer()
	{
		if (m_RestartMinDurationTimerId != 0)
		{
			TimerMgr.instance.Stop(m_RestartMinDurationTimerId);
			m_RestartMinDurationTimerId = 0;
		}
	}

	private void OverridePlayerResetPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstSightsee, 0uL, null);
	}

	private void DeleteOverrideBornPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstNormal, 0uL, null);
	}

	private void ResetPlayerHandler()
	{
		if (m_HasRiddenLocalMount)
		{
			AzurWorld.mountMgr.LeaveLocalMount(null, isForce: true);
			m_HasRiddenLocalMount = false;
		}
	}

	private void CheckAndResetMainControlToStart()
	{
		if (curState == EState.Start || curState == EState.Restart)
		{
			m_StartMainControlResetState = EStartMainControlResetState.None;
			if (!m_HasRiddenLocalMount)
			{
				m_StartMainControlResetState = EStartMainControlResetState.CreatePlayerHandler;
				AzurWorld.mountMgr.RideLocalMount(m_InitData.fakeMountId, isForce: false, CheckAndRideOnFakeMount, WorldMapPlayerMountStatusType.WmpmstGround, EPetCreateType.CoolRunning);
				m_HasRiddenLocalMount = true;
			}
			else
			{
				CheckAndRideOnFakeMount();
			}
		}
	}

	private void CheckAndRideOnFakeMount()
	{
		if (curState == EState.Start || curState == EState.Restart)
		{
			m_StartMainControlResetState = EStartMainControlResetState.RideOnFakeMount;
			CheckAndResetMainControlTransform();
		}
	}

	private void CheckAndResetMainControlTransform()
	{
		if ((curState == EState.Start || curState == EState.Restart) && TryGetMountPetEntity(out var petEntity))
		{
			petEntity.data.SetCollisionType(16384);
			petEntity.Transmit(ETransmitType.PauseRailMove, null);
			m_StartMainControlResetState = EStartMainControlResetState.Finish;
			RegisterHeroDamageCallback();
			CheckAndFinishStartReset();
		}
	}

	private List<int> GetElementIDByTag(PlayableObjectBase breakableObj)
	{
		if (breakableObj.tag == m_InitData.breakableItemTag)
		{
			return m_InitData.stumpElementID ?? new List<int>();
		}
		if (breakableObj.tag == m_InitData.rockItemTag)
		{
			return m_InitData.rockElementID ?? new List<int>();
		}
		return new List<int>();
	}

	private void LoadBreakableItems()
	{
		int resetVersion = ++m_BreakableResetVersion;
		bool flag = curState == EState.Restart;
		List<PlayableObjectBase> list = (flag ? AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get() : null);
		list?.Clear();
		m_IsInBreakableReset = flag;
		m_BreakablePendingResetCount = 0;
		foreach (PlayableObjectBase breakableObj in breakableObjList)
		{
			if (breakableObj != null && (breakableObj as PlayableObjectSpawner)?.sealedUnit is PlayableBreakableItem playableBreakableItem)
			{
				playableBreakableItem.elementIDList = GetElementIDByTag(breakableObj);
				playableBreakableItem.BreakBySkill = breakableObj.tag != m_InitData.rockItemTag;
				if (flag)
				{
					list.Add(breakableObj);
				}
				else
				{
					breakableObj.CreateInstance();
				}
			}
		}
		if (!flag)
		{
			CheckAndFinishStartReset();
			return;
		}
		m_BreakablePendingResetCount = list.Count;
		foreach (PlayableObjectBase item in list)
		{
			RecreateBreakableItem(item, resetVersion);
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(list);
		if (m_IsInBreakableReset && m_BreakablePendingResetCount == 0)
		{
			FinishBreakableReset(resetVersion);
		}
	}

	private void RecreateBreakableItem(PlayableObjectBase breakableObj, int resetVersion)
	{
		AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = (breakableObj as PlayableObjectSpawner)?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		if (azurUnitInstanceComponentBase == null)
		{
			OnBreakableResetCompleted(resetVersion);
			return;
		}
		switch (azurUnitInstanceComponentBase.createState)
		{
		case EPlayableObjInstanceCreateState.Idle:
		case EPlayableObjInstanceCreateState.Destroy:
			ScheduleCreateAndComplete();
			break;
		case EPlayableObjInstanceCreateState.Remove:
			breakableObj.RegisterInstanceDestroyCallback(CreateAfterDestroy, invokeCallbackIfDestroyed: true);
			break;
		case EPlayableObjInstanceCreateState.AoiItemAdded:
		case EPlayableObjInstanceCreateState.Creating:
		case EPlayableObjInstanceCreateState.WaitingServerVerify:
			OnBreakableResetCompleted(resetVersion);
			break;
		case EPlayableObjInstanceCreateState.Created:
			breakableObj.RegisterInstanceDestroyCallback(CreateAfterDestroy, invokeCallbackIfDestroyed: true);
			breakableObj.DestroyInstance();
			break;
		default:
			OnBreakableResetCompleted(resetVersion);
			break;
		}
		void CreateAfterDestroy(AzurUnitInstanceComponentBase _)
		{
			breakableObj.UnregisterInstanceDestroyCallback(CreateAfterDestroy);
			if (resetVersion == m_BreakableResetVersion)
			{
				ScheduleCreateAndComplete();
			}
		}
		void ScheduleCreateAndComplete()
		{
			AzurWorld.Instance.worldTimer.Once((float _) =>
			{
				if (resetVersion == m_BreakableResetVersion)
				{
					breakableObj.CreateInstance();
					OnBreakableResetCompleted(resetVersion);
				}
			}, 0f);
		}
	}

	private void OnBreakableResetCompleted(int resetVersion)
	{
		if (resetVersion == m_BreakableResetVersion)
		{
			m_BreakablePendingResetCount = Mathf.Max(0, m_BreakablePendingResetCount - 1);
			if (m_IsInBreakableReset && m_BreakablePendingResetCount == 0)
			{
				FinishBreakableReset(resetVersion);
			}
		}
	}

	private void FinishBreakableReset(int resetVersion)
	{
		if (resetVersion == m_BreakableResetVersion)
		{
			m_IsInBreakableReset = false;
			CheckAndFinishStartReset();
		}
	}

	private void LoadBtUnits()
	{
		if (m_BtUnitObjList == null || m_BtUnitObjList.Count == 0)
		{
			m_IsInBtMonsterReset = false;
			return;
		}
		m_IsInBtMonsterReset = true;
		m_BtMonsterPendingCreateCount = 0;
		foreach (PlayableObjectBase btUnitObj in m_BtUnitObjList)
		{
			if (btUnitObj != null)
			{
				m_BtMonsterPendingCreateCount++;
			}
		}
		if (m_BtMonsterPendingCreateCount == 0)
		{
			m_IsInBtMonsterReset = false;
			CheckAndFinishStartReset();
			return;
		}
		bool flag = curState == EState.Restart;
		if (flag)
		{
			foreach (PlayableObjectBase btUnitObj2 in m_BtUnitObjList)
			{
				PlayableUnitNode playableUnitNode = (btUnitObj2 as PlayableObjectSpawner)?.belongUnit?.node;
				if (playableUnitNode != null)
				{
					playableUnitNode.SetAllowRebuildMonsterGroup(v: true);
					break;
				}
			}
			ResetBtMonsterSyncData();
			ClearBtMonsterTracking();
		}
		foreach (PlayableObjectBase btUnitObj3 in m_BtUnitObjList)
		{
			if (btUnitObj3 != null)
			{
				if (flag)
				{
					RecreateBtUnit(btUnitObj3);
				}
				else
				{
					CreateBtUnit(btUnitObj3);
				}
			}
		}
	}

	private void CreateBtUnit(PlayableObjectBase btUnitObj)
	{
		Action<AzurUnitInstanceComponentBase> createCb = null;
		createCb = (AzurUnitInstanceComponentBase instanceComp) =>
		{
			btUnitObj.UnregisterInstanceCreateCallback(createCb);
			OnBtMonsterEntityCreated(btUnitObj);
		};
		btUnitObj.RegisterInstanceCreateCallback(createCb, invokeCallbackIfCreated: true);
		btUnitObj.CreateInstance();
	}

	private void RecreateBtUnit(PlayableObjectBase btUnitObj)
	{
		PlayableObjectSpawner playableObjectSpawner = btUnitObj as PlayableObjectSpawner;
		EnemyGroupUnitCreateComponent enemyGroupUnitCreateComponent = playableObjectSpawner?.GetComponent<EnemyGroupUnitCreateComponent>();
		if (enemyGroupUnitCreateComponent == null)
		{
			CreateBtUnit(btUnitObj);
			return;
		}
		int resetVersion = m_StartResetVersion;
		Action<PlayableObjectSpawner> unitCreateCb = null;
		unitCreateCb = (PlayableObjectSpawner createdSpawner) =>
		{
			createdSpawner.UnregisterUnitCreateCallback(unitCreateCb);
			if (resetVersion == m_StartResetVersion)
			{
				CreateBtUnit(createdSpawner);
			}
		};
		playableObjectSpawner.RegisterUnitCreateCallback(unitCreateCb);
		enemyGroupUnitCreateComponent.RecreateEnemyGroupUnit();
	}

	private void ClearBtMonsterTracking()
	{
		if (m_BtMonsterUnits != null)
		{
			foreach (EnemyUnit btMonsterUnit in m_BtMonsterUnits)
			{
				if (btMonsterUnit?.Entity != null && btMonsterUnit.Entity.IsValid())
				{
					btMonsterUnit.EventOnEnemyTakeDamage -= OnMonsterTakeDamage;
					btMonsterUnit.Entity.GetEntity<MonsterEntity>()?.CutOutCoolRunningGameplay();
				}
			}
			m_BtMonsterUnits.Clear();
		}
		m_BtMonsterEnemyGroups?.Clear();
		m_BtMonsterEntityHandles?.Clear();
	}

	private void ResetBtMonsterSyncData()
	{
		if (m_BtMonsterEnemyGroups == null)
		{
			return;
		}
		foreach (EnemyGroupUnit btMonsterEnemyGroup in m_BtMonsterEnemyGroups)
		{
			if (btMonsterEnemyGroup == null)
			{
				continue;
			}
			for (int i = 0; i < btMonsterEnemyGroup.MaxEnemyCount; i++)
			{
				EnemyUnit enemyUnitByEnemyIndex = btMonsterEnemyGroup.GetEnemyUnitByEnemyIndex(i);
				if (enemyUnitByEnemyIndex != null && enemyUnitByEnemyIndex.UUID != 0L && AzurWorld.service.entity.TryGetEntitySyncBlock(enemyUnitByEnemyIndex.UUID, out var syncBlock) && syncBlock.hp <= 0)
				{
					AzurWorld.service.entity.RemoveSyncData(enemyUnitByEnemyIndex.UUID);
				}
			}
		}
	}

	private void OnBtMonsterEntityCreated(PlayableObjectBase btUnitObj)
	{
		if (btUnitObj.TryGetEnemyGroupUnit(out var enemyGroupUnit))
		{
			enemyGroupUnit.IsForbidEnterBattle = true;
			m_BtMonsterEnemyGroups.Add(enemyGroupUnit);
			for (int i = 0; i < enemyGroupUnit.MaxEnemyCount; i++)
			{
				EnemyUnit enemyUnitByEnemyIndex = enemyGroupUnit.GetEnemyUnitByEnemyIndex(i);
				if (enemyUnitByEnemyIndex?.Entity != null)
				{
					m_BtMonsterUnits.Add(enemyUnitByEnemyIndex);
					enemyUnitByEnemyIndex.Entity.GetEntity<MonsterEntity>().CutToCoolRunningGameplay();
					enemyUnitByEnemyIndex.EventOnEnemyTakeDamage -= OnMonsterTakeDamage;
					enemyUnitByEnemyIndex.EventOnEnemyTakeDamage += OnMonsterTakeDamage;
					EntityHandle entity = enemyUnitByEnemyIndex.Entity;
					if (entity != null && entity.IsValid())
					{
						SetupCollisionTrigger(entity, m_InitData.btUnitElementID, isMonster: true, m_InitData.attackBtUnitElementID);
					}
					else
					{
						entity.IsValid();
					}
				}
			}
		}
		m_BtMonsterPendingCreateCount--;
		if (m_BtMonsterPendingCreateCount <= 0)
		{
			m_BtMonsterPendingCreateCount = 0;
			m_IsInBtMonsterReset = false;
			CheckAndFinishStartReset();
		}
	}

	private void OnMonsterTakeDamage(EnemyUnit unit, DamageRecord damageRecord)
	{
		if (curState == EState.Playing && damageRecord != null)
		{
			if ((EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.data.elementProperty.GetElementIdsByTag(EElementTag.Invincible) != null)
			{
				return;
			}
			SetHeroHp(curHeroHp - Mathf.Max(0f, m_InitData.btUnitDamageHeroHp));
		}
		if (unit?.Entity != null && unit.Entity.IsValid())
		{
			RemoveRegisteredCollisionTrigger(unit.Entity.entity.data.entityId);
		}
	}

	private void DestroyBtMonsterInstances()
	{
		ClearBtMonsterTracking();
		if (m_BtUnitObjList != null)
		{
			foreach (PlayableObjectBase btUnitObj in m_BtUnitObjList)
			{
				btUnitObj?.DestroyInstance();
			}
		}
		m_BtMonsterPendingCreateCount = 0;
		m_IsInBtMonsterReset = false;
	}

	private void LoadThorns()
	{
		LoadCollisionWorldItems(m_ThornsObjList, m_InitData.thornsElementID, "荆棘");
	}

	private void LoadAccelerateSeeds()
	{
		LoadCollisionWorldItems(m_AccelerateSeedObjList, m_InitData.accelerateSeedElementID, TDWordsTable.Get("azurworld_cool_running_speed_seed"), destroySelfOnTrigger: true);
	}

	private void LoadCollisionWorldItems(List<PlayableObjectBase> objList, List<int> elementIDs, string logName, bool destroySelfOnTrigger = false)
	{
		if (objList == null || objList.Count == 0)
		{
			return;
		}
		foreach (PlayableObjectBase obj in objList)
		{
			if (obj == null)
			{
				continue;
			}
			PlayableObjectBase capturedObj = obj;
			if (obj.TryGetWorldEntity(out var entityHandle) && entityHandle.IsValid())
			{
				SetupCollisionTrigger(entityHandle, elementIDs, isMonster: false, null, destroySelfOnTrigger ? capturedObj : null);
				continue;
			}
			Action<AzurUnitInstanceComponentBase> handler = null;
			handler = (AzurUnitInstanceComponentBase instanceComp) =>
			{
				instanceComp.EventOnInstanceCreated -= handler;
				if (instanceComp is WorldUnitInstanceComponent { entityHandle: { } entityHandle2 } && entityHandle2.IsValid())
				{
					SetupCollisionTrigger(entityHandle2, elementIDs, isMonster: false, null, destroySelfOnTrigger ? capturedObj : null);
				}
			};
			obj.AddInstanceCreatedCallback(handler);
			obj.CreateInstance();
		}
	}

	private void SetupCollisionTrigger(EntityHandle entityHandle, List<int> elementIDs, bool isMonster = false, List<int> attackElementIDs = null, PlayableObjectBase destroyObjOnTrigger = null)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		int entityId = entity.data.entityId;
		for (int i = 0; i < m_RegisteredCollisionTriggers.Count; i++)
		{
			EntityHandle item = m_RegisteredCollisionTriggers.get_Item(i).Item1;
			if (item != null && item.IsValid() && item.entity.data.entityId == entityId)
			{
				return;
			}
		}
		if (entity.GetSystem<AliveColliderTriggerSystem>() == null)
		{
			entity.AddSystem(ClassManager.Get<AliveColliderTriggerSystem>());
		}
		int sourceEntityId = entity.data.entityId;
		AddColliderTriggerArgs addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
		ColliderTriggerAction item2 = (addColliderTriggerArgs.data = new ColliderTriggerAction
		{
			action = (ICollisionProbe detector) =>
			{
				OnCollisionTriggerEnter(detector, sourceEntityId, elementIDs, isMonster, attackElementIDs, destroyObjOnTrigger);
			},
			triggerType = EColliderTriggerType.Enter,
			collisionMask = ECollisionMask.Hero
		});
		VirtualTriggerParam item3 = default;
		if (isMonster)
		{
			item3 = (addColliderTriggerArgs.param = new VirtualTriggerParam
			{
				colliderType = Lens.Gameplay.Modules.BigWorld.EColliderType.Capsule,
				center = new Vector3(0f, 0.4f, 0f),
				radius = 0.3f,
				height = 0.8f
			});
		}
		entity.Transmit(ETransmitType.AddColliderTrigger, addColliderTriggerArgs);
		m_RegisteredCollisionTriggers.Add((entityHandle, item2, item3));
	}

	private void OnCollisionTriggerEnter(ICollisionProbe probe, int sourceEntityId, List<int> elementIDs, bool isMonster = false, List<int> attackElementIDs = null, PlayableObjectBase destroyObjOnTrigger = null)
	{
		IEntityCollisionProbe entityCollisionProbe = probe as IEntityCollisionProbe;
		HeroEntity heroEntity = entityCollisionProbe?.entityHandle?.GetEntity<HeroEntity>();
		if (heroEntity == null || elementIDs == null)
		{
			return;
		}
		AddElementStruct dEFAULT = AddElementStruct.DEFAULT;
		if (!isMonster)
		{
			if (heroEntity.data.mountPetEntity != null && heroEntity.data.mountPetEntity.IsValid() && heroEntity.data.mountPetEntity.entity is MountEntity mountEntity)
			{
				dEFAULT.collisionInfo = new CollisionInfo
				{
					entity = entityCollisionProbe.entityHandle,
					collider = mountEntity.characterMovement.collider,
					point = Vector3.zero,
					normal = Vector3.up,
					collisionType = PreciseCollisionType.Body
				};
			}
			else
			{
				dEFAULT.collisionInfo = new CollisionInfo
				{
					entity = entityCollisionProbe.entityHandle,
					collider = heroEntity.characterMovement.collider,
					point = Vector3.zero,
					normal = Vector3.up,
					collisionType = PreciseCollisionType.Body
				};
			}
		}
		foreach (int elementID in elementIDs)
		{
			if (CanInjectElement(elementID))
			{
				AliveElementSystem.InjectElement(elementID, 0, sourceEntityId, heroEntity.data.entityId, dEFAULT, CustomBattleVerifyInfo.s_null, null, 0, null, 0, 0uL);
			}
		}
		if (attackElementIDs != null && attackElementIDs.Count > 0 && m_KnockedBtUnitEntityIds.Add(sourceEntityId))
		{
			foreach (int attackElementID in attackElementIDs)
			{
				AliveElementSystem.InjectElement(attackElementID, 0, heroEntity.data.entityId, sourceEntityId, AddElementStruct.DEFAULT, CustomBattleVerifyInfo.s_null, null, 0, null, 0, 0uL);
			}
		}
		if (destroyObjOnTrigger != null)
		{
			RemoveRegisteredCollisionTrigger(sourceEntityId);
			destroyObjOnTrigger.DestroyInstance();
		}
	}

	private bool RemoveRegisteredCollisionTrigger(int entityId)
	{
		int num = -1;
		for (int i = 0; i < m_RegisteredCollisionTriggers.Count; i++)
		{
			EntityHandle item = m_RegisteredCollisionTriggers.get_Item(i).Item1;
			if (item != null && item.IsValid() && item.entity.data.entityId == entityId)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		(EntityHandle, ColliderTriggerAction, VirtualTriggerParam) tuple = m_RegisteredCollisionTriggers.get_Item(num);
		AddColliderTriggerArgs addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
		addColliderTriggerArgs.data = tuple.Item2;
		addColliderTriggerArgs.param = tuple.Item3;
		tuple.Item1.entity.Transmit(ETransmitType.RemoveColliderTrigger, addColliderTriggerArgs);
		m_RegisteredCollisionTriggers.RemoveAt(num);
		return true;
	}

	private bool CanInjectElement(int elementID)
	{
		if (!(m_InitData.damageCD <= 0f))
		{
			List<int> damageCDElementID = m_InitData.damageCDElementID;
			if (damageCDElementID != null && damageCDElementID.Contains(elementID))
			{
				float time = Time.time;
				if (m_LastElementInjectTimeByElementId.TryGetValue(elementID, out var value) && time - value < m_InitData.damageCD)
				{
					return false;
				}
				m_LastElementInjectTimeByElementId.set_Item(elementID, time);
				return true;
			}
		}
		return true;
	}

	public void OverrideNpcBevTreeParams(int entityId, OverrideParamsData args)
	{
		if (args != null)
		{
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity?.entity != null)
			{
				entity.entity.Transmit(ETransmitType.OverrideBevTreeParams, args);
			}
		}
	}

	public void OverrideAllBtUnitsBevTreeParams(OverrideParamsData args)
	{
		if (args == null || m_BtUnitObjList == null)
		{
			return;
		}
		foreach (PlayableObjectBase btUnitObj in m_BtUnitObjList)
		{
			if (btUnitObj != null && btUnitObj.TryGetWorldEntity(out var entityHandle) && entityHandle?.entity != null)
			{
				entityHandle.entity.Transmit(ETransmitType.OverrideBevTreeParams, args);
			}
		}
	}

	public void OverrideNpcBevTreeParam(int entityId, string paramName, int value)
	{
		if (!string.IsNullOrEmpty(paramName))
		{
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			overrideParamsData.intOverrideParamDict.set_Item(paramName, value);
			OverrideNpcBevTreeParams(entityId, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
	}

	public void OverrideNpcBevTreeParam(int entityId, string paramName, bool value)
	{
		if (!string.IsNullOrEmpty(paramName))
		{
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			overrideParamsData.boolOverrideParamDict.set_Item(paramName, value);
			OverrideNpcBevTreeParams(entityId, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
	}

	public void OverrideNpcBevTreeParam(int entityId, string paramName, string value)
	{
		if (!string.IsNullOrEmpty(paramName))
		{
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			overrideParamsData.stringOverrideParamDict.set_Item(paramName, value);
			OverrideNpcBevTreeParams(entityId, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
	}

	public void OverrideNpcBevTreeParam(int entityId, string paramName, Vector3 value)
	{
		if (!string.IsNullOrEmpty(paramName))
		{
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			overrideParamsData.v3OverrideParamDict.set_Item(paramName, value);
			OverrideNpcBevTreeParams(entityId, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
	}

	private void UnloadRailConfig()
	{
		if (m_RailConfigLoadOperation.IsValid)
		{
			m_RailConfigLoadOperation.Dispose();
		}
		m_RailConfigLoadOperation = default;
		UnloadPreloadStory();
		m_RailConfig = null;
	}

	private void UnloadPreloadStory()
	{
		AzurWorld.StoryMgr.ClearPreloadStory();
	}

	private void RegisterEntityRemoveHandler()
	{
	}

	private void UnregisterEntityRemoveHandler()
	{
		m_RegisteredCollisionTriggers.Clear();
	}

	private void RemoveTrackedEntity()
	{
		foreach (var registeredCollisionTrigger in m_RegisteredCollisionTriggers)
		{
			EntityHandle item = registeredCollisionTrigger.handle;
			ColliderTriggerAction item2 = registeredCollisionTrigger.action;
			VirtualTriggerParam item3 = registeredCollisionTrigger.param;
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && entity.GetSystem<AliveColliderTriggerSystem>() != null)
			{
				AddColliderTriggerArgs addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
				addColliderTriggerArgs.data = item2;
				addColliderTriggerArgs.param = item3;
				entity.Transmit(ETransmitType.RemoveColliderTrigger, addColliderTriggerArgs);
			}
		}
		m_RegisteredCollisionTriggers.Clear();
	}

	private void RegisterHeroDamageCallback()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.IsValid())
		{
			heroEntity.handler.onCommonDamageRecordHandler.Remove(OnHeroTakeDamage);
			heroEntity.handler.onCommonDamageRecordHandler.Add(OnHeroTakeDamage);
		}
	}

	private void UnregisterHeroDamageCallback()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.IsValid())
		{
			heroEntity.handler.onCommonDamageRecordHandler.Remove(OnHeroTakeDamage);
		}
	}

	private void OnHeroTakeDamage(DamageRecord damageRecord)
	{
		if (curState == EState.Playing && damageRecord != null && damageRecord.type == EDamageType.Dummy && (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.data.elementProperty.GetElementIdsByTag(EElementTag.Invincible) == null)
		{
			SetHeroHp(curHeroHp - damageRecord.damage);
		}
	}

	private void ResetHpDataToStart()
	{
		m_LastElementInjectTimeByElementId.Clear();
		m_KnockedBtUnitEntityIds.Clear();
		curHeroHp = m_InitData.heroHp;
		curBossHp = 0f;
	}

	private void SetHeroHp(float newHp)
	{
		if (curHeroHp <= 0f)
		{
			return;
		}
		newHp = Mathf.Max(0f, newHp);
		if (!Mathf.Approximately(curHeroHp, newHp))
		{
			float prevHp = curHeroHp;
			curHeroHp = newHp;
			DispatchHeroHpRefreshEvent(prevHp);
			if (curHeroHp <= 0f)
			{
				SetCurrentState(EState.Fail);
			}
		}
	}

	private void DispatchHeroHpRefreshEvent(float prevHp)
	{
		VarList args = VarList.Get() < m_PlayableUnit.id < m_InitData.heroHp < curHeroHp < prevHp;
		AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnCoolRunningHeroHpChanged, args);
	}

	private void CheckAndLoadRailConfig()
	{
		if (m_RailConfig != null)
		{
			CheckAndFinishStartReset();
		}
		else
		{
			m_RailConfigLoadOperation = AssetManager.Instance.LoadAssetAsync<RailConfig>(RailRuntimeUtil.GetRailConfigAssetPath(m_InitData.railConfigID), EAssetOperationModule.World, OnRailConfigLoaded, LoadPriority.High);
		}
	}

	private void OnRailConfigLoaded(AssetOperation operation)
	{
		if (operation.Success)
		{
			RailConfig asset = operation.GetAsset<RailConfig>();
			if ((object)asset != null)
			{
				m_RailConfig = asset;
				CheckAndFinishStartReset();
			}
		}
	}

	private void TransmitPlayingDataToEntities()
	{
		TransmitTravelStartToEntities();
	}

	private void TransmitTravelStartToEntities()
	{
		UpdateCollisionProbeOffsetArgs updateCollisionProbeOffsetArgs = new UpdateCollisionProbeOffsetArgs();
		updateCollisionProbeOffsetArgs.offset = new Vector3(0f, -1.5f, 0f);
		EntityManager.ControllingHeroEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.UpdateCollisionProbeOffset, updateCollisionProbeOffsetArgs);
		if (!m_InitData.debugMode)
		{
			CoolRunningTransmitArgs coolRunningTransmitArgs = ClassManager.Get<CoolRunningTransmitArgs>();
			coolRunningTransmitArgs.railConfig = m_RailConfig;
			if (TryGetMountPetEntity(out var petEntity))
			{
				coolRunningTransmitArgs.railId = m_RailConfig.railGroups.rails.get_Item(0).ID;
				petEntity.Transmit(ETransmitType.CoolRunningStart, coolRunningTransmitArgs);
			}
			coolRunningTransmitArgs.Free();
		}
	}

	private void TransmitPauseTravelToEntities()
	{
		if (!m_InitData.debugMode && TryGetMountPetEntity(out var petEntity))
		{
			petEntity.Transmit(ETransmitType.PauseRailMove, null);
		}
	}

	private void TransmitResetTravelToEntities()
	{
		if (!m_InitData.debugMode)
		{
			CoolRunningTransmitArgs coolRunningTransmitArgs = ClassManager.Get<CoolRunningTransmitArgs>();
			coolRunningTransmitArgs.railConfig = m_RailConfig;
			coolRunningTransmitArgs.railId = m_RailConfig.railGroups.rails.get_Item(0).ID;
			if (TryGetMountPetEntity(out var petEntity))
			{
				petEntity.Transmit((petEntity.data.moveProperty.railControl == null) ? ETransmitType.CoolRunningStart : ETransmitType.CoolRunningReset, coolRunningTransmitArgs);
			}
			coolRunningTransmitArgs.Free();
		}
	}

	private void TransmitResumeTravelToEntities()
	{
		if (!m_InitData.debugMode && TryGetMountPetEntity(out var petEntity))
		{
			petEntity.Transmit(ETransmitType.ResumeRailMove, null);
		}
	}

	private void TransmitStopTravelToEntities()
	{
		if (!m_InitData.debugMode && TryGetMountPetEntity(out var petEntity))
		{
			petEntity.Transmit(ETransmitType.CoolRunningFinish, null);
		}
	}

	private void AddAoiExcludeRange()
	{
		if (m_AoiExcludeRangeId == 0 && m_InitData.excludeRadius != 0f && m_PlayableUnit != null && m_PlayableUnit.id != 0)
		{
			Vector3 pos = m_PlayableUnit.Pos + m_InitData.excludeCenterLocalPosition;
			m_AoiExcludeRangeId = AzurWorld.AOI.AddExcludeRange(EAOIExcludeType.Playable, m_PlayableUnit.id, pos, m_InitData.excludeRadius, m_InitData.excludeHeight);
		}
	}

	private void RemoveAoiExcludeRange()
	{
		if (m_AoiExcludeRangeId != 0)
		{
			AzurWorld.AOI.RemoveExcludeRange(m_AoiExcludeRangeId);
			m_AoiExcludeRangeId = 0;
		}
	}

	private void OpenUiBlackMask(Action onFadeInCompleted = null)
	{
		if (m_BlackMaskTimerId != 0)
		{
			return;
		}
		int resetVersion = m_StartResetVersion;
		m_BlackMaskTimerId = TimerMgr.instance.Once(OnUiBlackMaskTimeUp, 30f, "coolRunning");
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0.75f, 0f, 0f, blockInput: true, isContinuous: true, isSkipFadeIn: false, autoClose: false, closeKiboLoading: true, (bool success) =>
		{
			if (success)
			{
				ScheduleBlackMaskFadeInCompleted(onFadeInCompleted, resetVersion);
			}
		});
		blackMaskRequest.Source = EBlackMaskSource.Playable;
		blackMaskRequest.OnCompleted = OnUiBlackMaskCompleted;
		m_BlackMaskHandedOff = false;
		m_BlackMaskReacquired = false;
		m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
	}

	private void ScheduleBlackMaskFadeInCompleted(Action onFadeInCompleted, int resetVersion)
	{
		m_PendingBlackMaskFadeInCallback = onFadeInCompleted;
		m_PendingBlackMaskFadeInVersion = resetVersion;
		m_PendingBlackMaskFadeInFrame = Time.frameCount + 1;
	}

	private void ProcessPendingBlackMaskFadeIn()
	{
		if (m_PendingBlackMaskFadeInFrame == 0 || Time.frameCount < m_PendingBlackMaskFadeInFrame)
		{
			return;
		}
		Action pendingBlackMaskFadeInCallback = m_PendingBlackMaskFadeInCallback;
		int pendingBlackMaskFadeInVersion = m_PendingBlackMaskFadeInVersion;
		m_PendingBlackMaskFadeInFrame = 0;
		m_PendingBlackMaskFadeInCallback = null;
		if (pendingBlackMaskFadeInVersion == m_StartResetVersion && m_BlackMaskTimerId != 0)
		{
			if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD)
			{
				Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 4);
				Macro.isLoadingSceneBlockFrames = true;
				Macro.isLoadingSceneClearPool = true;
			}
			pendingBlackMaskFadeInCallback?.Invoke();
		}
	}

	private void CloseUiBlackMask(Action<bool> onFadeOutCompleted = null, bool isContinuous = false)
	{
		if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD)
		{
			Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 4);
			Macro.isLoadingSceneBlockFrames = false;
			Macro.isLoadingSceneClearPool = false;
		}
		BlackMaskHandle blackMaskHandle = m_BlackMaskHandle;
		m_BlackMaskHandle = null;
		if (m_BlackMaskTimerId != 0)
		{
			TimerMgr.instance.Stop(m_BlackMaskTimerId);
			m_BlackMaskTimerId = 0;
		}
		if (blackMaskHandle != null)
		{
			blackMaskHandle.Close("CoolRunning close UI black mask", 0.75f, (bool success) =>
			{
				onFadeOutCompleted?.Invoke(success);
			}, isContinuous);
		}
		else
		{
			onFadeOutCompleted?.Invoke(obj: false);
		}
	}

	private void OnUiBlackMaskCompleted(EBlackMaskResult result)
	{
		if (result == EBlackMaskResult.Handoff || result == EBlackMaskResult.Preempted)
		{
			m_BlackMaskHandedOff = true;
			TryReacquireBlackMaskImmediately();
		}
	}

	private void TryReacquireBlackMaskImmediately()
	{
		if (m_BlackMaskReacquired || (curState != EState.Start && curState != EState.Restart))
		{
			return;
		}
		BlackMaskManager instance = BlackMaskManager.Instance;
		if (instance != null)
		{
			BlackMaskHandle activeHandle = instance.GetActiveHandle(EBlackMaskSource.TaskBlack);
			if (activeHandle?.Spec != null && activeHandle.Spec.IsContinuous)
			{
				ReacquireUiBlackMask("任务黑幕允许接管,立即把黑幕接回来(复用页面,画面不闪)");
			}
		}
	}

	private void ReacquireUiBlackMask(string reason)
	{
		if (!m_BlackMaskReacquired)
		{
			m_BlackMaskReacquired = true;
			BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0f, 0f, 0f, blockInput: true, isContinuous: true, isSkipFadeIn: true);
			blackMaskRequest.Source = EBlackMaskSource.Playable;
			blackMaskRequest.OnCompleted = OnUiBlackMaskCompleted;
			m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
		}
	}

	private void CheckReacquireBlackMask()
	{
		if (m_BlackMaskHandedOff && !m_BlackMaskReacquired && (curState == EState.Start || curState == EState.Restart) && BlackMaskManager.Instance != null && !BlackMaskManager.Instance.IsAnyShowing)
		{
			ReacquireUiBlackMask("接管者已关闭但开场重置未完成,重新补一块黑幕遮挡(可能有一帧空档)");
		}
	}

	private void OnUiBlackMaskTimeUp(float deltaTime)
	{
		if (m_BlackMaskTimerId != 0)
		{
			MJLog.LogError("【骑乘酷跑】初始状态重置超时,保底放弃玩法并解除黑幕,超时时间:{0},可破坏物待复位:{1},BT单位待创建:{2},主控重置状态:{3},轨道配置是否完成:{4}", 30f, m_BreakablePendingResetCount, m_BtMonsterPendingCreateCount, m_StartMainControlResetState, m_RailConfig != null, ELogModule.Playable);
			Abandon();
			CloseUiBlackMask();
		}
	}

	private bool TryGetMountPetEntity(out MountEntity petEntity)
	{
		petEntity = null;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			MountEntity entity = controllingEntity.GetEntity<MountEntity>();
			if (entity != null && entity.IsValid() && entity.data.entityType == EEntityType.Mount)
			{
				petEntity = entity;
				return true;
			}
		}
		return false;
	}

	private void SetRailCamera(RailConfigBase config)
	{
		if (curState == EState.Playing && config is RailCameraConfig railCameraConfig)
		{
			RailCameraTacticsBase.EnterRailCameraArgs enterRailCameraArgs = ClassManager.Get<RailCameraTacticsBase.EnterRailCameraArgs>();
			enterRailCameraArgs.config = railCameraConfig;
			enterRailCameraArgs.target = null;
			RailCameraTacticsBase.EnterCamera(railCameraConfig.cameraType, enterRailCameraArgs);
			ClassManager.Free(enterRailCameraArgs);
		}
	}

	private void RegisterListener()
	{
		if (!m_HasRegisterRailMoveListener)
		{
			EntityManager.ControllingEntity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Remove(OnRailMoveChangeControlCallback);
			EntityManager.ControllingEntity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Add(OnRailMoveChangeControlCallback);
			if (TryGetMountPetEntity(out var petEntity))
			{
				petEntity.handler.railMoveCompletedHandler.Remove(OnRailMoveCompleted);
				petEntity.handler.railMoveCompletedHandler.Add(OnRailMoveCompleted);
			}
			m_HasRegisterRailMoveListener = true;
		}
	}

	private void UnRegisterListener()
	{
		if (m_HasRegisterRailMoveListener)
		{
			EntityManager.ControllingEntity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Remove(OnRailMoveChangeControlCallback);
			if (TryGetMountPetEntity(out var petEntity))
			{
				petEntity.handler.railMoveCompletedHandler.Remove(OnRailMoveCompleted);
			}
			m_HasRegisterRailMoveListener = false;
		}
	}

	private void OnRailMoveChangeControlCallback(int railGroupId, int railId, int controlId)
	{
		ControlPoint controlPointConfig = GetControlPointConfig(railId, controlId);
		if (controlPointConfig == null || controlPointConfig.bindData.Count <= 0)
		{
			return;
		}
		foreach (RailBindData bindDatum in controlPointConfig.bindData)
		{
			if (bindDatum.config.Type == ERailConfigType.RailCamera)
			{
				SetRailCamera(bindDatum.config);
			}
		}
	}

	private void OnRailMoveCompleted(int railId)
	{
		if (curState == EState.Playing)
		{
			OpenUiBlackMask(OnRailMoveCompletedCallback);
		}
	}

	private void OnRailMoveCompletedCallback()
	{
		if (curState != EState.Idle)
		{
			SetCurrentState(EState.Finished);
		}
	}

	public void OnEnterSuccessTrigger()
	{
		if (curState != EState.Idle)
		{
			SetCurrentState(EState.Finished);
		}
	}

	private ControlPoint GetControlPointConfig(int railId, int controlId)
	{
		if (m_RailConfig == null)
		{
			return null;
		}
		foreach (Rail rail in m_RailConfig.railGroups.rails)
		{
			if (rail.ID != railId)
			{
				continue;
			}
			foreach (ControlPoint controlPoint in rail.controlPoints)
			{
				if (controlPoint.ID == controlId)
				{
					return controlPoint;
				}
			}
		}
		return null;
	}

	private void ExitRailCamera()
	{
		RailCameraTacticsBase.EndCameraWithoutType();
	}
}
