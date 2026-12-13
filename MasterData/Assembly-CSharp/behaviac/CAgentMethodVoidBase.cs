namespace behaviac;

public class CAgentMethodVoidBase : IMethod, IInstanceMember
{
	protected string _instance = "Self";

	public CAgentMethodVoidBase()
	{
	}

	public CAgentMethodVoidBase(CAgentMethodVoidBase _1)
	{
		_instance = _1._instance;
	}

	public virtual IMethod _0024LTc()
	{
		return null;
	}

	public virtual void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
	}

	public int _0024QTc(Agent _1)
	{
		return 0;
	}

	public void _0024rTc(Agent _1, IInstanceMember _1, int _1)
	{
	}

	public virtual void _0024MTc(Agent _1)
	{
	}

	public IValue _0024Euc(Agent _1)
	{
		return null;
	}

	public object _0024RTc(Agent _1)
	{
		return null;
	}

	public IValue _0024fuc(Agent _1, IInstanceMember _1)
	{
		return _0024Euc(_1);
	}

	public void _0024eB(Agent _1, IValue _1)
	{
	}

	public void _0024sTc(Agent _1, object _1)
	{
	}

	public void _0024tTc(Agent _1, IInstanceMember _1)
	{
	}

	public void _0024STc(Agent _1, IInstanceMember _1)
	{
	}

	public bool _0024TTc(Agent _1, IInstanceMember _1, EOperatorType _1)
	{
		return false;
	}

	public void _0024uTc(Agent _1, IInstanceMember _1, IInstanceMember _1, EOperatorType _1)
	{
	}

	public virtual void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
	}
}
