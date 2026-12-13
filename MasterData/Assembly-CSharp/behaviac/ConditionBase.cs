namespace behaviac;

public abstract class ConditionBase : BehaviorNode
{
	public ConditionBase()
	{
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is ConditionBase))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}
}
