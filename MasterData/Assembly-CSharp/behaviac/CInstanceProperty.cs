namespace behaviac;

public class CInstanceProperty<T> : CInstanceMember<T>
{
	private CProperty<T> _0024jb;

	public CInstanceProperty(string _1, IInstanceMember _1, CProperty<T> _1)
		: base(_1, _1)
	{
		_0024jb = _1;
	}

	public override T _0024XTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		if (_indexMember != null)
		{
			int num = ((CInstanceMember<int>)_indexMember)._0024XTc(_1);
			return _0024jb._0024zTc(agent, num);
		}
		return _0024jb._0024YTc(agent);
	}

	public override void _0024sTc(Agent _1, T _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		if (_indexMember != null)
		{
			int num = ((CInstanceMember<int>)_indexMember)._0024XTc(_1);
			_0024jb._0024yTc(agent, _1, num);
		}
		else
		{
			_0024jb._0024UTc(agent, _1);
		}
	}
}
