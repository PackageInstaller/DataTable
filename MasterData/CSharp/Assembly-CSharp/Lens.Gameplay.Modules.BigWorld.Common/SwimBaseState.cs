using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class SwimBaseState : BaseState
{
	protected float p_normalVelocity;

	protected float p_fastVelocity;

	protected float p_normalAngularVelocity;

	protected float p_fastAngularVelocity;

	protected float p_currentMaxSpeed;

	protected CameraFixedFollow fixedFollow;

	private static MyCurve DefaultCurve = new MyCurve
	{
		warpMode = MyCurve.WrapMode.ClampForever,
		keys = new List<MyCurveKeyframe>
		{
			new MyCurveKeyframe
			{
				time = 0,
				inSlope = 0,
				outSlope = 0,
				value = 0
			},
			new MyCurveKeyframe
			{
				time = 1,
				inSlope = 1.25f,
				outSlope = 1.25f,
				value = 1
			}
		}
	};

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		if (entity.GetEntity<AliveEntity>().data is HeroData heroData)
		{
			p_normalVelocity = heroData.heroConfig.GetSwimParam().get_Item(0);
			p_fastVelocity = heroData.heroConfig.GetSwimParam().get_Item(1);
			p_normalAngularVelocity = heroData.heroConfig.GetSwimParam().get_Item(2);
			p_fastAngularVelocity = heroData.heroConfig.GetSwimParam().get_Item(3);
		}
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
		if (!BattleManager.IsInBattle(m_entity))
		{
			CameraManager.isNeedShowFace = true;
		}
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		fixedFollow = null;
		p_currentMaxSpeed = 0f;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
		fixedFollow = newBigWorldCameraTacticsManager.fixFollow as CameraFixedFollow;
		if (!BattleManager.IsInBattle(m_entity))
		{
			CameraManager.isNeedShowFace = false;
			fixedFollow.ZoomOutWithTarget();
		}
	}

	public override void Move(bool addVelocity = false)
	{
	}

	protected new virtual float GetSwimmingFriction()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.swimmingFriction;
	}

	protected new virtual void Swimming(Vector3 desiredVelocity)
	{
		float num = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.ImmersionDepth(m_entity.GetEntity<AliveEntity>().transform.position);
		float num2 = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.buoyancy * num;
		Vector3 velocity = m_entity.GetEntity<AliveEntity>().characterMovement.velocity;
		velocity.y = 0f;
		Vector3 vector = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector() * (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.buoyancy * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.underWaterRatio - num2);
		float num3 = Mathf.Abs(m_entity.GetEntity<AliveEntity>().data.characterControlProperty.underWaterRatio - num2);
		Vector3 planeNormal = -1f * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityDirection();
		desiredVelocity = desiredVelocity.projectedOnPlane(planeNormal);
		Vector3 waterNormal = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.waterNormal;
		if (Vector3.Dot(m_entity.entity.transform.forward, waterNormal) <= 0.01415f)
		{
			float swimmingFriction = GetSwimmingFriction();
			velocity = CalcVelocity(velocity, desiredVelocity, swimmingFriction, isFluid: true);
			velocity += vector;
			if (num3 <= 0.01f)
			{
				velocity = velocity.projectedOnPlane(planeNormal);
			}
			Vector3 velocity2 = m_entity.GetEntity<AliveEntity>().transform.forward * Vector3.ProjectOnPlane(velocity, Vector3.up).magnitude;
			velocity2.y = velocity.y;
			SetVelocity(velocity2);
		}
		else
		{
			Vector3 velocity3 = Vector3.ProjectOnPlane(m_entity.entity.transform.forward, waterNormal).normalized * desiredVelocity.magnitude;
			if (num3 > 0.01f)
			{
				velocity3 += vector;
			}
			SetVelocity(velocity3);
		}
	}

	protected override float GetMaxAcceleration()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.swimmingMaxAcceleration;
	}
}
