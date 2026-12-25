namespace behaviac;

public class CInstanceConst<T> : CInstanceMember<T>
{
	protected T _value;

	public CInstanceConst(string p1, string p2)
	{
		_value = (T)AgentMeta._0024OB(p1, p2);
	}

	public override T _0024Ozc(Agent p1)
	{
		return _value;
	}

	public override void _0024jzc(Agent p1, T p2)
	{
		_value = p2;
	}
}
