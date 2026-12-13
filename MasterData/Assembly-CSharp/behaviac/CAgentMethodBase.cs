namespace behaviac;

public class CAgentMethodBase<T> : CInstanceMember<T>, IMethod, IInstanceMember, IMethodEvaluate<T>
{
	protected CAgentMethodBase()
	{
	}

	protected CAgentMethodBase(CAgentMethodBase<T> _1)
	{
	}

	public virtual IMethod _0024LTc()
	{
		return null;
	}

	public virtual void _0024mTc(string _1, string[] _1)
	{
	}

	public override void _0024MTc(Agent _1)
	{
	}

	public override T _0024XTc(Agent _1)
	{
		if (_1 != null)
		{
			return _0024nTc(_1);
		}
		return default;
	}

	public virtual IValue _0024Euc(Agent _1)
	{
		if (_1 != null)
		{
			return new TValue<T>(_0024nTc(_1));
		}
		return new TValue<T>(default(T));
	}

	public virtual IValue _0024fuc(Agent _1, IInstanceMember _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_1._0024MTc(agent);
		return _0024Euc(_1);
	}

	public virtual void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
	}

	public virtual T _0024nTc(Agent _1)
	{
		return default;
	}
}
