using System;
using System.Collections.Generic;
using GF2.BattleRecorder;
using LogEngine;

public static class OGBIFGLHNPG
{
	private static readonly Dictionary<Type, int> IPDMCNOKBHO = new Dictionary<Type, int>
	{
		{
			typeof(NBCOP),
			2
		},
		{
			typeof(EGBMAKFBMOC),
			3
		}
	};

	public static Type EHDNNEELLOF(int IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<Type, int> item in IPDMCNOKBHO)
		{
			if (item.Value == IHCHOJFOAAJ)
			{
				return item.Key;
			}
		}
		return null;
	}

	public static int KEBACILIAGK(Type PAPJDGEPNMB)
	{
		if (!IPDMCNOKBHO.TryGetValue(PAPJDGEPNMB, out var value))
		{
			LoggerHelper.Error("[Replay] 有未注册的序列化类型");
		}
		return value;
	}
}
