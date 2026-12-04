using System;
using System.Collections.Generic;

namespace CSnap.Client;

public static class NetMsgLock
{
	private static Dictionary<int, int[]> MSG_LOCK_DIC = new Dictionary<int, int[]>
	{
		{
			1002,
			new int[1] { 1003 }
		},
		{
			1009,
			new int[1] { 1003 }
		},
		{
			1012,
			new int[1] { 1013 }
		},
		{
			1200,
			new int[1] { 1201 }
		},
		{
			1207,
			new int[1] { 1208 }
		},
		{
			2700,
			new int[1] { 2701 }
		},
		{
			2722,
			new int[1] { 2723 }
		},
		{
			2702,
			new int[1] { 2703 }
		},
		{
			2704,
			new int[1] { 2705 }
		},
		{
			2706,
			new int[1] { 2707 }
		},
		{
			2711,
			new int[1] { 2712 }
		},
		{
			2713,
			new int[1] { 2714 }
		},
		{
			2718,
			new int[1] { 2719 }
		},
		{
			2720,
			new int[1] { 2721 }
		},
		{
			2715,
			new int[1] { 2716 }
		},
		{
			3212,
			new int[1] { 3213 }
		},
		{
			3206,
			new int[1] { 3207 }
		},
		{
			3220,
			new int[1] { 3221 }
		},
		{
			3202,
			new int[1] { 3203 }
		},
		{
			2724,
			new int[1] { 2725 }
		},
		{
			2821,
			new int[2] { 2822, 2823 }
		},
		{
			2824,
			new int[1] { 2825 }
		},
		{
			2826,
			new int[1] { 2827 }
		},
		{
			2502,
			new int[1] { 2503 }
		},
		{
			1113,
			new int[1] { 1114 }
		},
		{
			1204,
			new int[1] { 1205 }
		},
		{
			2202,
			new int[1] { 2203 }
		},
		{
			2504,
			new int[1] { 2505 }
		},
		{
			2102,
			new int[1] { 2103 }
		},
		{
			2100,
			new int[1] { 2101 }
		},
		{
			2107,
			new int[1] { 2107 }
		},
		{
			2353,
			new int[1] { 2354 }
		},
		{
			2357,
			new int[1] { 2358 }
		},
		{
			2361,
			new int[1] { 2362 }
		},
		{
			2368,
			new int[1] { 2369 }
		},
		{
			2359,
			new int[1] { 2360 }
		},
		{
			2366,
			new int[1] { 2367 }
		},
		{
			2932,
			new int[1] { 2931 }
		},
		{
			2904,
			new int[1] { 2905 }
		},
		{
			2906,
			new int[1] { 2907 }
		},
		{
			2902,
			new int[1] { 2903 }
		},
		{
			2900,
			new int[1] { 2901 }
		},
		{
			2953,
			new int[1] { 2954 }
		},
		{
			2957,
			new int[1] { 2958 }
		},
		{
			2956,
			new int[1] { 2960 }
		},
		{
			2727,
			new int[1] { 2728 }
		},
		{
			3000,
			new int[1] { 3001 }
		},
		{
			3011,
			new int[1] { 3012 }
		},
		{
			4002,
			new int[1] { 4003 }
		},
		{
			4004,
			new int[1] { 4005 }
		},
		{
			4006,
			new int[1] { 4007 }
		},
		{
			1213,
			new int[1] { 1214 }
		},
		{
			2739,
			new int[1] { 2740 }
		},
		{
			2741,
			new int[1] { 2742 }
		},
		{
			2743,
			new int[1] { 2744 }
		},
		{
			4150,
			new int[1] { 4151 }
		},
		{
			4051,
			new int[1] { 4052 }
		},
		{
			4055,
			new int[1] { 4056 }
		},
		{
			4057,
			new int[1] { 4058 }
		},
		{
			2208,
			new int[1] { 2209 }
		},
		{
			2210,
			new int[1] { 2211 }
		},
		{
			3020,
			new int[1] { 3021 }
		},
		{
			3022,
			new int[1] { 3023 }
		},
		{
			4059,
			new int[1] { 4060 }
		},
		{
			2214,
			new int[1] { 2215 }
		}
	};

	public static bool IsContainsServerKey(int id)
	{
		return MSG_LOCK_DIC.ContainsKey(id);
	}

	public static bool IsMatchServerKey(int key, int value)
	{
		if (MSG_LOCK_DIC.TryGetValue(key, out var value2))
		{
			return Array.IndexOf(value2, value) != -1;
		}
		return false;
	}

	public static int[] GetServerMsg(int id)
	{
		if (MSG_LOCK_DIC.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
