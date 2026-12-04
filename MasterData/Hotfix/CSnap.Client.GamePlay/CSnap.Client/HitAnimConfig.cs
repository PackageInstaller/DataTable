using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class HitAnimConfig
{
	[Header("轻受击阈值(绝对值)")]
	public float lightHitThreshold = 10f;

	[Header("轻受击最短播放时长")]
	public float lightHitCoolDown = 0.5f;

	[Header("重受击阈值(受伤/总血量的百分比)")]
	public float heavyHitThresholdPercent = 0.4f;
}
