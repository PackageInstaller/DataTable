using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public static class MapDebug
{
	public static Vector3 FindNearestSpecialQibo(Vector3 referPos)
	{
		float num = float.MaxValue;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		Vector3 result = Vector3.zero;
		List<int> objectsIdByType = AzurWorld.service.map.m_Local.GetObjectsIdByType(EWorldObjectType.FixedEnemies);
		List<int> objectsIdByType2 = AzurWorld.service.map.m_Local.GetObjectsIdByType(EWorldObjectType.AffixBoss);
		List<int> objectsIdByType3 = AzurWorld.service.map.m_Local.GetObjectsIdByType(EWorldObjectType.RandomEnemies);
		objectsIdByType.AddRange(objectsIdByType2);
		objectsIdByType.AddRange(objectsIdByType3);
		foreach (int item in objectsIdByType)
		{
			EnemyGroupSync syncData = AzurWorld.service.map.GetServerData(item).GetSyncData<EnemyGroupSync>();
			TDWorldmap data = TDWorldmapTable.GetData(item, curWorldId);
			if (syncData.HaveSpecial && syncData.VisibleEnemies.Contains(syncData.SpecialIndex))
			{
				float num2 = Vector3.Distance(data.Position, referPos);
				if (num2 < num)
				{
					num = num2;
					result = data.Position;
				}
			}
		}
		return result;
	}
}
