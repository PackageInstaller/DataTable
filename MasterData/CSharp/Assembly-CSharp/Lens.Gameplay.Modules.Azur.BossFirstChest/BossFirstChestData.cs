using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.Azur.BossFirstChest;

public class BossFirstChestData
{
	public uint chestId;

	public bool isReceived;

	public int spawnerId;

	public int bossWorldMapId;

	public int cityId;

	public void PopulateFromServer(uint chestId, bool state)
	{
		this.chestId = chestId;
		isReceived = state;
	}

	public void PopulateFromTable(TDBossFirstChestDrop config)
	{
		spawnerId = config.spawnerid;
		List<int> worldFilter = config.worldFilter;
		if (worldFilter == null || worldFilter.Count < 2)
		{
			MJLog.LogError("[BossFirstChest] worldFilter 配置不完整, chestId={0}", chestId, ELogModule.World);
			return;
		}
		cityId = worldFilter.get_Item(0);
		bossWorldMapId = worldFilter.get_Item(1);
	}

	public bool ShouldShow()
	{
		if (chestId != 0)
		{
			return !isReceived;
		}
		return false;
	}
}
