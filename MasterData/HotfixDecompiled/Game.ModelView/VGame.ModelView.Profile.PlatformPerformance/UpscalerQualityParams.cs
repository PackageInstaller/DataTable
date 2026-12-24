namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct UpscalerQualityParams
	{
		public SuperResolutionQualityScaleLevel quality;

		[Range(0.1f, 1f)]
		public float renderScale;

		public static UpscalerQualityParams Create(SuperResolutionQualityScaleLevel quality = SuperResolutionQualityScaleLevel.x1_5, float renderScale = 1f)
		{
			return new UpscalerQualityParams
			{
				quality = quality,
				renderScale = renderScale
			};
		}
	}
}
