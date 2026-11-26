using System;

namespace Azur.Gameplay.Task;

public readonly struct KeyBox(int taskId, int sceneId, int resId, long npcId) : IEquatable<KeyBox>
{
	public readonly int taskId = taskId;

	public readonly int sceneId = sceneId;

	public readonly int resId = resId;

	public readonly long npcId = npcId;

	public bool Equals(KeyBox other)
	{
		if (taskId == other.taskId && sceneId == other.sceneId && resId == other.resId)
		{
			return npcId == other.npcId;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is KeyBox other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = ((((taskId * 397) ^ sceneId) * 397) ^ resId) * 397;
		long num2 = npcId;
		return num ^ num2.GetHashCode();
	}

	public override string ToString()
	{
		return $"Task:{taskId}, Scene:{sceneId}, Res:{resId}, Npc:{npcId}";
	}
}
