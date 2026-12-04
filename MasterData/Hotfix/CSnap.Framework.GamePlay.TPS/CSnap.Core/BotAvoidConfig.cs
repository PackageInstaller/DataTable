using System;
using UnityEngine;

namespace CSnap.Core;

[Serializable]
[CreateAssetMenu(menuName = "BotAvoidConfig")]
public class BotAvoidConfig : ScriptableObject
{
	[Header("是否开启互斥力")]
	public bool OpenRepulsion = true;

	[Header("互斥作用的最大距离")]
	public float repulsionDistance = 3f;

	[Header("互斥力强度")]
	public float repulsionForce = 8f;

	[Header("距离影响因子")]
	public float distanceInfluence = 0.5f;

	[Header("夹角影响因子")]
	public float angleInfluence = 0.5f;

	[Header("平滑因子")]
	[Range(0f, 1f)]
	public float smoothFactor = 0.4f;

	[Header("最大互斥力权重")]
	[Range(0f, 1f)]
	public float maxRepulsionWeight = 0.3f;
}
