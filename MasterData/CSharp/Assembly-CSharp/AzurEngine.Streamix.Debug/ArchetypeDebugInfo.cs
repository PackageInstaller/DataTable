using System;
using AzurEngine.Streamix.Archetype;

namespace AzurEngine.Streamix.Debug;

[Serializable]
public struct ArchetypeDebugInfo
{
	public int ArchetypeId;

	public string PrefabName;

	public string PrefabHash;

	public bool AsyncLoad;

	public int LodCount;

	public LodLoadState[] LodLoadStates;

	public int RefCount;

	public int InstCount;
}
