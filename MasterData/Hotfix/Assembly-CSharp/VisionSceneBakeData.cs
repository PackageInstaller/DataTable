using UnityEngine;

public sealed class VisionSceneBakeData : ScriptableObject
{
	[Header("Scene Bounds")]
	public Vector3 WorldMin;

	public Vector3 WorldMax;

	[Header("Chunk Layout")]
	public Vector2 ChunkSizeXZ = new Vector2(8f, 8f);

	public int ChunkCountX;

	public int ChunkCountZ;

	[Header("Merged Chunk Mesh Data")]
	public VisionChunkMeshRecord[] Chunks;

	public Vector3[] VerticesWS;

	public Vector2[] UV2;

	public int[] Indices;
}
