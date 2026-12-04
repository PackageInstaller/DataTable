using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class StoryActionSelectorAttribute : CustomSelectorAttribute
{
	public override List<(int, string)> GetIntValues()
	{
		Dictionary<int, StoryActionConfig> actionDict = StoryActionGlobal.actionDict;
		List<(int, string)> list = new List<(int, string)>();
		foreach (KeyValuePair<int, StoryActionConfig> item in actionDict)
		{
			list.Add((item.Key, item.Value.ToString()));
		}
		list.Sort(((int, string) x, (int, string) y) => x.Item1.CompareTo(y.Item1));
		return list;
	}
}
