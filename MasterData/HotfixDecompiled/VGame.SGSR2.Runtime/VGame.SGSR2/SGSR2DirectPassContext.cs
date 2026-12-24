namespace VGame.SGSR2
{
	public struct SGSR2DirectPassContext
	{
		public CommandBuffer commandBuffer;

		public Camera camera;

		public RTHandle source;

		public RTHandle destination;

		public RTHandle depth;

		public RTHandle motionVectors;

		public Vector2Int inputResolution;

		public Vector2Int outputResolution;

		public Vector2 jitter;

		public float jitterSequenceLength;

		public Matrix4x4 previousViewProjection;

		public bool resetHistory;
	}
}
