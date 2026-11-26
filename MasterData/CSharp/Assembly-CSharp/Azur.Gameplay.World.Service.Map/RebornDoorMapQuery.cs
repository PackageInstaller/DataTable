using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public static class RebornDoorMapQuery
{
	public static int ResolvePortalWorldMapId(int sceneId, uint doorObjId)
	{
		TDWorldmap data = TDWorldmapTable.GetData((int)doorObjId, sceneId);
		if (data.id != 0)
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 != null && data2.objectType == 601)
			{
				return (int)doorObjId;
			}
		}
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			return 0;
		}
		WorldMapObjCfgData worldMapObjCfgData = ((sceneId == AzurWorld.Instance.CurWorldId) ? mapService.GetDynamicData((int)doorObjId) : mapService.GetRemoteDynamicData(sceneId, (int)doorObjId));
		if (worldMapObjCfgData.spawnerId != 0)
		{
			TDWorldSpawner data3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMapObjCfgData.spawnerId);
			if (data3 != null && data3.objectType == 600 && worldMapObjCfgData.expandId > 0)
			{
				return worldMapObjCfgData.expandId;
			}
		}
		return 0;
	}

	public static void AppendActivePortalIds(int sceneId, HashSet<int> portalIds)
	{
		IReadOnlyCollection<ActiveDoorScene> readOnlyCollection = StoreManager.GetStore<MapStore>()?.activeDoorScenes;
		if (readOnlyCollection == null)
		{
			return;
		}
		foreach (ActiveDoorScene item in readOnlyCollection)
		{
			if (item.doorMapId == (uint)sceneId)
			{
				int num = ResolvePortalWorldMapId(sceneId, item.doorObjId);
				if (num > 0)
				{
					portalIds.Add(num);
				}
			}
		}
	}

	public static bool IsActivated(int sceneId, int portalWorldMapId)
	{
		IReadOnlyCollection<ActiveDoorScene> readOnlyCollection = StoreManager.GetStore<MapStore>()?.activeDoorScenes;
		if (readOnlyCollection == null)
		{
			return false;
		}
		foreach (ActiveDoorScene item in readOnlyCollection)
		{
			if (item.doorMapId == (uint)sceneId && (ResolvePortalWorldMapId(sceneId, item.doorObjId) == portalWorldMapId || item.doorObjId == (uint)portalWorldMapId))
			{
				return true;
			}
		}
		return false;
	}
}
