namespace VGame.RenderCore
{
	[Serializable]
	public struct SoftwareOcclusionOccluderRecord
	{
		public int VertexOffset;

		public int VertexCount;

		public int IndexOffset;

		public int IndexCount;

		public Bounds LocalBounds;
	}
}
