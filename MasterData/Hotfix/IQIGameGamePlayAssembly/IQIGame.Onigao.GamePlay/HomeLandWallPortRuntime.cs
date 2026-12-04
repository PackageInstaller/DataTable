using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandWallPortRuntime
{
	public HomeLandWallPortId Id { get; }

	public HomeLandWallRouteNodeId RouteNodeId { get; }

	public int Floor { get; }

	public Vector2Int WorldAnchor2 { get; }

	public HomeLandWallPortDirection Outward { get; }

	public int ChannelMask { get; }

	internal HomeLandWallPortRuntime(HomeLandWallPortId id, HomeLandWallRouteNodeId routeNodeId, int floor, Vector2Int worldAnchor2, HomeLandWallPortDirection outward, int channelMask)
	{
		Id = id;
		RouteNodeId = routeNodeId;
		Floor = floor;
		WorldAnchor2 = worldAnchor2;
		Outward = outward;
		ChannelMask = channelMask;
	}
}
