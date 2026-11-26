using System;

namespace AzurEngine.Streamix.Archetype;

public readonly struct ArchetypeHandle : IEquatable<ArchetypeHandle>
{
	public readonly int ArchetypeId;

	public readonly int HandleId;

	public bool IsValid
	{
		get
		{
			if (ArchetypeId >= 0)
			{
				return HandleId >= 0;
			}
			return false;
		}
	}

	public static ArchetypeHandle Invalid => new ArchetypeHandle(-1, -1);

	internal ArchetypeHandle(int archetypeId, int handleId)
	{
		ArchetypeId = archetypeId;
		HandleId = handleId;
	}

	public override string ToString()
	{
		return $"ArchetypeId: {ArchetypeId}, HandleId: {HandleId}";
	}

	public bool Equals(ArchetypeHandle other)
	{
		if (ArchetypeId == other.ArchetypeId)
		{
			return HandleId == other.HandleId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(ArchetypeId, HandleId);
	}
}
