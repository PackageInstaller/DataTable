namespace behaviac;

public class CInstanceCustomizedProperty<T> : CInstanceMember<T>
{
	private uint _0024rb;

	public CInstanceCustomizedProperty(string p1, IInstanceMember p2, uint p3)
		: base(p1, p2)
	{
		_0024rb = p3;
	}

	public override T _0024Ozc(Agent p1)
	{
		if (p1 != null)
		{
			Agent agent = Utils._0024eC(p1, _instance);
			if (_indexMember != null)
			{
				int p2 = ((CInstanceMember<int>)_indexMember)._0024Ozc(p1);
				return agent.GetVariable<T>(_0024rb, p2);
			}
			return agent.GetVariable<T>(_0024rb);
		}
		return default;
	}

	public override void _0024jzc(Agent p1, T p2)
	{
		Agent agent = Utils._0024eC(p1, _instance);
		if (_indexMember != null)
		{
			int p3 = ((CInstanceMember<int>)_indexMember)._0024Ozc(p1);
			agent.SetVariable("", _0024rb, p2, p3);
		}
		else
		{
			agent.SetVariable("", _0024rb, p2);
		}
	}
}
