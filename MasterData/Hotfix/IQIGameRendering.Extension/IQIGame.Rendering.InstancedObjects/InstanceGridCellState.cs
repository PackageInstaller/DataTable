using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

internal readonly struct InstanceGridCellState(int3 coordinate, InstanceAabb bounds, int memberCount, bool boundsDirty)
{
	public readonly int3 Coordinate = coordinate;

	public readonly InstanceAabb Bounds = bounds;

	public readonly int MemberCount = memberCount;

	public readonly bool BoundsDirty = boundsDirty;
}
