using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharSimpleInfoDataSectionBase : DataSectionBase
{
	private readonly Dictionary<int, bool> _0024KTb = new Dictionary<int, bool>();

	public void _0024nwc(int p1)
	{
		_0024KTb.set_Item(p1, true);
	}

	public bool _0024Nwc(int p1)
	{
		if (_0024KTb.ContainsKey(p1))
		{
			return _0024KTb.get_Item(p1);
		}
		return false;
	}

	public void _0024owc(int p1)
	{
		if (_0024KTb.ContainsKey(p1))
		{
			_0024KTb.set_Item(p1, false);
		}
	}
}
