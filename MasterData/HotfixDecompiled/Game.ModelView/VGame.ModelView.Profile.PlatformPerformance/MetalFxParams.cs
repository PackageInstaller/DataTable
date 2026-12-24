namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct MetalFxParams
	{
		public MetalFxMode mode;

		[Range(0.1f, 1f)]
		public float renderScale;

		public static MetalFxParams Create(MetalFxMode mode = MetalFxMode.Temporal, float renderScale = 0.5f)
		{
			return new MetalFxParams
			{
				mode = mode,
				renderScale = renderScale
			};
		}
	}
}
