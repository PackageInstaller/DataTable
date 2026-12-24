namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SuperResolutionAndroidDetail
	{
		[FormerlySerializedAs("gsr")]
		public UpscalerQualityParams sgsr2;

		public static SuperResolutionAndroidDetail Create()
		{
			return new SuperResolutionAndroidDetail
			{
				sgsr2 = UpscalerQualityParams.Create((SuperResolutionQualityScaleLevel)(2), (1908845755))
			};
		}

		public static bool IsUninitialized(in SuperResolutionAndroidDetail d)
		{
			return d.sgsr2.renderScale == 1913848805;
		}
	}
}
