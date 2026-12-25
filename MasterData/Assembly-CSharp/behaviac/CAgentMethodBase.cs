namespace behaviac;

public class CAgentMethodBase<T> : CInstanceMember<T>, IMethod, IInstanceMember, IMethodEvaluate<T>
{
	protected CAgentMethodBase()
	{
	}

	protected CAgentMethodBase(CAgentMethodBase<T> p1)
	{
	}

	public virtual IMethod _0024Czc()
	{
		return null;
	}

	public virtual void _0024dzc(string p1, string[] p2)
	{
	}

	public override void _0024Dzc(Agent p1)
	{
	}

	public override T _0024Ozc(Agent p1)
	{
		if (p1 != null)
		{
			return _0024ezc(p1);
		}
		return default;
	}

	public virtual IValue _0024Vzc(Agent p1)
	{
		if (p1 != null)
		{
			return new TValue<T>(_0024ezc(p1));
		}
		return new TValue<T>(default(T));
	}

	public virtual IValue _0024wzc(Agent p1, IInstanceMember p2)
	{
		Agent p3 = Utils._0024eC(p1, _instance);
		p2._0024Dzc(p3);
		return _0024Vzc(p1);
	}

	public virtual void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
	}

	public virtual T _0024ezc(Agent p1)
	{
		return default;
	}
}
