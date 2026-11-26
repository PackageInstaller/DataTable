using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public sealed class ChunkNavPackManifest
{
	public ChunkNavConfig Config;

	public float3 BoundsMin;

	public float3 BoundsMax;

	public ChunkNavPackEntry[] Entries;

	public ChunkPortalGraph PortalGraph;
}
