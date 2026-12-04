using CSnap.Math;
using CustomGamePlay;
using Entitas;
using KinematicCharacterController;
using UnityEngine;
using UnityEngine.AI;
using cfg.common;

namespace CSnap.Core;

public class MonsterNavCharacterKCC : MonsterNavMeshAgent, ICharacterController, IKccControllerProxy
{
	public float customColliderRaidus = 0.7f;

	private bool m_UseGravity = true;

	private readonly KinematicCharacterMotor m_KinematicCharacterMotor;

	private readonly ICharacterControllerProxy m_CharacterControllerProxy;

	private readonly ITransformView m_TransformView;

	protected readonly NavMeshCharacterKCC m_NavCharacterKCC;

	private CapsuleCollider m_CapsuleCollider;

	private readonly float m_AfterRotationWaitDuration = 0.7f;

	private float m_AfterRotationWaitTime;

	private PawnMoveConfigs StaticMonsterPawnMoveConfig;

	public bool IsKccTickable { get; set; }

	public bool UseGravity
	{
		get
		{
			return m_UseGravity;
		}
		set
		{
			m_UseGravity = value;
			KCCMotor.SetGroundSolvingActivation(value);
		}
	}

	public KinematicCharacterMotor KCCMotor => m_KinematicCharacterMotor;

	public void SetKccTickable(bool tickable)
	{
		if (IsKccTickable != tickable && m_KinematicCharacterMotor != null && m_NavCharacterKCC != null)
		{
			m_KinematicCharacterMotor?.SetKccMotorTickable(tickable);
			m_NavCharacterKCC?.SetKccNavMeshTickable(tickable);
			IsKccTickable = tickable;
		}
	}

	public override bool MoveToDestination(float3 destination, int status)
	{
		if (!AIUtility.IsValidLocation(destination) || !navAgent.isOnNavMesh)
		{
			return false;
		}
		if (navAgent.isOnOffMeshLink)
		{
			return true;
		}
		if (!m_NavCharacterKCC.MoveToDestination(destination.ToVector3(), Vector3.down, (NavMeshPathStatus)status))
		{
			return HasArrived();
		}
		return true;
	}

	public MonsterNavCharacterKCC(World world, Entity ownerEntity, IKccAgent kccAgent)
		: base(world, ownerEntity, kccAgent)
	{
		KccAgent = kccAgent;
		if (StaticMonsterPawnMoveConfig == null)
		{
			StaticMonsterPawnMoveConfig = KccAgent.GetStaticMonsterPawnMoveConfig();
		}
		if (StaticMonsterPawnMoveConfig != null && StaticMonsterPawnMoveConfig.Configs.Count > 0 && OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor)
		{
			combatBasePawnActor.SetMoveConfigs(StaticMonsterPawnMoveConfig);
		}
		m_KinematicCharacterMotor = KccAgent.GetKinematicCharacterMotor;
		if (m_KinematicCharacterMotor != null)
		{
			m_KinematicCharacterMotor.enabled = true;
			m_KinematicCharacterMotor.CharacterController = this;
			float3 logicPosition = OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			m_KinematicCharacterMotor.SetPosition(logicPosition.ToVector3());
			if ((bool)m_KinematicCharacterMotor)
			{
				m_KinematicCharacterMotor.enabled = true;
			}
			m_KinematicCharacterMotor.MaxStepHeight = GetSetting().AgentClimb;
			m_KinematicCharacterMotor.MaxStableSlopeAngle = GetSetting().AgentSlope;
		}
		m_NavCharacterKCC = KccAgent.GetNavMeshCharacterKCC;
		if ((bool)m_NavCharacterKCC)
		{
			m_NavCharacterKCC.enabled = true;
		}
		m_CharacterControllerProxy = OwnerEntity.GetEntityActor<IEntityActor>() as ICharacterControllerProxy;
		m_TransformView = m_CharacterControllerProxy as ITransformView;
		navAgent.updatePosition = false;
		navAgent.updateRotation = false;
		int areaMask = (navAgent.areaMask = 1 << NavMesh.GetAreaFromName("Walkable"));
		navAgent.areaMask = areaMask;
		SetOrientToMovement(enable: true);
		m_CapsuleCollider = KccAgent.GetCapsuleCollider;
		UseGravity = true;
		if (ownerEntity.HasTag(1018) || PawnUtil.IsMinion(ownerEntity) || PawnUtil.IsCar(ownerEntity))
		{
			KCCMotor.CanBePushedByLayers = 0;
		}
	}

