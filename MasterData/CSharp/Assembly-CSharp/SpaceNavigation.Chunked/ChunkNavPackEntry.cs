using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public struct ChunkNavPackEntry
{
	public int2 Coord;

	public long Offset;

	public int Length;

	public uint Checksum;
}
