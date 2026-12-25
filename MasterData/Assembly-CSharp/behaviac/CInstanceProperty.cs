namespace behaviac;

public class CInstanceProperty<T> : CInstanceMember<T>
{
	private CProperty<T> _0024jb;

	public CInstanceProperty(string p1, IInstanceMember p2, CProperty<T> p3)
		: base(p1, p2)
	{
		_0024jb = p3;
	}

	public override T _0024Ozc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		if (_indexMember != null)
		{
			int p3 = ((CInstanceMember<int>)_indexMember)._0024Ozc(p1);
			return _0024jb._0024qzc(p2, p3);
		}
		return _0024jb._0024Pzc(p2);
	}

	public override void _0024jzc(Agent p1, T p2)
	{
		Agent p3 = Utils._0024eC(p1, _instance);
		if (_indexMember != null)
		{
			int p4 = ((CInstanceMember<int>)_indexMember)._0024Ozc(p1);
			_0024jb._0024pzc(p3, p2, p4);
		}
		else
		{
			_0024jb._0024Lzc(p3, p2);
		}
	}
}
