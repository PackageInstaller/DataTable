using System;

namespace Azur.Gameplay.Task;

public struct TaskMapNpcKey : IEquatable<TaskMapNpcKey>
{
	public long npcId;

	public int worldId;

	public bool Equals(TaskMapNpcKey other)
	{
		if (npcId == other.npcId)
		{
			return worldId == other.worldId;
		}
		return false;
	}
}
