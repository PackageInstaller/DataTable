using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class CfgQuestCache
{
	private static Dictionary<int, int> _questParentMap = new Dictionary<int, int>();

	public static void Init()
	{
		_questParentMap.Clear();
		foreach (CfgQuest data in TableCenter.quest.DataList)
		{
			if (data.ChildQuests.Count <= 0)
			{
				continue;
			}
			foreach (int childQuest in data.ChildQuests)
			{
				if (!_questParentMap.TryAdd(childQuest, data.Id))
				{
					LogGame.LogError($"Quest表配置错误，id={childQuest}对应多个主任务。");
				}
			}
		}
	}

	public static int GetParent(int cid)
	{
		if (_questParentMap.TryGetValue(cid, out var value))
		{
			return value;
		}
		return 0;
	}
}
