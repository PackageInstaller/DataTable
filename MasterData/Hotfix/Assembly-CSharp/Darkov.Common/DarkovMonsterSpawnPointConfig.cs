using System;
using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovMonsterSpawnPointConfig
{
	[HideInInspector]
	public string syncOriginId;

	public uint spawnPointId;

	public Vector3 position;

	public int rotationY;

	public uint monsterTemplateId;

	public List<uint> enemyGroupIds = new List<uint>();

	public uint spawnProbability = 100u;

	public bool leader;

	public int level = -1;

	public bool enablePatrolPath;

	public uint patrolPathId;

	public DarkovMonsterPatrolPathConfig.CAKKCKNAOND patrolMode = DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Loop;

	public uint wanderRadius;
}
