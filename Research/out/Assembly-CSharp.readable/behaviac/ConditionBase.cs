namespace behaviac;

public abstract class ConditionBase : BehaviorNode
{
	public ConditionBase()
	{
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is ConditionBase))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}
}
