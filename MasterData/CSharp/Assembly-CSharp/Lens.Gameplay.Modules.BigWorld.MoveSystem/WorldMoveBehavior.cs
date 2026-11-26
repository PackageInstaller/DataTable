using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class WorldMoveBehavior : SteeringBehavior
{
	private const float WALK_SPEED_RATIO = 0.2f;

	private EWorldMoveSpeedType m_WorldMoveSpeedType;

	protected float m_MoveSpeed;

	private bool m_IsForcedCustomSpeed;

	private bool m_HaveInitSpeed;

	private MyFloat m_SpeedReviseRatio;

	private MyFloat m_walkSpeed;

	private float m_Scale;

	private static readonly string Run = "Run_World";

	private static readonly string Walk = "Walk";

	private bool m_IsNpc;

	public const int NPC_MOVE_INTEGER_RUN = 3;

	public const int NPC_MOVE_INTEGER_WALK = 2;

	private bool m_IsGuideNavigator;

	private float m_PlayerActiveDistance = 10f;

	private float m_PlayerFollowDistance = 15f;

	private float m_NavigatorSpeedMin = 4f;

	private float m_NavigatorExtraSpeedMax = 6f;

	private float m_NavigatorAcceleration;

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		m_WorldMoveSpeedType = EWorldMoveSpeedType.Walk;
		m_IsForcedCustomSpeed = false;
		m_HaveInitSpeed = false;
		m_SpeedReviseRatio = m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio;
		m_Scale = m_entity.GetEntity<AliveEntity>().data.GetModelScale().x;
		m_walkSpeed = m_entity.GetEntity<AliveEntity>().data.aliveProperty.runBattleSpeed;
		if (entity.entity is WorldEntity worldEntity)
		{
			m_IsNpc = worldEntity.data.entityType == EEntityType.NPC && (worldEntity.worldData.worldType == EWorldObjectType.Npc || worldEntity.worldData.worldType == EWorldObjectType.NpcKiBo);
			m_IsGuideNavigator = worldEntity.worldData.worldType == EWorldObjectType.GuideNavigator;
			if (m_IsGuideNavigator && AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId) is GuideNavigatorUnit guideNavigatorUnit)
			{
				m_PlayerActiveDistance = guideNavigatorUnit.playerActivateDist;
				m_PlayerFollowDistance = guideNavigatorUnit.playerFollowDist;
				m_NavigatorSpeedMin = guideNavigatorUnit.navigatorMinWorldMoveSpeed;
				m_NavigatorExtraSpeedMax = guideNavigatorUnit.navigatorMaxExtraSpeed;
				m_NavigatorAcceleration = ((guideNavigatorUnit.navigatorAcceleration > 0f) ? guideNavigatorUnit.navigatorAcceleration : worldEntity.data.unitConfig.moveSpeedAcceleration);
			}
		}
	}

	public override void Decorate(DoMoveState state)
	{
		InitSpeed();
		state.TargetSpeed = m_MoveSpeed;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_IsForcedCustomSpeed = false;
		m_HaveInitSpeed = false;
		m_WorldMoveSpeedType = EWorldMoveSpeedType.Walk;
		m_MoveSpeed = 0f;
		m_IsNpc = false;
	}

	public void SetWorldMoveSpeed(EWorldMoveSpeedType type, float customSpeed = 0f)
	{
		if (customSpeed == 0f)
		{
			customSpeed = 5f;
		}
		m_HaveInitSpeed = false;
		m_WorldMoveSpeedType = type;
		m_MoveSpeed = customSpeed;
		InitSpeed();
	}

	public void ForceSetCustomSpeed(float customSpeed)
	{
		m_WorldMoveSpeedType = EWorldMoveSpeedType.Custom;
		m_MoveSpeed = customSpeed;
		m_IsForcedCustomSpeed = true;
		m_HaveInitSpeed = true;
	}

	private void InitSpeed()
	{
		if (!m_IsForcedCustomSpeed && (!m_IsGuideNavigator || !SetNavigatorSpeed()) && !m_HaveInitSpeed)
		{
			m_HaveInitSpeed = true;
			if (m_IsNpc)
			{
				InitNpcSpeed();
			}
			else
			{
				InitBlendSpeed();
			}
		}
	}

	private void InitBlendSpeed()
	{
		if (m_WorldMoveSpeedType == EWorldMoveSpeedType.Custom)
		{
			return;
		}
		float num = 0f;
		if (m_walkSpeed == -1)
		{
			num = m_entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed(Run, m_Scale);
			num = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeedNoScale(num, m_SpeedReviseRatio);
		}
		else
		{
			num = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeed(m_walkSpeed, m_SpeedReviseRatio, m_Scale);
		}
		if (num == 0f)
		{
			num = 5f;
		}
		if (m_WorldMoveSpeedType == EWorldMoveSpeedType.Run)
		{
			m_MoveSpeed = num;
		}
		else if (m_WorldMoveSpeedType == EWorldMoveSpeedType.Walk)
		{
			AnimatorBlendStateInfo animatorBlendStateInfo = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorBlendStateInfo(0, Run);
			if (animatorBlendStateInfo.blendChildInfos != null && animatorBlendStateInfo.blendChildInfos.Length > 1)
			{
				m_MoveSpeed = num * animatorBlendStateInfo.blendChildInfos[1].threshold;
			}
			else
			{
				m_MoveSpeed = num * 0.2f;
			}
		}
	}

	private void InitNpcSpeed()
	{
		float num = 0f;
		if (m_WorldMoveSpeedType == EWorldMoveSpeedType.Run)
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.npcMoveInteger = 3;
			num = m_entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed(Run, m_Scale);
		}
		else if (m_WorldMoveSpeedType == EWorldMoveSpeedType.Walk)
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.npcMoveInteger = 2;
			num = m_entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed(Walk, m_Scale);
		}
		else
		{
			num = m_MoveSpeed;
			float stateRootMotionSpeed = m_entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed(Walk, m_Scale);
			float stateRootMotionSpeed2 = m_entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed(Run, m_Scale);
			float num2 = (stateRootMotionSpeed + stateRootMotionSpeed2) * 0.5f;
			m_entity.GetEntity<AliveEntity>().state.globalData.npcMoveInteger = ((num < num2) ? 2 : 3);
		}
		num = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeedNoScale(num, m_SpeedReviseRatio);
		if (num <= 0f)
		{
			num = 5f;
			if (m_WorldMoveSpeedType == EWorldMoveSpeedType.Walk)
			{
				num *= 0.2f;
			}
		}
		m_MoveSpeed = num;
	}

	private bool SetNavigatorSpeed()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		Vector3 position = entity.transform.position;
		Vector3 velocity = entity.characterMovement.velocity;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return false;
		}
		Vector3 position2 = entity2.transform.position;
		Vector3 forward = entity2.transform.forward;
		float num = Vector3.Dot(position2 - position, forward);
		float num2 = Vector3.Dot(velocity, forward);
		float moveSpeed = m_MoveSpeed;
		float a = ((!(num < m_PlayerActiveDistance)) ? Mathf.Lerp(num2, m_NavigatorSpeedMin, Mathf.InverseLerp(m_PlayerActiveDistance, m_PlayerFollowDistance, num)) : (num2 + m_NavigatorExtraSpeedMax * (m_PlayerActiveDistance - num) / (m_PlayerActiveDistance + m_PlayerFollowDistance)));
		a = Mathf.Max(a, m_NavigatorSpeedMin);
		float num3 = m_NavigatorAcceleration * m_system.CurrentDeltaTime;
		m_MoveSpeed = Mathf.Clamp(a, moveSpeed - num3, moveSpeed + num3);
		return true;
	}

	public float GetSpeed()
	{
		InitSpeed();
		return m_MoveSpeed;
	}
}
