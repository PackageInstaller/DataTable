using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovPlayerSpawnConfig
{
	public List<DarkovPlayerSpawnPointConfig> spawnPoints = new List<DarkovPlayerSpawnPointConfig>();
}
