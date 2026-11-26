using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class LandOnGroundState : BaseGroundState
{
	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = true;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().CrossFade("Land_Ground", 0.25f);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
	}
}
