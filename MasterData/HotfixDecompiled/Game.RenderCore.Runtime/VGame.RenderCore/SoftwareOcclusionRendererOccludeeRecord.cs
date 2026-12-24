namespace VGame.RenderCore
{
	[Serializable]
	public struct SoftwareOcclusionRendererOccludeeRecord
	{
		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private Bounds _localBounds;

		public Renderer Renderer => _renderer;

		public Bounds LocalBounds => _localBounds;

		public SoftwareOcclusionRendererOccludeeRecord(Renderer renderer, Bounds localBounds)
		{
			_renderer = renderer;
			_localBounds = localBounds;
		}
	}
}