	protected virtual bool IsTouchGround()
	{
		float3 position = m_TransformView.GetPosition();
		float3 nextPosition = GetNextPosition();
		return position.y <= nextPosition.y;
	}

	public override bool IsOnGround()
	{
		if (!m_KinematicCharacterMotor.GroundingStatus.IsStableOnGround)
		{
			return IsTouchGround();
		}
		return true;
	}

	public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
	{
		currentRotation = m_TransformView.GetRotation().ToQuaternion();
	}

	public override float3 GetDesiredVelocity()
	{
		return base.GetDesiredVelocity();
	}

	public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
	{
		float3 desiredVelocity = VelocityComponent.DesiredVelocity;
		float3 zero = float3.zero;
		MonsterInstance monsterInstance = OwnerEntity.GetComponent<MonsterInfoComponent, Game>()?.InstanceInfo;
		if (monsterInstance != null && monsterInstance.MoveArg.Contains(1))
		{
			m_AfterRotationWaitTime = Mathf.Max(m_AfterRotationWaitTime - deltaTime, 0f);
			if (m_AfterRotationWaitTime > 0f)
			{
				zero = float3.zero;
				zero.y = desiredVelocity.y;
			}
			else
			{
				Quaternion identity = Quaternion.identity;
				if (!(desiredVelocity.ToVector3().sqrMagnitude > 0f))
				{
					currentVelocity = desiredVelocity.ToVector3();
					return;
				}
				identity = Quaternion.LookRotation(desiredVelocity.ToVector3().normalized);
				float y = KccAgent.GetAgentRotation().ToQuaternion().eulerAngles.y;
				float num = Mathf.Abs(identity.eulerAngles.y - y);
				if (num <= 5f || 360f - num <= 5f)
				{
					zero = desiredVelocity;
				}
				else
				{
					zero = desiredVelocity;
					float num2 = Mathf.Clamp(num / 30f, 0.2f, 1.2f);
					m_AfterRotationWaitTime = m_AfterRotationWaitDuration * num2;
				}
			}
		}
		else
		{
			zero = desiredVelocity;
		}
		float y2 = zero.y;
		if (IsTouchGround() && !navAgent.isOnOffMeshLink)
		{
			y2 = math.max(0f, y2);
		}
		currentVelocity = new Vector3(zero.x, y2, zero.z);
	}

	public void UpdateAdditiveVelocity(ref Vector3 additiveVelocity, float deltaTime)
	{
		additiveVelocity = MoveUtil.GetAdditiveVelocity(OwnerEntity).ToVector3();
	}

	public ECollisionType GetCollisionType(Transform colliderTransform)
	{
		return MoveUtil.GetCollisionType(OwnerEntity, colliderTransform);
	}

	public void BeforeCharacterUpdate(float deltaTime)
	{
	}

	public void PostGroundingUpdate(float deltaTime)
	{
	}

	public void AfterCharacterUpdate(float deltaTime)
	{
	}

	public bool IsColliderValidForCollisions(Collider coll)
	{
		Entity entityByCollider = EntityActorUtil.GetEntityByCollider(coll, onlyGetPlayerOrMonster: true);
		return MoveUtil.CheckIsColliderValidForCollisions(World, OwnerEntity, m_CapsuleCollider, coll, entityByCollider);
	}

	public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
	}

	public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
	}

	public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
	{
	}

	public void OnDiscreteCollisionDetected(Collider hitCollider)
	{
	}

	public override float3 GetVelocity()
	{
		return m_KinematicCharacterMotor.Velocity.ToFloat3();
	}

	protected override void OnTraverseStart()
	{
		base.OnTraverseStart();
		KCCMotor.enabled = false;
	}

	protected override void OnTraverseEnd(bool interrupt = false)
	{
		base.OnTraverseEnd(interrupt);
		KCCMotor.enabled = true;
	}

	public override bool Warp(float3 newPosition)
	{
		m_TransformView.SetPosition(newPosition);
		return base.Warp(newPosition);
	}

	public override bool WarpHorizontal(float3 newPosition)
	{
		float3 position = m_TransformView.GetPosition();
		m_TransformView.SetPosition(new float3(newPosition.x, position.y, newPosition.z));
		return base.WarpHorizontal(newPosition);
	}
}
