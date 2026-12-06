using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovMonsterSpawnConfig
{
	public List<DarkovMonsterSpawnGroupBatchConfig> spawnGroupBatches = new List<DarkovMonsterSpawnGroupBatchConfig>();

	public List<DarkovMonsterSpawnGroupConfig> spawnGroups = new List<DarkovMonsterSpawnGroupConfig>();

	public List<DarkovMonsterPatrolPathConfig> patrolPaths = new List<DarkovMonsterPatrolPathConfig>();
}
