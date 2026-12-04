using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandWallPieceRuntime
{
	public int EntityId { get; }

	public int Floor { get; }

	public Vector2Int Position { get; }

	public Vector2Int RotatedSize { get; }

	public int QuarterTurnsClockwise { get; }

	public HomeLandWallPieceTopologyConfig Config { get; }

	public IReadOnlyList<HomeLandWallPortRuntime> Ports { get; }

	public IReadOnlyList<HomeLandVirtualWallSpan> Spans { get; }

	internal HomeLandWallPieceRuntime(HomeLandWallPiecePlacement placement, Vector2Int rotatedSize, List<HomeLandWallPortRuntime> ports, List<HomeLandVirtualWallSpan> spans)
	{
		EntityId = placement.EntityId;
		Floor = placement.Floor;
		Position = placement.Position;
		RotatedSize = rotatedSize;
		QuarterTurnsClockwise = placement.QuarterTurnsClockwise;
		Config = placement.Config;
		Ports = ports;
		Spans = spans;
	}
}
