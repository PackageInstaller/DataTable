using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public sealed class HomeLandWallPortConfig
{
	public byte portIndex;

	public Vector2Int localAnchor2;

	public HomeLandWallPortDirection outward;

	public byte routeGroup;

	public int channelMask = -1;
}
