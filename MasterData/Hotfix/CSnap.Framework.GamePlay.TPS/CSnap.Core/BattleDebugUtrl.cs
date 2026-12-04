using System.Collections.Generic;

namespace CSnap.Core;

public static class BattleDebugUtrl
{
	public static List<int> DebugSamplePointSqrLen = new List<int>();

	public static HashSet<int> DebugHashSet = new HashSet<int>();

	public static void ClearDebugLogData()
	{
		DebugSamplePointSqrLen?.Clear();
		DebugHashSet?.Clear();
	}
}
