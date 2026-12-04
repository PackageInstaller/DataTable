using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterSpawnGroupData
{
	[Header("阶段 怪物出生点，通过交互物触发阶段，阶段里的出生点被激活")]
	public List<SpawnPoint> SpawnPointList = new List<SpawnPoint>();

	[Header("阶段 怪物随机权重")]
	public List<uint> SpawnWeight = new List<uint>();

	[Header("阶段 怪物数量上限")]
	public uint StageSpawnLimit;
}
