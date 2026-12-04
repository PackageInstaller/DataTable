using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandVirtualWallSpan
{
	public HomeLandWallSpanId Id { get; }

	public HomeLandWallRouteNodeId RouteNodeId { get; }

	public int Floor { get; }

	public Vector2Int Start2 { get; }

	public Vector2Int End2 { get; }

	public HomeLandWallEdgeAxis Axis { get; }

	public int LengthUnits { get; }

	public int HeightUnits { get; }

	public HomeLandWallSurfaceSide Sides { get; }

	public HomeLandWallSurfaceActivationMode ActivationMode { get; }

	public IReadOnlyList<HomeLandWallPortId> ActivationPorts { get; }

	public int NetworkId { get; internal set; }

	public bool IsActive { get; internal set; }

	internal HomeLandVirtualWallSpan(HomeLandWallSpanId id, HomeLandWallRouteNodeId routeNodeId, int floor, Vector2Int start2, Vector2Int end2, int heightUnits, HomeLandWallSurfaceSide sides, HomeLandWallSurfaceActivationMode activationMode, List<HomeLandWallPortId> activationPorts)
	{
		Id = id;
		RouteNodeId = routeNodeId;
		Floor = floor;
		Start2 = start2;
		End2 = end2;
		Axis = ((start2.y != end2.y) ? HomeLandWallEdgeAxis.Vertical : HomeLandWallEdgeAxis.Horizontal);
		LengthUnits = Mathf.Abs(end2.x - start2.x) + Mathf.Abs(end2.y - start2.y);
		HeightUnits = heightUnits;
		Sides = sides;
		ActivationMode = activationMode;
		ActivationPorts = activationPorts;
	}
}
