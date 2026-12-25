using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BTNameExtensions
{
	private static Dictionary<BtName, string> _0024MV = new Dictionary<BtName, string>();

	public static string _0024VYA(this BtName p1)
	{
		if (!_0024MV.ContainsKey(p1))
		{
			_0024MV.Add(p1, p1.ToString().Split('_')[1]);
		}
		return _0024MV.get_Item(p1);
	}

	public static BtName _0024wYA(string p1)
	{
		foreach (KeyValuePair<BtName, string> item in _0024MV)
		{
			if (item.Value == p1)
			{
				return item.Key;
			}
		}
		return BtName.BtName_Null;
	}
}
