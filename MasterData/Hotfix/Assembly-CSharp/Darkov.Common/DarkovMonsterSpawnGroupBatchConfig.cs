using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovMonsterSpawnGroupBatchConfig
{
	public uint batchId;

	public string batchName;

	public List<uint> spawnGroupIds = new List<uint>();

	public int refreshCount = -1;

	public bool normalRefresh = true;
}
