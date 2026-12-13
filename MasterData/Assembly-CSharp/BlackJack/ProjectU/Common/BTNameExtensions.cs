using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BTNameExtensions
{
	private static Dictionary<BtName, string> _0024Xv = new Dictionary<BtName, string>();

	public static string _0024aYA(this BtName _1)
	{
		if (!_0024Xv.ContainsKey(_1))
		{
			_0024Xv.Add(_1, _1.ToString().Split('_')[1]);
		}
		return _0024Xv.get_Item(_1);
	}

	public static BtName _0024AYA(string _1)
	{
		foreach (KeyValuePair<BtName, string> item in _0024Xv)
		{
			if (item.Value == _1)
			{
				return item.Key;
			}
		}
		return BtName.BtName_Null;
	}
}
