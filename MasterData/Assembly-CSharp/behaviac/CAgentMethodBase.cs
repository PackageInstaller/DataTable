namespace behaviac;

public class CAgentMethodBase<T> : CInstanceMember<T>, IMethod, IInstanceMember, IMethodEvaluate<T>
{
	protected CAgentMethodBase()
	{
	}

	protected CAgentMethodBase(CAgentMethodBase<T> _1)
	{
	}

	public virtual IMethod _0024Hyc()
	{
		return null;
	}

	public virtual void _0024iyc(string _1, string[] _1)
	{
	}

	public override void _0024Iyc(Agent _1)
	{
	}

	public override T _0024Tyc(Agent _1)
	{
		if (_1 != null)
		{
			return _0024jyc(_1);
		}
		return default;
	}

	public virtual IValue _0024AYc(Agent _1)
	{
		if (_1 != null)
		{
			return new TValue<T>(_0024jyc(_1));
		}
		return new TValue<T>(default(T));
	}

	public virtual IValue _0024bYc(Agent _1, IInstanceMember _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_1._0024Iyc(agent);
		return _0024AYc(_1);
	}

	public virtual void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
	}

	public virtual T _0024jyc(Agent _1)
	{
		return default;
	}
}
