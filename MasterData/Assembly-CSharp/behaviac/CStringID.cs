using System.Runtime.CompilerServices;
using _0024a;

namespace behaviac;

public struct CStringID(string _1)
{
	private uint _0024oe = global::_0024a._0024a._0024tb(_1);

	public void _0024wc(string _1)
	{
		_0024oe = global::_0024a._0024a._0024tb(_1);
	}

	public uint _0024Wc()
	{
		return _0024oe;
	}

	public override bool Equals(object _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 is CStringID cStringID)
		{
			return _0024oe == cStringID._0024oe;
		}
		if (_1 is string)
		{
			CStringID cStringID2 = new CStringID((string)_1);
			return _0024oe == cStringID2._0024oe;
		}
		return false;
	}

	public bool _0024xc(CStringID _1)
	{
		if ((object)_1 == null)
		{
			return false;
		}
		return _0024oe == _1._0024oe;
	}

	public override int GetHashCode()
	{
		return (int)_0024oe;
	}

	[SpecialName]
	public static bool _0024Xc(CStringID _1, CStringID _1)
	{
		return _1._0024oe == _1._0024oe;
	}

	[SpecialName]
	public static bool _0024yc(CStringID _1, CStringID _1)
	{
		return _1._0024oe != _1._0024oe;
	}
}
