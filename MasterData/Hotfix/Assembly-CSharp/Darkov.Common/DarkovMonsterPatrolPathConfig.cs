using System;
using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovMonsterPatrolPathConfig
{
	public enum CAKKCKNAOND
	{
		Once,
		PingPong,
		Loop,
		Wander
	}

	public uint patrolPathId;

	public CAKKCKNAOND patrolMode = CAKKCKNAOND.Loop;

	public List<Vector3> wayPoints = new List<Vector3>();
}
