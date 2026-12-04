using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class LocalObstacleItemPreDataComponent : BaseComponent
{
	private Dictionary<uint, List<uint>> map_RoleEntity_OstacleItemData = new Dictionary<uint, List<uint>>();

	private int NotEntityObstacleItemIndex;

	public void RegistRoleObstacleMap(uint roleEntityId, uint ObstacleItemEntityId)
	{
		if (map_RoleEntity_OstacleItemData.TryGetValue(roleEntityId, out List<uint> value))
		{
			if (!value.Contains(ObstacleItemEntityId))
			{
				value.Add(ObstacleItemEntityId);
			}
		}
		else
		{
			map_RoleEntity_OstacleItemData.Add(roleEntityId, new List<uint> { ObstacleItemEntityId });
		}
	}

	public void RemoveRoleObstacleMap(uint roleEntityId, uint ObstacleItemEntityId)
	{
		if (map_RoleEntity_OstacleItemData.TryGetValue(roleEntityId, out List<uint> value) && value.Contains(ObstacleItemEntityId))
		{
			value.Remove(ObstacleItemEntityId);
		}
	}

	public override void OnReset()
	{
		map_RoleEntity_OstacleItemData.Clear();
	}
}
