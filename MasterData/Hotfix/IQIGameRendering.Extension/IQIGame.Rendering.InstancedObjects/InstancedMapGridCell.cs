using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

public struct InstancedMapGridCell
{
	public int2 Coordinate;

	public InstancedMapGridCellState State;
}
