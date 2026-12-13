using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public class ListPool<T>
{
	private List<ListUsePool<T>> _0024hf = new List<ListUsePool<T>>();

	public ListUsePool<T> _0024jf(int _1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		for (int i = 0; i < _0024hf.Count; i++)
		{
			if (_0024hf.get_Item(i).Capacity >= _1)
			{
				ListUsePool<T> listUsePool = _0024hf.get_Item(i);
				_0024hf.RemoveAt(i);
				listUsePool._0024if(this);
				return listUsePool;
			}
		}
		int num = 0;
		for (int num2 = _1; num2 > 0; num2 >>= 1)
		{
			num++;
		}
		int num3 = 1 << num;
		if (num3 > 10000)
		{
			DebugUtility._0024pdb("ListPool New Warning:Too Big List");
		}
		ListUsePool<T> listUsePool2 = new ListUsePool<T>(num3);
		listUsePool2._0024if(this);
		return listUsePool2;
	}

	public void _0024Jf(ListUsePool<T> _1)
	{
		_0024hf.Add(_1);
		_1._0024If();
	}
}
