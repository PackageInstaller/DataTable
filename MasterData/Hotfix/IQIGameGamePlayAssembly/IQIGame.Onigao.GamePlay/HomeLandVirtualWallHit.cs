using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandVirtualWallHit(HomeLandVirtualWallSpan span, HomeLandWallSurfaceSide side, Vector2Int offset, Vector3 worldPosition, HomeLandEntityDirection direction)
{
	public readonly HomeLandVirtualWallSpan Span = span;

	public readonly HomeLandWallSurfaceSide Side = side;

	public readonly Vector2Int Offset = offset;

	public readonly Vector3 WorldPosition = worldPosition;

	public readonly HomeLandEntityDirection Direction = direction;
}
