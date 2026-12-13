using System.Collections;

namespace behaviac;

public class CVariable<T> : IInstantiatedVariable
{
	private T _0024pb;

	private string _0024Pb;

	public string Name => _0024Pb;

	public CVariable(string _1, T _1)
	{
		Utils._0024qC(ref _0024pb, _1);
		_0024Pb = _1;
	}

	public CVariable(string _1, string _1)
	{
		ValueConverter<T>._0024Sc(_1, out _0024pb);
		_0024Pb = _1;
	}

	public T _0024cB(Agent _1)
	{
		return _0024pb;
	}

	public object _0024wyc(Agent _1)
	{
		return _0024pb;
	}

	public object _0024Wyc(Agent _1, int _1)
	{
		if (!(_0024pb is IList list))
		{
			return _0024pb;
		}
		return list.get_Item(_1);
	}

	public void _0024xyc(Agent _1, string _1)
	{
		ValueConverter<T>._0024Sc(_1, out _0024pb);
	}

	public void _0024CB(Agent _1, T _1)
	{
		_0024pb = _1;
	}

	public void _0024Xyc(Agent _1, object _1)
	{
		_0024CB(_1, (T)_1);
	}

	public void _0024yyc(Agent _1, object _1, int _1)
	{
	}

	public void _0024Yyc(Agent _1)
	{
	}

	public void _0024Zyc(Agent _1)
	{
	}

	public void _0024aYc(ISerializableNode _1)
	{
		CSerializationID cSerializationID = new CSerializationID("var");
		ISerializableNode serializableNode = _1._0024FYc(cSerializationID);
		CSerializationID cSerializationID2 = new CSerializationID("name");
		serializableNode._0024gYc(cSerializationID2, _0024Pb);
		CSerializationID cSerializationID3 = new CSerializationID("value");
		serializableNode._0024gYc(cSerializationID3, _0024pb);
	}

	public IInstantiatedVariable _0024zyc()
	{
		return new CVariable<T>(_0024Pb, _0024pb);
	}
}
