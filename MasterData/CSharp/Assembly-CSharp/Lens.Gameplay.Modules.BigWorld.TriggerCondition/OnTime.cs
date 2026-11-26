namespace Lens.Gameplay.Modules.BigWorld.TriggerCondition;

public class OnTime : BaseTriggerCondition
{
	private MyFloat m_time;

	public override bool Validate()
	{
		return TimeManager.globalTime >= m_time;
	}

	public override void Parse(TriggerConditionParams triggerConditionParams)
	{
		m_time = triggerConditionParams.customFloat.get_Item(0);
	}

	public override void OnReset()
	{
	}
}
