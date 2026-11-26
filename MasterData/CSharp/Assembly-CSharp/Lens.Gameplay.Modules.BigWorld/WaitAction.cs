namespace Lens.Gameplay.Modules.BigWorld;

public class WaitAction : EntityAction
{
	public enum WaitType
	{
		Time,
		UntilCanMove,
		UntilCanCastSkill
	}

	public WaitType waitType { get; set; }

	public MyFloat time { get; set; }

	public int skillSlot { get; set; }

	private MyFloat m_time { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		m_time = TimeManager.globalTime.ToFloat();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override bool IsFinished()
	{
		if (waitType == WaitType.Time)
		{
			return TimeManager.globalTime - m_time >= time;
		}
		if (waitType == WaitType.UntilCanMove)
		{
			return m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove;
		}
		if (waitType == WaitType.UntilCanCastSkill)
		{
			return m_entity.GetEntity<AliveEntity>().data.controlProperty.canSkill;
		}
		return false;
	}
}
