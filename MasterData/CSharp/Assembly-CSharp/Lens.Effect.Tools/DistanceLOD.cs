using System;
using UnityEngine;

namespace Lens.Effect.Tools;

[Serializable]
public class DistanceLOD
{
	public float distance;

	[HideInInspector]
	public float maxDistance;

	[HideInInspector]
	public float rate;

	public DistanceLOD(float dis, float disMax)
	{
		UpdateAll(dis, disMax);
	}

	public void UpdateDistance(float dis)
	{
		distance = dis;
		rate = distance / maxDistance;
	}

	public void UpdateMaxDistance(float disMax)
	{
		maxDistance = disMax;
		rate = distance / maxDistance;
	}

	public void UpdateRate(float rate)
	{
		this.rate = rate;
		distance = rate * maxDistance;
	}

	public void UpdateAll(float dis, float disMax)
	{
		distance = dis;
		maxDistance = disMax;
		rate = distance / maxDistance;
	}
}
