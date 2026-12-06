namespace behaviac;

public abstract class ConditionBase : BehaviorNode
{
	public ConditionBase()
	{
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is ConditionBase))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}
}
