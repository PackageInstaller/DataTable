using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharSimpleInfoDataSectionBase : DataSectionBase
{
	private readonly Dictionary<int, bool> _0024otb = new Dictionary<int, bool>();

	public void _0024svc(int _1)
	{
		_0024otb.set_Item(_1, true);
	}

	public bool _0024Svc(int _1)
	{
		if (_0024otb.ContainsKey(_1))
		{
			return _0024otb.get_Item(_1);
		}
		return false;
	}

	public void _0024tvc(int _1)
	{
		if (_0024otb.ContainsKey(_1))
		{
			_0024otb.set_Item(_1, false);
		}
	}
}
