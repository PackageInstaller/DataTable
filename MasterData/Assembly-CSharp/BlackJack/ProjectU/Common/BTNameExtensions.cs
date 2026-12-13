using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BTNameExtensions
{
	private static Dictionary<BtName, string> _0024bV = new Dictionary<BtName, string>();

	public static string _0024BYA(this BtName _1)
	{
		if (!_0024bV.ContainsKey(_1))
		{
			_0024bV.Add(_1, _1.ToString().Split('_')[1]);
		}
		return _0024bV.get_Item(_1);
	}

	public static BtName _0024cYA(string _1)
	{
		foreach (KeyValuePair<BtName, string> item in _0024bV)
		{
			if (item.Value == _1)
			{
				return item.Key;
			}
		}
		return BtName.BtName_Null;
	}
}
