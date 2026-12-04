using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class TargetFilterUtils
{
	public static Dictionary<int, ITargetFilter> TargetFilterPrefab = new Dictionary<int, ITargetFilter>();

	public static void GetEntityWithFilterPrefab(World world, int filterId, TargetFilterContext targetFilterContext, List<Entity> resultList)
	{
		if (!TargetFilterPrefab.ContainsKey(filterId))
		{
			return;
		}
		resultList.Clear();
		List<Entity> list = TargetFilterPrefab[filterId].FilterTarget(world, targetFilterContext);
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTargetFilterConfig.DataMap.TryGetValue(filterId, out var value) && value.FilterDeadEntity == 0)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list[num] == null)
				{
					list.RemoveAt(num);
				}
				else if (list[num].HasTag(17))
				{
					list.RemoveAt(num);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			resultList.Add(list[i]);
		}
	}
}
