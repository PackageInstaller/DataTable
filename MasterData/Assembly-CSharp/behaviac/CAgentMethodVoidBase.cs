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

	public virtual IMethod _0024Hyc()
	{
		return null;
	}

	public virtual void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
	}

	public int _0024Myc(Agent _1)
	{
		return 0;
	}

	public void _0024nyc(Agent _1, IInstanceMember _1, int _1)
	{
	}

	public virtual void _0024Iyc(Agent _1)
	{
	}

	public IValue _0024AYc(Agent _1)
	{
		return null;
	}

	public object _0024Nyc(Agent _1)
	{
		return null;
	}

	public IValue _0024bYc(Agent _1, IInstanceMember _1)
	{
		return _0024AYc(_1);
	}

	public void _0024eB(Agent _1, IValue _1)
	{
	}

	public void _0024oyc(Agent _1, object _1)
	{
	}

	public void _0024pyc(Agent _1, IInstanceMember _1)
	{
	}

	public void _0024Oyc(Agent _1, IInstanceMember _1)
	{
	}

	public bool _0024Pyc(Agent _1, IInstanceMember _1, EOperatorType _1)
	{
		return false;
	}

	public void _0024qyc(Agent _1, IInstanceMember _1, IInstanceMember _1, EOperatorType _1)
	{
	}

	public virtual void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
	}
}
