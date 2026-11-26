using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public class ArchetypeBoundsData : ArchetypeData
{
	public ArchetypeBoundsData(int archetypeId, string name, in Bounds localBounds)
		: base(archetypeId, name, 1, in localBounds)
	{
	}

	public override bool ShouldDraw()
	{
		return false;
	}
}
