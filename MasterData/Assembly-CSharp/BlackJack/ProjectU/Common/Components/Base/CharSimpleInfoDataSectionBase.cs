using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharSimpleInfoDataSectionBase : DataSectionBase
{
	private readonly Dictionary<int, bool> _0024Rqb = new Dictionary<int, bool>();

	public void _0024xQc(int _1)
	{
		_0024Rqb.set_Item(_1, true);
	}

	public bool _0024XQc(int _1)
	{
		if (_0024Rqb.ContainsKey(_1))
		{
			return _0024Rqb.get_Item(_1);
		}
		return false;
	}

	public void _0024yQc(int _1)
	{
		if (_0024Rqb.ContainsKey(_1))
		{
			_0024Rqb.set_Item(_1, false);
		}
	}
}
