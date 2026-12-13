namespace behaviac;

public class CInstanceCustomizedProperty<T> : CInstanceMember<T>
{
	private uint _0024rb;

	public CInstanceCustomizedProperty(string _1, IInstanceMember _1, uint _1)
		: base(_1, _1)
	{
		_0024rb = _1;
	}

	public override T _0024XTc(Agent _1)
	{
		if (_1 != null)
		{
			Agent agent = Utils._0024eC(_1, _instance);
			if (_indexMember != null)
			{
				int num = ((CInstanceMember<int>)_indexMember)._0024XTc(_1);
				return agent.GetVariable<T>(_0024rb, num);
			}
			return agent.GetVariable<T>(_0024rb);
		}
		return default;
	}

	public override void _0024sTc(Agent _1, T _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		if (_indexMember != null)
		{
			int num = ((CInstanceMember<int>)_indexMember)._0024XTc(_1);
			agent.SetVariable("", _0024rb, _1, num);
		}
		else
		{
			agent.SetVariable("", _0024rb, _1);
		}
	}
}
