using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class SkillState : BaseState
{
	private float[] heightCollection = new float[3] { 0.5f, 1.2f, 2.5f };

	private bool m_leave;

	private bool m_useUnityRootMotion;

	private AnimatorCullingMode m_cullingMode;

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl && (m_data.skillSyncInfo.curFrame >= m_data.skillSyncInfo.frameCount || m_data.skillSyncInfo.skillState == ESkillStateType.None))
		{
			SkillEndAnim();
		}
	}

	private void SkillEndAnim()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		bool isBattle = entity.data.animator.blackBoard.isBattle;
		switch (entity.data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			if (entity.data.entityType == EEntityType.Monster)
			{
				if (isBattle)
				{
					if (entity.data.animator.hasRunBattle)
					{
						entity.data.animator.CrossFadeInFixedTime("Run", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
					}
					else
					{
						bool hasRunWorld = entity.data.animator.hasRunWorld;
						entity.data.animator.CrossFadeInFixedTime(hasRunWorld ? "Run_World" : "Locomotion", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
					}
					entity.state.ChangeState(EFsmStateType.Run);
				}
				else if (entity.data.animator.HasState("EngageToIdle"))
				{
					entity.data.animator.CrossFadeInFixedTime("EngageToIdle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
					entity.state.ChangeState(EFsmStateType.EngageIdle);
				}
				else
				{
					bool hasRunWorld2 = entity.data.animator.hasRunWorld;
					entity.data.animator.CrossFadeInFixedTime(hasRunWorld2 ? "Run_World" : "Locomotion", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
					entity.state.ChangeState(EFsmStateType.Run);
				}
			}
			else if (isBattle)
			{
				entity.data.animator.CrossFadeInFixedTime("Engage_Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.EngageIdle);
			}
			else if (entity.data.animator.HasState("EngageToIdle"))
			{
				entity.data.animator.CrossFadeInFixedTime("EngageToIdle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.EngageIdle);
			}
			else
			{
				entity.data.animator.CrossFadeInFixedTime("Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.Idle);
			}
			break;
		case ControlProperty.EMoveType.Air:
			if (isBattle)
			{
				entity.data.animator.CrossFadeInFixedTime("Engage_Idle_Air", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.EngageIdleAir);
			}
			else if (entity.data.animator.HasState("EngageToIdle_Air"))
			{
				entity.data.animator.CrossFadeInFixedTime("EngageToIdle_Air", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.EngageIdleAir);
			}
			else
			{
				entity.data.animator.CrossFadeInFixedTime("Idle_Air", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.IdleAir);
			}
			break;
		case ControlProperty.EMoveType.WaterSurface:
			if (isBattle)
			{
				entity.data.animator.CrossFadeInFixedTime("Engage_Idle_Water", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.EngageIdleWater);
			}
			else if (entity.data.animator.HasState("EngageToIdle_Water"))
			{
				entity.data.animator.CrossFadeInFixedTime("EngageToIdle_Water", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.EngageIdleWater);
			}
			else
			{
				entity.data.animator.CrossFadeInFixedTime("Idle_Water", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				entity.state.ChangeState(EFsmStateType.IdleWater);
			}
			break;
		}
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.skillSyncInfo.curSkillSlot == 401 || entity.data.skillSyncInfo.curSkillSlot == 402 || entity.data.skillSyncInfo.curSkillSlot == 403)
		{
			if (!entity.data.controlProperty.canMove)
			{
				return Vector3.zero;
			}
		}
		else if (!entity.data.controlProperty.canSkillMove)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += entity.LogicRotation * Quaternion.Inverse(blackBoard.rootRot) * entity.GetRootMotionVelocity(blackBoard.skillOffsetTime, blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += entity.data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += entity.LogicForward * GetMaxSpeed();
		}
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		zero += blackBoard.skillVelocity;
		entity.rootMotionController.FlushAccumulatedDeltas();
		zero = entity.characterMovement.ConstrainVectorToPlane(zero);
		CollisionManager.IsMoveBlock(m_entity, ref zero, heightCollection, BattleConfigManager.Data.skillMaintainDistanceDefault);
		return zero;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		if (m_data.skillSyncInfo.skillState != ESkillStateType.None)
		{
			using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		}
		Leave_RemoteControlled();
		base.Leave(toStateId);
	}

	private void Leave_RemoteControlled()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			SkillEndAnim();
		}
	}

	private void OnLeave()
	{
		if (!m_leave)
		{
			m_leave = true;
			AttackAlertArgs attackAlertArgs = ClassManager.Get<AttackAlertArgs>();
			attackAlertArgs.attackAlertType = EAttackAlertType.End;
			attackAlertArgs.entityId = m_data.entityId;
			attackAlertArgs.entity = m_entity;
			EntityManager.MainPlayer?.GetEntity<PlayerEntity>().DispatchUIEvent(EUIEventType.AttackAlertNotice, attackAlertArgs);
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.data.animator.cullingMode = m_cullingMode;
			if (entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.KiBoMonster || entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.DefenseTower)
			{
				entity.data.moveProperty.SetIgnoreSlide(_ignoreSlide: false);
				entity.data.moveProperty.SetCantPush(_cantPush: false);
			}
		}
	}

	protected override void EnterDefaultPose()
	{
		blackBoard.skillOffsetTime = 0f;
		m_leave = false;
		AttackAlertArgs attackAlertArgs = ClassManager.Get<AttackAlertArgs>();
		attackAlertArgs.attackAlertType = EAttackAlertType.Start;
		attackAlertArgs.entityId = m_data.entityId;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		attackAlertArgs.entity = m_entity;
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.DispatchUIEvent(EUIEventType.AttackAlertNotice, attackAlertArgs);
		m_cullingMode = m_entity.GetEntity<AliveEntity>().data.animator.cullingMode;
		entity.data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		if (entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.KiBoMonster || entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.DefenseTower)
		{
			entity.data.moveProperty.SetIgnoreSlide(_ignoreSlide: true);
			entity.data.moveProperty.SetCantPush(_cantPush: true);
		}
	}

	public override void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		if (m_data.controlProperty.canSkillMove)
		{
			SkillTranslate(velocity, accumulatedVelocity, deltaTime);
		}
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (!m_data.controlProperty.canSkillMove)
		{
			return m_entity.GetEntity<AliveEntity>().LogicPosition;
		}
		return BaseTranslateTransform(velocity, accumulatedVelocity, deltaTime, applyToTransform);
	}
}
