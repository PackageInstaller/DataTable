namespace behaviac;

public class CInstanceConst<T> : CInstanceMember<T>
{
	protected T _value;

	public CInstanceConst(string _1, string _1)
	{
		_value = (T)AgentMeta._0024OB(_1, _1);
	}

	public override T _0024Tyc(Agent _1)
	{
		return _value;
	}

	public override void _0024oyc(Agent _1, T _1)
	{
		_value = _1;
	}
}
