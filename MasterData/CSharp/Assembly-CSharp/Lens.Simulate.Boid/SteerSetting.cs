using System;
using UnityEngine;

namespace Lens.Simulate.Boid;

[Serializable]
public struct SteerSetting
{
	[Range(-20f, 20f)]
	public float velocity;

	[Range(0f, 0.9f)]
	public float velocityVariation;

	[Range(0.1f, 20f)]
	public float rotationCoeff;

	public Vector2 neighborDist;

	[Range(0.1f, 100f)]
	public float gobackDis;

	public float animationSpeedVariation;

	public FollowType followType;

	[Min(0f)]
	public float followBehind;

	[Range(1f, 5f)]
	public float followBehindDistribute;

	[NonSerialized]
	public Vector3 pivortPos;

	[NonSerialized]
	public Vector3 pivortDir;

	[NonSerialized]
	public float time;

	[NonSerialized]
	public float deltaTime;

	[NonSerialized]
	public float curNeighborDist;
}
