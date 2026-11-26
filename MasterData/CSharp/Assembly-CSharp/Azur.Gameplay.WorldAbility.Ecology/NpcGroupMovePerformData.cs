using System;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

[Serializable]
public struct NpcGroupMovePerformData
{
	[Tooltip("WorldPathNode表中第几个")]
	public int pathNodeIndex;

	[Tooltip("对于奇波NPC是TriggerName\n对于Npc是WorldAnimName(参考STP配置)")]
	public string stringParam;

	public float duration;
}
