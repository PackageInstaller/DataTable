using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public static class RandomEvtHelper
{
	public static void LogDict<T>(Dictionary<string, T> dict)
	{
		if (dict == null)
		{
			return;
		}
		foreach (KeyValuePair<string, T> item in dict)
		{
			RandomEventLog.Print($"key is [{item.Key}] value is [{item.Value}]");
		}
	}
}
