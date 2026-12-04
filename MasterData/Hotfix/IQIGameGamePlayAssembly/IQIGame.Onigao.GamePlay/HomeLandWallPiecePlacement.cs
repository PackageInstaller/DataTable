using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallPiecePlacement(int entityId, int floor, Vector2Int position, int quarterTurnsClockwise, HomeLandWallPieceTopologyConfig config)
{
	public readonly int EntityId = entityId;

	public readonly int Floor = floor;

	public readonly Vector2Int Position = position;

	public readonly int QuarterTurnsClockwise = (quarterTurnsClockwise % 4 + 4) % 4;

	public readonly HomeLandWallPieceTopologyConfig Config = config;
}
