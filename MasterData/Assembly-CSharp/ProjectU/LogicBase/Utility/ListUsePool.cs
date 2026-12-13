using System.Collections.Generic;

namespace ProjectU.LogicBase.Utility;

public class ListUsePool<T> : List<T>
{
	public ListPool<T> BelongPool;

	public ListUsePool(int _1)
		: base(_1)
	{
	}

	public void _0024Hf()
	{
		if (BelongPool != null)
		{
			BelongPool._0024Jf(this);
		}
	}

	public void _0024if(ListPool<T> _1)
	{
		Clear();
		BelongPool = _1;
	}

	public void _0024If()
	{
		Clear();
		BelongPool = null;
	}
}
