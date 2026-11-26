using System;
using System.IO;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public sealed class ChunkPortalGraph
{
	public ChunkPortalNode[] Nodes = Array.Empty<ChunkPortalNode>();

	public int[] Offsets = new int[1];

	public ChunkPortalEdge[] Edges = Array.Empty<ChunkPortalEdge>();

	public void Validate()
	{
		if (Nodes == null || Offsets == null || Edges == null || Offsets.Length != Nodes.Length + 1 || Offsets[0] != 0 || Offsets[Offsets.Length - 1] != Edges.Length)
		{
			throw new InvalidDataException("Invalid portal graph section length");
		}
		for (int i = 0; i < Nodes.Length; i++)
		{
			ChunkPortalNode chunkPortalNode = Nodes[i];
			if (chunkPortalNode.Component < 0 || !math.all(math.isfinite(chunkPortalNode.Position)) || Offsets[i] > Offsets[i + 1])
			{
				throw new InvalidDataException("Invalid portal node");
			}
			for (int j = Offsets[i]; j < Offsets[i + 1]; j++)
			{
				ChunkPortalEdge chunkPortalEdge = Edges[j];
				if ((uint)chunkPortalEdge.Target >= (uint)Nodes.Length || chunkPortalEdge.Target == i || !math.isfinite(chunkPortalEdge.Cost) || !(chunkPortalEdge.Cost > 0f))
				{
					throw new InvalidDataException("Invalid portal edge");
				}
			}
		}
	}
}
