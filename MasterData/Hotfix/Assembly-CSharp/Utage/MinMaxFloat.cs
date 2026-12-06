using System;
using UnityEngine;

namespace Utage;

[Serializable]
public class MinMaxFloat : MinMax<float>
{
	public float RandomRange()
	{
		return UnityEngine.Random.Range(Min, Max);
	}

	public float Clamp(float value)
	{
		return Mathf.Clamp(value, Min, Max);
	}

	public bool IsInnner(float v)
	{
		if (v >= Min)
		{
			return v <= Max;
		}
		return false;
	}

	public bool IsOver(float v)
	{
		if (!(v < Min))
		{
			return v > Max;
		}
		return true;
	}
}
