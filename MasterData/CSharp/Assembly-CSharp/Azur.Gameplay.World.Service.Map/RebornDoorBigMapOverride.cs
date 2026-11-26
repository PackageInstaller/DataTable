using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public static class RebornDoorBigMapOverride
{
	public static bool TryGetCurrent(out int doorMapId, out int doorObjId)
	{
		doorMapId = 0;
		doorObjId = 0;
		int num = ((AzurWorld.Instance != null) ? AzurWorld.Instance.CurWorldId : 0);
		if (num <= 0)
		{
			return false;
		}
		IReadOnlyCollection<ActiveDoorScene> readOnlyCollection = StoreManager.GetStore<MapStore>()?.activeDoorScenes;
		if (readOnlyCollection == null)
		{
			return false;
		}
		foreach (ActiveDoorScene item in readOnlyCollection)
		{
			if (item.sceneId == (uint)num)
			{
				doorMapId = (int)item.doorMapId;
				doorObjId = (int)item.doorObjId;
				return doorMapId > 0 && doorObjId > 0;
			}
		}
		return false;
	}

	public static bool IsActive()
	{
		int doorMapId;
		int doorObjId;
		return TryGetCurrent(out doorMapId, out doorObjId);
	}

	public static bool TryGetOpenAreaId(out int areaId)
	{
		areaId = 0;
		if (!TryGetCurrent(out var doorMapId, out var _))
		{
			return false;
		}
		List<int> allAreaNoMainArea = TDWorldAreaTable.GetAllAreaNoMainArea(doorMapId);
		if (allAreaNoMainArea == null || allAreaNoMainArea.Count == 0)
		{
			return false;
		}
		areaId = allAreaNoMainArea.get_Item(0);
		return areaId > 0;
	}

	public static bool TryGetPlayerWorldPos(int mapSceneId, out Vector3 worldPos)
	{
		worldPos = Vector3.zero;
		if (!TryGetCurrent(out var doorMapId, out var doorObjId))
		{
			return false;
		}
		if (mapSceneId != doorMapId)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(doorObjId, doorMapId);
		if (data.id == 0)
		{
			return false;
		}
		worldPos = data.Position;
		return true;
	}
}
