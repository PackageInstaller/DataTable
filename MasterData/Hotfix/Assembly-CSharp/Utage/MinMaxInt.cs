using System;
using UnityEngine;

namespace Utage;

[Serializable]
public class MinMaxInt : MinMax<int>
{
	public int RandomRange()
	{
		return UnityEngine.Random.Range(Min, Max + 1);
	}

	public int Clamp(int value)
	{
		return Mathf.Clamp(value, Min, Max);
	}

	public bool IsInnner(int v)
	{
		if (v >= Min)
		{
			return v <= Max;
		}
		return false;
	}

	public bool IsOver(int v)
	{
		if (v >= Min)
		{
			return v > Max;
		}
		return true;
	}
}
