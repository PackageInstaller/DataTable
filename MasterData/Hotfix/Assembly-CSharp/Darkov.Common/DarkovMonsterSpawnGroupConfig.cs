using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovMonsterSpawnGroupConfig
{
	public uint spawnGroupId;

	public string groupName;

	public uint refreshWeight = 1u;

	public bool team;

	public uint levelTag = 1u;

	public bool enableSpawnCountRange;

	public int spawnCountMin;

	public int spawnCountMax;

	public List<DarkovMonsterSpawnPointConfig> spawnPoints = new List<DarkovMonsterSpawnPointConfig>();

	public List<uint> difficultyTags = new List<uint>();

	public List<uint> factionTags = new List<uint>();

	public List<uint> typeTags = new List<uint>();

	public List<uint> enemyGroupIds = new List<uint>();

	public bool PCGNKJFCJMK()
	{
		if (enableSpawnCountRange)
		{
			if (spawnCountMin >= 0)
			{
				return spawnCountMax >= spawnCountMin;
			}
			return false;
		}
		return true;
	}
}
