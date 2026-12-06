using System;
using UnityEngine;

[Serializable]
public struct VisionChunkMeshRecord
{
	public Bounds WorldBounds;

	public int VertexStart;

	public int VertexCount;

	public int IndexStart;

	public int IndexCount;
}
