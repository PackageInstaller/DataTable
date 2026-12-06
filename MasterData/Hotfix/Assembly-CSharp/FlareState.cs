using System;
using UnityEngine;

[Serializable]
public struct FlareState
{
	public Vector3 sourceCoordinate;

	public Vector3[] flareWorldPosCenter;

	public float fadeoutScale;

	public int fadeState;
}
