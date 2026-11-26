using System;
using System.Collections.Generic;
using Lens.RenderPipeline.Profiling;
using Unity.Collections;
using UnityEngine;

namespace Lens.Simulate.Boid;

[Serializable]
public struct AnimState
{
	public int unitIndex;

	[Space]
	public Quaternion curRot;

	public Quaternion rotRandom;

	public float dist;

	[Space]
	public Vector3 curPos;

	public Vector3 curScale;

	public Vector3 followOffset;

	public float velocityVariation;

	public float followBehind;

	public Vector3 targetDebug;

	private int seed;

	public float noiseOffset;

	public int Seed
	{
		get
		{
			seed = (seed + 321) % int.MaxValue;
			return seed;
		}
		set
		{
			seed = value;
		}
	}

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

	public Vector3 RandomDir(int seed)
	{
		float x = RandomValue(seed + 123);
		float y = RandomValue(seed + 231);
		float z = RandomValue(seed + 312);
		return new Vector3(x, y, z);
	}

	private Vector3 GetSeparationVector(Vector3 tarPos, float neighborDist)
	{
		Vector3 vector = curPos - tarPos;
		float magnitude = vector.magnitude;
		float num = Mathf.Clamp01(1f - magnitude / neighborDist);
		return vector * (num / magnitude);
	}

	public void Update(int unitCount, SteerSetting steer, SplineStruct spline, NativeSlice<AnimState> states, int groupID, Quaternion rottest)
	{
		float time = steer.time;
		float deltaTime = steer.deltaTime;
		Vector3 vector = curPos;
		Quaternion quaternion = curRot;
		float num = dist;
		float num2 = Mathf.PerlinNoise(time, noiseOffset);
		float num3 = steer.velocity * (1f + (num2 * 2f - 1f) * velocityVariation);
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = RandomDir(Seed + unitIndex);
		Vector3 zero2 = Vector3.zero;
		Quaternion quaternion2 = Quaternion.identity;
		if (steer.followType == FollowType.FollowTarget)
		{
			zero2 = steer.pivortPos + rottest * followOffset - steer.pivortDir * followBehind;
		}
		else
		{
			float num4 = (num + num3 * deltaTime) % spline.pathLength;
			bool isInverse = false;
			if (steer.followType == FollowType.FollowPathInverse)
			{
				num4 = spline.pathLength - num4;
				isInverse = true;
			}
			float fadeByDis = spline.GetFadeByDis(num4);
			dist = num + num3 * deltaTime;
			quaternion2 = spline.GetRotation(fadeByDis, wordSpace: true, isInverse);
			zero2 = quaternion2 * followOffset + spline.GetPosition(fadeByDis);
		}
		targetDebug = zero2;
		Vector3 vector3 = zero2;
		int num5 = 0;
		List<AnimState> nearBy = PointOCTreeManager<AnimState>.Inst.GetNearBy(groupID, unitIndex);
		bool nearbyNonAlloc = PointOCTreeManager<AnimState>.Inst.GetTree(groupID).GetNearbyNonAlloc(curPos, steer.curNeighborDist, nearBy);
		using (new ProfilingScope("Check Loop"))
		{
			if (nearbyNonAlloc)
			{
				for (int i = 0; i < nearBy.Count; i++)
				{
					AnimState animState = nearBy.get_Item(i);
					if (animState.unitIndex != unitIndex)
					{
						zero += GetSeparationVector(animState.curPos, steer.curNeighborDist);
						vector2 += animState.curRot * Vector3.forward;
						vector3 += animState.curPos;
						num5++;
					}
				}
			}
		}
		float num6 = 1f / (float)(num5 + 1);
		vector2 *= num6;
		vector3 *= num6;
		if (Vector3.Distance(curPos, zero2) > steer.gobackDis)
		{
			vector3 -= vector;
		}
		else
		{
			vector3 = (vector3 - vector).normalized;
		}
		Vector3 vector4 = zero + vector2 + vector3;
		quaternion2 = ((steer.followType != FollowType.FollowTarget) ? Quaternion.Slerp(quaternion2, Quaternion.LookRotation(vector4.normalized, Vector3.up), 0.3f) : Quaternion.LookRotation(vector4.normalized, Vector3.up));
		if (quaternion2 != quaternion)
		{
			float t = Mathf.Exp((0f - steer.rotationCoeff) * deltaTime);
			curRot = Quaternion.Slerp(quaternion2, quaternion, t);
		}
		curPos = vector + curRot * Vector3.forward * (num3 * deltaTime);
	}
}
