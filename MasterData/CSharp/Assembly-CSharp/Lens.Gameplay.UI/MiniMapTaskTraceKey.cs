using System;

namespace Lens.Gameplay.UI;

internal readonly struct MiniMapTaskTraceKey(int taskId, int nodeId, int index, int mapDataIndex) : IEquatable<MiniMapTaskTraceKey>
{
	public readonly int TaskId = taskId;

	public readonly int NodeId = nodeId;

	public readonly int Index = index;

	public readonly int MapDataIndex = mapDataIndex;

	public bool Equals(MiniMapTaskTraceKey other)
	{
		if (TaskId == other.TaskId && NodeId == other.NodeId && Index == other.Index)
		{
			return MapDataIndex == other.MapDataIndex;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is MiniMapTaskTraceKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((TaskId * 397) ^ NodeId) * 397) ^ Index) * 397) ^ MapDataIndex;
	}
}
