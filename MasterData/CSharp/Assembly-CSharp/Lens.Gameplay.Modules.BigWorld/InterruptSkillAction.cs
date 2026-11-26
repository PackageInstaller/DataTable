using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class InterruptSkillAction : EntityAction
{
	public override void OnEnter()
	{
		base.OnEnter();
		InterruptSkill();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		InterruptSkill();
	}

	public override bool IsFinished()
	{
		return m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId < 0;
	}

	private void InterruptSkill()
	{
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		m_entity.entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
	}
}
