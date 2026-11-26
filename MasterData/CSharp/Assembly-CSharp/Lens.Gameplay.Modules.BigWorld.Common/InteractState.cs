using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class InteractState : BaseState
{
	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Attack, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: false);
		HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = 1f;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		heroSetIKWeightTransmitArgs.Free();
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Attack, canUse: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: true);
		HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = 0f;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		heroSetIKWeightTransmitArgs.Free();
		base.Leave(toStateId);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}
}
