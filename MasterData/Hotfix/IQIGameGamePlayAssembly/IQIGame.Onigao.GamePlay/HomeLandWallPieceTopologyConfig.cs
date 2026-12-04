using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public sealed class HomeLandWallPieceTopologyConfig
{
	public int cid;

	public Vector2Int size = Vector2Int.one;

	public HomeLandWallPortConfig[] ports = Array.Empty<HomeLandWallPortConfig>();

	public HomeLandWallSurfaceConfig[] surfaces = Array.Empty<HomeLandWallSurfaceConfig>();
}
