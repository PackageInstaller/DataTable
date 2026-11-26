using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class DashAction : EntityAction
{
	public int dashSkillSlot { get; set; }

	public bool isOpposite { get; set; }

	public MyFloat time { get; set; }

	private MyFloat m_time { get; set; }

	private MyVector2 m_direction { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		m_time = TimeManager.globalTime.ToFloat();
		m_direction = m_entity.entity.data.transform.forward.ToVector2XZ();
		if (isOpposite)
		{
			m_direction = -m_direction;
		}
		CastDash();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		Move(m_direction);
	}

	public override bool IsFinished()
	{
		return TimeManager.globalTime - m_time >= time;
	}

	private bool CastDash()
	{
		SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(dashSkillSlot);
		if (skillBySlot == null)
		{
			LogManager.Log($"单位 - {m_entity.entity.data.configId} - {m_entity.entity.data.configName} dash技能槽不存在技能 - {dashSkillSlot}");
			return true;
		}
		SkillCDManager.MakeSkillReady(m_entity.GetEntity<AliveEntity>().data, skillBySlot.id);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillBySlot.id;
		skillTransmitArgs.slot = dashSkillSlot;
		skillTransmitArgs.direction = m_direction;
		m_entity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		return m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == skillBySlot.id;
	}

	private void Move(MyVector2 dir)
	{
		using MoveTransmitArgs moveTransmitArgs = ClassManager.Get<MoveTransmitArgs>();
		moveTransmitArgs.moveStatus = ((m_entity.entity.data.entityType != EEntityType.Hero) ? MoveTransmitArgs.EMoveStatus.MovingDirection : MoveTransmitArgs.EMoveStatus.MovingJoyStick);
		moveTransmitArgs.dir = dir;
		m_entity.entity.Transmit(ETransmitType.Move, moveTransmitArgs);
	}
}
