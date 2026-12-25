using System.Collections;

namespace behaviac;

public class CVariable<T> : IInstantiatedVariable
{
	private T _0024pb;

	private string _0024Pb;

	public string Name => _0024Pb;

	public CVariable(string p1, T p2)
	{
		Utils._0024qC(ref _0024pb, p2);
		_0024Pb = p1;
	}

	public CVariable(string p1, string p2)
	{
		ValueConverter<T>._0024Sc(p2, out _0024pb);
		_0024Pb = p1;
	}

	public T _0024cB(Agent p1)
	{
		return _0024pb;
	}

	public object _0024rzc(Agent p1)
	{
		return _0024pb;
	}

	public object _0024Rzc(Agent p1, int p2)
	{
		if (!(_0024pb is IList list))
		{
			return _0024pb;
		}
		return list.get_Item(p2);
	}

	public void _0024szc(Agent p1, string p2)
	{
		ValueConverter<T>._0024Sc(p2, out _0024pb);
	}

	public void _0024CB(Agent p1, T p2)
	{
		_0024pb = p2;
	}

	public void _0024Szc(Agent p1, object p2)
	{
		_0024CB(p1, (T)p2);
	}

	public void _0024tzc(Agent p1, object p2, int p3)
	{
	}

	public void _0024Tzc(Agent p1)
	{
	}

	public void _0024Uzc(Agent p1)
	{
	}

	public void _0024vzc(ISerializableNode p1)
	{
		CSerializationID p2 = new CSerializationID("var");
		ISerializableNode serializableNode = p1._0024AZc(p2);
		CSerializationID p3 = new CSerializationID("name");
		serializableNode._0024bZc(p3, _0024Pb);
		CSerializationID p4 = new CSerializationID("value");
		serializableNode._0024bZc(p4, _0024pb);
	}

	public IInstantiatedVariable _0024uzc()
	{
		return new CVariable<T>(_0024Pb, _0024pb);
	}
}
