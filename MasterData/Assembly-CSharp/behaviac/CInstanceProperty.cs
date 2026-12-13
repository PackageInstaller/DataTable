namespace behaviac;

public class CInstanceProperty<T> : CInstanceMember<T>
{
	private CProperty<T> _0024jb;

	public CInstanceProperty(string _1, IInstanceMember _1, CProperty<T> _1)
		: base(_1, _1)
	{
		_0024jb = _1;
	}

	public override T _0024Tyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		if (_indexMember != null)
		{
			int num = ((CInstanceMember<int>)_indexMember)._0024Tyc(_1);
			return _0024jb._0024vyc(agent, num);
		}
		return _0024jb._0024Uyc(agent);
	}

	public override void _0024oyc(Agent _1, T _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		if (_indexMember != null)
		{
			int num = ((CInstanceMember<int>)_indexMember)._0024Tyc(_1);
			_0024jb._0024uyc(agent, _1, num);
		}
		else
		{
			_0024jb._0024Qyc(agent, _1);
		}
	}
}
