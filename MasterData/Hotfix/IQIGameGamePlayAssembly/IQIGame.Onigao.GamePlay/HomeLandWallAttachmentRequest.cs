using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallAttachmentRequest(HomeLandWallSpanId spanId, HomeLandWallSurfaceSide side, HomeLandWallSurfaceSide occupiedSides, int floor, int offsetU, int offsetV, Vector2Int size, int layer)
{
	public readonly HomeLandWallSpanId SpanId = spanId;

	public readonly HomeLandWallSurfaceSide Side = side;

	public readonly HomeLandWallSurfaceSide OccupiedSides = occupiedSides;

	public readonly int Floor = floor;

	public readonly int OffsetU = offsetU;

	public readonly int OffsetV = offsetV;

	public readonly Vector2Int Size = size;

	public readonly int Layer = layer;
}
