using System;
using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

namespace Darkov.Runtime;

[Serializable]
public class DarkovMonsterSpawnResult
{
	public uint monsterId;

	public uint monsterCfgId;

	public uint spawnGroupId;

	public string spawnGroupName;

	public uint refreshWeight = 1u;

	public bool team;

	public List<uint> difficultyTags = new List<uint>();

	public List<uint> factionTags = new List<uint>();

	public List<uint> typeTags = new List<uint>();

	public List<uint> enemyGroupIds = new List<uint>();

	public uint spawnPointId;

	public Vector3 spawnPosition;

	public int rotationY;

	public bool fromFixedMonsterTemplate;

	public bool leader;

	public bool enablePatrolPath;

	public uint patrolPathId;

	public DarkovMonsterPatrolPathConfig.CAKKCKNAOND patrolMode = DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Loop;

	public DarkovMonsterPatrolRuntimeData patrol { get; set; }

	public override string ToString()
	{
		return string.Concat("MonsterId=", monsterId, ", MonsterCfgId=", monsterCfgId, ", SpawnGroup=", spawnGroupId, ", SpawnPoint=", spawnPointId, ", Pos=", spawnPosition, ", RotY=", rotationY, ", Leader=", leader.ToString(), ", PatrolPathId=", patrolPathId, ", PatrolMode=", patrolMode, ", ", (patrol != null) ? patrol.ToString() : "Patrol: None");
	}
}
