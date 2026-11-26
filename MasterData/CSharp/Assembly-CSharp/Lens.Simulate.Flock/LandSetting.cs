using System;
using UnityEngine;

namespace Lens.Simulate.Flock;

[Serializable]
public struct LandSetting
{
	public Vector3 posOffset;

	public float snapDis;

	[Space]
	public Vector2 timeRange;

	[Range(0f, 1f)]
	public float timeScale;

	[Space]
	public float rotateSpeed;

	public float moveSpeedMul;

	public float turnSpeedMul;

	[Space]
	public bool landRotate;

	public float landFreq;

	[SerializeField]
	public float landRotDis;

	[NonSerialized]
	public Bounds bounds;
}
