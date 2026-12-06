using System;
using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

namespace Darkov.Runtime;

[Serializable]
public class DarkovMonsterPatrolRuntimeData
{
	public bool enablePatrol;

	public uint patrolPathId;

	public DarkovMonsterPatrolPathConfig.CAKKCKNAOND patrolMode = DarkovMonsterPatrolPathConfig.CAKKCKNAOND.Loop;

	public List<Vector3> wayPoints = new List<Vector3>();

	public override string ToString()
	{
		if (!enablePatrol)
		{
			return "Patrol: Disabled";
		}
		return string.Concat("PatrolPathId=", patrolPathId, ", Mode=", patrolMode, ", WayPoints=", wayPoints.Count);
	}
}
