namespace Lens.Gameplay.Modules.BigWorld.Common;

public class WeakBreakEndState : BaseState
{
	private float m_weakTime;

	private float m_weakEndTime;

	private bool m_startRecovery;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		m_weakEndTime -= blackBoard.deltaTime;
		if (m_weakEndTime <= 0f)
		{
			m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Idle);
		}
	}

	public override void OnFixedUpdate()
	{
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
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		if (m_entity.GetEntity<AliveEntity>().data is HeroData heroData)
		{
			heroData.SetUnderControlWarningState(EUnderControlWarningType.EBreak, isAdd: false);
		}
		base.Leave(toStateId);
	}

	public override void ChangePose()
	{
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.Play("");
		m_weakEndTime = m_entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue(220);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		if (m_entity.GetEntity<AliveEntity>().data is HeroData heroData)
		{
			heroData.SetUnderControlWarningState(EUnderControlWarningType.EBreak, isAdd: true);
		}
	}
}
