namespace VGame.RenderCore
{
	internal struct SoftwareOcclusionEvent
	{
		public float Depth;

		public int SubjectIndex;

		public int MinX;

		public int MinY;

		public int MaxX;

		public int MaxY;

		public float2 P0;

		public float2 P1;

		public float2 P2;

		public byte Type;
	}
}
