using System;
using System.Collections.Generic;
using Darkov.Common;

public class AEBAIPLMMAG
{
	public DarkovPlayerSpawnPointConfig GGPGAKEJOPG(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		if (PKPGCBOJMMO == null)
		{
			throw new ArgumentNullException("levelConfig");
		}
		if (PKPGCBOJMMO.playerSpawn == null || PKPGCBOJMMO.playerSpawn.spawnPoints == null || PKPGCBOJMMO.playerSpawn.spawnPoints.Count == 0)
		{
			throw new Exception("[DarkovSpawn] Level " + PKPGCBOJMMO.name + " has no spawn configuration");
		}
		List<DarkovPlayerSpawnPointConfig> list = DIEIJPEHGKH(PKPGCBOJMMO);
		if (list.Count == 0)
		{
			throw new Exception("[DarkovSpawn] No valid spawn point in level " + PKPGCBOJMMO.name);
		}
		return list.get_Item(0);
	}

	public AEBAIPLMMAG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private List<DarkovPlayerSpawnPointConfig> DIEIJPEHGKH(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		List<DarkovPlayerSpawnPointConfig> list = new List<DarkovPlayerSpawnPointConfig>();
		foreach (DarkovPlayerSpawnPointConfig spawnPoint in PKPGCBOJMMO.playerSpawn.spawnPoints)
		{
			if (spawnPoint != null)
			{
				list.Add(spawnPoint);
			}
		}
		return list;
	}
}
