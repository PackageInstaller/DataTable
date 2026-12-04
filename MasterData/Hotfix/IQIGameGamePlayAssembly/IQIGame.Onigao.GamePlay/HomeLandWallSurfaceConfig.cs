using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public sealed class HomeLandWallSurfaceConfig
{
	public byte surfaceIndex;

	public byte routeGroup;

	public Vector2Int localStart2;

	public Vector2Int localEnd2;

	public int heightUnits = 1;

	public HomeLandWallSurfaceSide sides = HomeLandWallSurfaceSide.Both;

	public HomeLandWallSurfaceActivationMode activationMode;

	public byte[] activationPortIndices = Array.Empty<byte>();
}
