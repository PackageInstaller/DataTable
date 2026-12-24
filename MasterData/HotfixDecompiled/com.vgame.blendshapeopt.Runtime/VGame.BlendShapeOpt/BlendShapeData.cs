namespace VGame.BlendShapeOpt
{
	public class BlendShapeData
	{
		public string ShapeName;

		public float FrameWeight = 100f;

		public int VertexCount;

		public int[] SparseIndices;

		public Vector3[] DeltaVertices;

		public Vector3[] DeltaNormals;

		public Vector3[] DeltaTangents;

		public bool IsSparse => SparseIndices != null;

		public void ExpandToDense(out Vector3[] denseVerts, out Vector3[] denseNormals, out Vector3[] denseTangents)
		{
			denseVerts = new Vector3[VertexCount];
			denseNormals = ((DeltaNormals != null) ? new Vector3[VertexCount] : null);
			denseTangents = ((DeltaTangents != null) ? new Vector3[VertexCount] : null);
			if (IsSparse)
			{
				for (int i = 0; i < SparseIndices.Length; i++)
				{
					int num = SparseIndices[i];
					denseVerts[num] = DeltaVertices[i];
					if (denseNormals != null)
					{
						denseNormals[num] = DeltaNormals[i];
					}
					if (denseTangents != null)
					{
						denseTangents[num] = DeltaTangents[i];
					}
				}
			}
			else
			{
				Array.Copy(DeltaVertices, denseVerts, VertexCount);
				if (denseNormals != null)
				{
					Array.Copy(DeltaNormals, denseNormals, VertexCount);
				}
				if (denseTangents != null)
				{
					Array.Copy(DeltaTangents, denseTangents, VertexCount);
				}
			}
		}
	}
}
