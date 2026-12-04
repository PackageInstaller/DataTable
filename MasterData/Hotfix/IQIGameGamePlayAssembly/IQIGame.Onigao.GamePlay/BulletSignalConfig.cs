using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BulletSignalConfig
{
	[InspectorName("特效(随机多选一)")]
	[SerializeField]
	public List<string> effect = new List<string>();

	[InspectorName("发射骨骼点")]
	public int startDummy;

	[InspectorName("受击骨骼点")]
	public int endDummy;

	[InspectorName("速度(mm/s)")]
	public int speed = 1;

	[InspectorName("发射偏移")]
	public Vector3 startShifting;

	[InspectorName("命中偏移")]
	public Vector3 endShifting;

	[InspectorName("命中后延迟时间(ms)")]
	public int hitDelay;
}
