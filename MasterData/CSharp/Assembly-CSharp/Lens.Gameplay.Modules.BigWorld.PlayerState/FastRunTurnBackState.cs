using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayerState;

public class FastRunTurnBackState : BaseState
{
	private Quaternion startRotation;

	protected override void EnterDefaultPose()
	{
		startRotation = m_entity.entity.transform.rotation;
		m_entity.entity.data.animator.SetBool(AnimParamHash.Turn, value: true);
		m_entity.entity.data.animator.SetBool(AnimParamHash.FastRunning, value: true);
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += startRotation * (m_entity.GetEntity<AliveEntity>().data.GetModelScale().x * m_entity.GetEntity<AliveEntity>().rootMotionController.offsetValue * m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentDeltaVelocity(blackBoard.deltaTime));
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += m_entity.GetEntity<AliveEntity>().data.transform.forward * GetMaxSpeed();
		}
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		return m_entity.GetEntity<AliveEntity>().characterMovement.ConstrainVectorToPlane(zero);
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Turn, value: false);
	}
}
