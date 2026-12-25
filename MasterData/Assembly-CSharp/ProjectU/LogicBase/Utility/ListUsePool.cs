using System.Collections.Generic;

namespace ProjectU.LogicBase.Utility;

public class ListUsePool<T> : List<T>
{
	public ListPool<T> BelongPool;

	public ListUsePool(int p1)
		: base(p1)
	{
	}

	public void _0024if()
	{
		if (BelongPool != null)
		{
			BelongPool._0024kf(this);
		}
	}

	public void _0024If(ListPool<T> p1)
	{
		Clear();
		BelongPool = p1;
	}

	public void _0024jf()
	{
		Clear();
		BelongPool = null;
	}
}
