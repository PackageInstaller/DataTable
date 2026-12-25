using System.Runtime.CompilerServices;
using _0024a;

namespace behaviac;

public struct CStringID(string p1)
{
	private uint _0024oe = global::_0024a._0024a._0024tb(p1);

	public void _0024wc(string p1)
	{
		_0024oe = global::_0024a._0024a._0024tb(p1);
	}

	public uint _0024Wc()
	{
		return _0024oe;
	}

	public override bool Equals(object p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 is CStringID cStringID)
		{
			return _0024oe == cStringID._0024oe;
		}
		if (p1 is string)
		{
			CStringID cStringID2 = new CStringID((string)p1);
			return _0024oe == cStringID2._0024oe;
		}
		return false;
	}

	public bool _0024xc(CStringID p1)
	{
		if ((object)p1 == null)
		{
			return false;
		}
		return _0024oe == p1._0024oe;
	}

	public override int GetHashCode()
	{
		return (int)_0024oe;
	}

	[SpecialName]
	public static bool _0024Xc(CStringID p1, CStringID p2)
	{
		return p1._0024oe == p2._0024oe;
	}

	[SpecialName]
	public static bool _0024yc(CStringID p1, CStringID p2)
	{
		return p1._0024oe != p2._0024oe;
	}
}
