using System;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NpcControlSystem : BaseManualUpdateSystem, ITransmit
{
	[Flags]
	private enum DirtyFlag
	{
		ControlNotReady = 2,
		SnapshotDirty = 4,
		ControlStateDirty = 8,
		CachedTurnDir = 0x10,
		CanMoveDirty = 0x20,
		DirtyMask = ControlNotReady | SnapshotDirty | ControlStateDirty | CachedTurnDir | CanMoveDirty
	}

	private EntityHandle m_EntityHandle;

	private NpcEntity m_NpcEntity;

	private NpcData m_NpcData;

	private Fsm m_State;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator m_Animator;

	private bool m_LastOnGround;

	private bool m_LastCanMove;

	private bool m_LastInCollisionArea;

	private bool m_FsmStateHandlerRegistered;

	private int m_DirtyFlagMask;

	private Vector3 m_CacheTurnDir;

	public override string className { get; set; } = "NpcControlSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

	public override int CheckDirtyInterval => 1;

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	private bool HasControlSnapshot => !HasDirtyFlag(DirtyFlag.SnapshotDirty);

	public override async UniTask Initialize(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
		NpcEntity npcEntity = (m_NpcEntity = entityHandle.GetEntity<NpcEntity>());
		m_NpcData = npcEntity.data;
		m_State = npcEntity.state;
		m_Animator = npcEntity.data.animator;
		m_DirtyFlagMask = 0;
		SetDirtyFlag(DirtyFlag.ControlNotReady, value: true);
		SetDirtyFlag(DirtyFlag.SnapshotDirty, value: true);
		SetDirtyFlag(DirtyFlag.ControlStateDirty, value: true);
		m_FsmStateHandlerRegistered = false;
		RegisterCanMoveChangedHandler(npcEntity);
		npcEntity.transform.gameObject.AddComponent<ColliderProbe>().SetColliderProbe(ray: true);
		npcEntity.SetCharacterMovement(npcEntity.data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		npcEntity.data.characterControlProperty.characterMovement = npcEntity.characterMovement;
		npcEntity.characterMovement.useCharacterCollision = false;
		npcEntity.characterMovement.entityId = npcEntity.data.entityId;
		npcEntity.characterMovement.Reset();
		npcEntity.characterMovement.OPEN_3C_SMART = true;
		npcEntity.characterMovement.rootTransform = ((npcEntity.rootMotionController != null) ? npcEntity.rootMotionController.transform : npcEntity.model.transform);
		npcEntity.data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(npcEntity.data.unitConfig.characterControl[0]);
		npcEntity.characterMovement.slopeLimit = npcEntity.data.characterControlProperty.slopeLimit;
		npcEntity.characterMovement.stepOffset = npcEntity.data.characterControlProperty.stepOffset;
		npcEntity.characterMovement.perchOffset = npcEntity.data.characterControlProperty.perchOffset;
		npcEntity.characterMovement.slideMaxDisplacementWithUnit = npcEntity.data.characterControlProperty.slideMaxDisplacementWithUnit;
		npcEntity.characterMovement.slideMaxDisplacementWithWall = npcEntity.data.characterControlProperty.slideMaxDisplacementWithWall;
		npcEntity.characterMovement.rigidbody.mass = npcEntity.data.characterControlProperty.mass;
		npcEntity.characterMovement.OnValidate();
		npcEntity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		npcEntity.characterMovement.colliderFilterCallback = OnColliderFilterCallback;
		npcEntity.characterMovement.collisionBehaviorCallback = OnCollisionBehaviorCallback;
		npcEntity.data.characterControlProperty.useRootMotion = false;
		npcEntity.characterMovement.collisionLayers = -2147477887;
		npcEntity.data.animator.applyRootMotion = true;
		npcEntity.data.animator.stateNotify.Add(OnAnimateChange);
	}

	private bool OnColliderFilterCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return false;
		}
		NpcEntity entity = m_EntityHandle.GetEntity<NpcEntity>();
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle == null)
		{
			if (!entity.data.moveProperty.IgnoreBarrierBlock)
			{
				if (collider.TryGetComponent<CollisionSoundTag>(out var component))
				{
					return entity.CheckMask((int)component.colliderType, ECollisionDefinitionType.Ignore);
				}
				return false;
			}
			return true;
		}
		AliveEntity entity2 = entityFromCollider.entityHandle.GetEntity<AliveEntity>();
		if (entity2.data == null)
		{
			return false;
		}
		if (entity.data.moveProperty.IgnoreEntityBlock)
		{
			return true;
		}
		if (entity2.data.moveProperty.IgnoreEntityBeBlocker)
		{
			return true;
		}
		if (collider.gameObject.layer == 31)
		{
			return true;
		}
		if (entity.data.characterControlProperty.IgnoreRootCollider)
		{
			return true;
		}
		if (entity.CheckMask(entity2.data.collisionType, ECollisionDefinitionType.Ignore) || entity2.CheckMask(entity.data.collisionType, ECollisionDefinitionType.Ignore))
		{
			return true;
		}
		return false;
	}

	private CollisionBehavior OnCollisionBehaviorCallback(Collider collider)
	{
		if (!Singleton<CollisionManager>.isInstanced)
		{
			return CollisionBehavior.Default;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle?.entity == null)
		{
			return CollisionBehavior.Default;
		}
		if (entityFromCollider.entityHandle.entity.data == null)
		{
			return CollisionBehavior.Default;
		}
		if (!EntityUtility.CheckBlacklistCollisionBehavior(entityFromCollider.entityHandle))
		{
			return CollisionBehavior.Default;
		}
		return (CollisionBehavior)34;
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("NpcControlSystem::OnUpdate"))
		{
			NpcEntity npcEntity = GetNpcEntity();
			if (npcEntity == null)
			{
				ClearDirty();
			}
			else if (IsControlStateReady(npcEntity))
			{
				RefreshControlStateSnapshot(npcEntity);
				DoTurn(m_CacheTurnDir);
			}
		}
	}

	public override void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.Turn && args is CommonArgs commonArgs)
		{
			DoTurn(commonArgs.GetValue<Vector3>("TargetDirection"));
		}
	}

	public override void OnReset()
	{
		NpcEntity npcEntity = GetNpcEntity();
		if (npcEntity != null)
		{
			UnregisterFsmStateHandler(npcEntity);
			UnregisterCanMoveChangedHandler(npcEntity);
			npcEntity.data.animator.stateNotify.Remove(OnAnimateChange);
			npcEntity.data.crossFadeHandler.Remove(OnAnimateChange);
			UnityEngine.Object.DestroyImmediate(npcEntity.data.transform.gameObject.GetComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
			UnityEngine.Object.DestroyImmediate(npcEntity.transform.gameObject.GetComponent<ColliderProbe>());
		}
		m_EntityHandle = null;
		m_NpcEntity = null;
		m_NpcData = null;
		m_State = null;
		m_Animator = null;
		m_FsmStateHandlerRegistered = false;
		m_DirtyFlagMask = 0;
		m_CacheTurnDir = Vector3.zero;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		if (m_EntityHandle == null)
		{
			return false;
		}
		return ACF.IntersectionFlag(m_DirtyFlagMask, 62);
	}

	public override void OnManualUpdate(float deltaTime)
	{
		NpcEntity npcEntity = GetNpcEntity();
		if (npcEntity == null)
		{
			ClearDirty();
			return;
		}
		OnUpdateDeltaTime(deltaTime);
		IsNeedUpdate = CheckIsNeedKeepUpdate(npcEntity);
	}

	public void OnAnimateChange(int layer, StateNotifyType notifyType, string stateName)
	{
		if (notifyType == StateNotifyType.PrepEnter && stateName == "Evade_BackTurnFastRun")
		{
			NpcEntity npcEntity = GetNpcEntity();
			if (npcEntity != null)
			{
				Vector2 vector = new Vector2(npcEntity.transform.forward.x, npcEntity.transform.forward.z);
				Vector2.Angle(vector, npcEntity.data.inputVector);
				Quaternion rotation = Quaternion.LookRotation(new Vector3(vector.x, 0f, vector.y) * -1f, Vector3.up);
				npcEntity.SetRotation(rotation);
			}
		}
	}

	public void OnAnimateChange(EAnimationType type, MyFloat f)
	{
	}

	private void DoTurn(Vector3 targetDir)
	{
		if (targetDir == Vector3.zero)
		{
			return;
		}
		NpcEntity npcEntity = GetNpcEntity();
		if (npcEntity != null)
		{
			if (!IsControlStateReady(npcEntity))
			{
				m_CacheTurnDir = targetDir;
				SetDirtyFlag(DirtyFlag.CachedTurnDir, value: true);
				return;
			}
			if (npcEntity.state.currentFsmStateType == EFsmStateType.Turn)
			{
				m_CacheTurnDir = targetDir;
				SetDirtyFlag(DirtyFlag.CachedTurnDir, value: true);
				return;
			}
			m_CacheTurnDir = Vector3.zero;
			SetDirtyFlag(DirtyFlag.CachedTurnDir, value: false);
			Vector3 vector = Vector3.ClampMagnitude(targetDir, 1f);
			Vector3 forward = npcEntity.data.transform.forward;
			Vector3 vector2 = Vector3.Cross(forward, vector);
			float num = Vector3.Angle(forward.toXZ(), vector.toXZ());
			npcEntity.state.globalData.moveDirection = ((vector2.y < 0f) ? (0f - num) : num);
			npcEntity.state.SetFloat(npcEntity.state.globalData.MoveDirection, Mathf.Abs(num));
			npcEntity.state.SetTrigger(npcEntity.state.globalData.Turn);
		}
	}

	private NpcEntity GetNpcEntity()
	{
		if (m_NpcEntity != null && m_NpcEntity.IsValid())
		{
			return m_NpcEntity;
		}
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return null;
		}
		m_NpcEntity = m_EntityHandle.GetEntity<NpcEntity>();
		if (m_NpcEntity == null)
		{
			return null;
		}
		m_NpcData = m_NpcEntity.data;
		m_State = m_NpcEntity.state;
		m_Animator = m_NpcEntity.data.animator;
		return m_NpcEntity;
	}

	private bool IsControlStateReady(NpcEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		m_NpcData = entity.data;
		m_State = entity.state;
		m_Animator = entity.data?.animator;
		bool flag = m_NpcData != null && m_State?.globalData != null;
		if (flag && HasDirtyFlag(DirtyFlag.ControlNotReady))
		{
			SetDirtyFlag(DirtyFlag.ControlStateDirty, value: true);
		}
		SetDirtyFlag(DirtyFlag.ControlNotReady, !flag);
		if (flag)
		{
			EnsureFsmStateHandlerRegistered(entity);
		}
		return flag;
	}

	private void EnsureFsmStateHandlerRegistered(NpcEntity entity)
	{
		if (!m_FsmStateHandlerRegistered && entity?.handler != null && entity.state != null)
		{
			entity.handler.onFsmStateChange.Add(OnFsmStateChange);
			m_FsmStateHandlerRegistered = true;
		}
	}

	private void UnregisterFsmStateHandler(NpcEntity entity)
	{
		if (m_FsmStateHandlerRegistered && entity?.handler != null)
		{
			entity.handler.onFsmStateChange.Remove(OnFsmStateChange);
			m_FsmStateHandlerRegistered = false;
		}
	}

	private void OnFsmStateChange(EFsmStateType fromState, EFsmStateType toState)
	{
		bool flag = IsNeedUpdateFsmState(fromState);
		bool flag2 = IsNeedUpdateFsmState(toState);
		if ((flag != flag2) | flag2)
		{
			SetDirtyFlag(DirtyFlag.ControlStateDirty, value: true);
		}
	}

	private void RegisterCanMoveChangedHandler(NpcEntity entity)
	{
		if (entity?.data?.controlProperty != null)
		{
			entity.data.controlProperty.onCanMoveChanged -= OnCanMoveChanged;
			entity.data.controlProperty.onCanMoveChanged += OnCanMoveChanged;
		}
	}

	private void UnregisterCanMoveChangedHandler(NpcEntity entity)
	{
		if (entity?.data?.controlProperty != null)
		{
			entity.data.controlProperty.onCanMoveChanged -= OnCanMoveChanged;
		}
	}

	private void OnCanMoveChanged(bool canMove)
	{
		SetDirtyFlag(DirtyFlag.CanMoveDirty, value: true);
	}

	private void RefreshControlStateSnapshot(NpcEntity entity)
	{
		if (!IsControlStateReady(entity))
		{
			return;
		}
		bool flag = entity.data.characterControlProperty.IsGrounded();
		bool canMove = entity.data.controlProperty.canMove;
		bool flag2 = m_LastInCollisionArea;
		bool hasControlSnapshot = HasControlSnapshot;
		if (!flag)
		{
			flag2 = entity.IsInCollisionArea();
			if (!hasControlSnapshot || flag2 != m_LastInCollisionArea)
			{
				entity.data.characterControlProperty.isInCollisionArea = flag2;
			}
		}
		if (!hasControlSnapshot || flag != m_LastOnGround)
		{
			SetStateOnGround(flag);
			m_Animator?.SetBool(AnimParamHash.OnGround, flag);
		}
		if (!hasControlSnapshot || canMove != m_LastCanMove)
		{
			SetStateCanMove(canMove);
		}
		m_LastOnGround = flag;
		m_LastCanMove = canMove;
		m_LastInCollisionArea = flag2;
		SetDirtyFlag(DirtyFlag.SnapshotDirty, value: false);
		SetDirtyFlag(DirtyFlag.ControlStateDirty, value: false);
		SetDirtyFlag(DirtyFlag.CanMoveDirty, value: false);
	}

	private void SetStateOnGround(bool isOnGround)
	{
		if (m_State?.globalData != null)
		{
			m_State.SetBool(m_State.globalData.OnGround, isOnGround);
		}
	}

	private void SetStateCanMove(bool canMove)
	{
		if (m_State?.globalData != null)
		{
			m_State.SetBool(m_State.globalData.CanMove, canMove);
		}
	}

	private bool CheckIsNeedKeepUpdate(NpcEntity entity)
	{
		if (entity == null || entity.data == null || entity.data.controlProperty.background)
		{
			return false;
		}
		if (!IsControlStateReady(entity))
		{
			return true;
		}
		if (HasDirtyFlag(DirtyFlag.CachedTurnDir))
		{
			return true;
		}
		if (!HasControlSnapshot)
		{
			return true;
		}
		if (!m_LastOnGround)
		{
			return true;
		}
		return IsNeedUpdateFsmState(entity.state.currentFsmStateType);
	}

	private bool HasDirtyFlag(DirtyFlag flag)
	{
		return ACF.HasFlag(m_DirtyFlagMask, (int)flag);
	}

	private void SetDirtyFlag(DirtyFlag flag, bool value)
	{
		if (value)
		{
			m_DirtyFlagMask = ACF.SetFlag(m_DirtyFlagMask, (int)flag);
			MarkDirty();
		}
		else
		{
			m_DirtyFlagMask = ACF.ClearFlag(m_DirtyFlagMask, (int)flag);
		}
	}

	private static bool IsNeedUpdateFsmState(EFsmStateType stateType)
	{
		if (stateType != EFsmStateType.Turn && stateType != EFsmStateType.JumpLoop && stateType != EFsmStateType.Fall && stateType != EFsmStateType.FallHigh && stateType != EFsmStateType.FastRunFall && stateType != EFsmStateType.Swim && stateType != EFsmStateType.StartSwim && stateType != EFsmStateType.SprintSwim && stateType != EFsmStateType.SwimTurnBack && stateType != EFsmStateType.IdleWater && stateType != EFsmStateType.RunWater && stateType != EFsmStateType.JumpLoopW && stateType != EFsmStateType.FallW && stateType != EFsmStateType.Fly && stateType != EFsmStateType.TakeOff && stateType != EFsmStateType.LandOn && stateType != EFsmStateType.FlyIdle && stateType != EFsmStateType.FlySprint && stateType != EFsmStateType.IdleAir && stateType != EFsmStateType.RunAir && stateType != EFsmStateType.Move && stateType != EFsmStateType.Run && stateType != EFsmStateType.FastRun && stateType != EFsmStateType.Rotate && stateType != EFsmStateType.SprintW && stateType != EFsmStateType.GlideIdle && stateType != EFsmStateType.GlideSprint && stateType != EFsmStateType.GlideMove && stateType != EFsmStateType.HookFlyIdle && stateType != EFsmStateType.HookFlySprint && stateType != EFsmStateType.HookFly && stateType != EFsmStateType.FlightTravelMove && stateType != EFsmStateType.FlightTravelRush)
		{
			return stateType == EFsmStateType.FlightTravelEvade;
		}
		return true;
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private void ClearDirty()
	{
		IsNeedUpdate = false;
	}
}
