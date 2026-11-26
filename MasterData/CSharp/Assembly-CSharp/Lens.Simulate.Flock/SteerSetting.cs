using System;
using UnityEngine;

namespace Lens.Simulate.Flock;

[Serializable]
public struct SteerSetting
{
	public Vector2 speedRange;

	public Vector2 dampRange;

	public Vector2 animSpeedRange;

	public float wayPointDis;

	[Space]
	public bool soarLand;

	public float soarMaxTime;

	public float soarFreq;

	[Space]
	public float diveFreq;

	public float diveDepth;

	[Space]
	public bool flatFly;

	public bool flatSoar;

	public bool birdAvoid;

	[Space]
	public bool randomAfterReach;

	[NonSerialized]
	public float DeltaTime;

	[NonSerialized]
	public Vector3 originSize;

	[NonSerialized]
	public Vector3 originPos;

	[NonSerialized]
	public Vector3 areaSize;

	[NonSerialized]
	public Vector3 areaPos;

	private uint wang_hash(uint seed)
	{
		seed = seed ^ 0x3D ^ (seed >> 16);
		seed *= 9;
		seed ^= seed >> 4;
		seed *= 668265261;
		seed ^= seed >> 15;
		return seed;
	}

	public float RandomValue(int seed)
	{
		return (float)wang_hash((uint)seed) / 4.2949673E+09f;
	}

	public float RandomRange(float a, float b, int seed)
	{
		return Mathf.Lerp(a, b, RandomValue(seed));
	}
}
