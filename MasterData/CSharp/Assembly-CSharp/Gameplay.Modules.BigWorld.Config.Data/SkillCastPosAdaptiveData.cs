using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Config.Data;

[Serializable]
public struct SkillCastPosAdaptiveData
{
	public int followedId;

	[InspectorName("最大距离")]
	public float maxDistance;

	[InspectorName("点位")]
	public List<Vector3> points;

	[InspectorName("未锁定时备用点位")]
	public List<Vector3> subPoints;
}
