using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

public struct InstancedMapGridGuideRange
{
	public int2 Coordinate;

	public int2 GridSize;

	public int Left;

	public int Right;

	public int Down;

	public int Up;
}
