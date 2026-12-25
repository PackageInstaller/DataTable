namespace behaviac;

public class CAgentMethodVoidBase : IMethod, IInstanceMember
{
	protected string _instance = "Self";

	public CAgentMethodVoidBase()
	{
	}

	public CAgentMethodVoidBase(CAgentMethodVoidBase p1)
	{
		_instance = p1._instance;
	}

	public virtual IMethod _0024Czc()
	{
		return null;
	}

	public virtual void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
	}

	public int _0024Hzc(Agent p1)
	{
		return 0;
	}

	public void _0024izc(Agent p1, IInstanceMember p2, int p3)
	{
	}

	public virtual void _0024Dzc(Agent p1)
	{
	}

	public IValue _0024Vzc(Agent p1)
	{
		return null;
	}

	public object _0024Izc(Agent p1)
	{
		return null;
	}

	public IValue _0024wzc(Agent p1, IInstanceMember p2)
	{
		return _0024Vzc(p1);
	}

	public void _0024eB(Agent p1, IValue p2)
	{
	}

	public void _0024jzc(Agent p1, object p2)
	{
	}

	public void _0024kzc(Agent p1, IInstanceMember p2)
	{
	}

	public void _0024Jzc(Agent p1, IInstanceMember p2)
	{
	}

	public bool _0024Kzc(Agent p1, IInstanceMember p2, EOperatorType p3)
	{
		return false;
	}

	public void _0024lzc(Agent p1, IInstanceMember p2, IInstanceMember p3, EOperatorType p4)
	{
	}

	public virtual void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
	}
}
