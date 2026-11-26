using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PopperPartySteppingOnBananaState : BaseState
{
	private ulong m_uniqueId;

	protected override void EnterDefaultPose()
	{
		PopperPartyStateArgs popperPartyStateArgs = blackBoard.popperPartyStateArgs;
		m_uniqueId = popperPartyStateArgs.uniqueId;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.animator.Play("Hit_H");
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			using (FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>())
			{
				filterElementTransmitArgs.uniqueId = m_uniqueId;
				m_entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
			}
		}
	}
}
