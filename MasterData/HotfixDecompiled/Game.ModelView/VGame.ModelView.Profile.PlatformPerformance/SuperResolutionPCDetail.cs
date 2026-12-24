namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SuperResolutionPCDetail
	{
		public UpscalerQualityParams xess;

		public DlssDetailParams dlss;

		public UpscalerQualityParams sgsr2;

		public static SuperResolutionPCDetail Create()
		{
			return new SuperResolutionPCDetail
			{
				xess = UpscalerQualityParams.Create((SuperResolutionQualityScaleLevel)(2), (1908845755)),
				dlss = DlssDetailParams.Create((SuperResolutionQualityScaleLevel)(2)),
				sgsr2 = UpscalerQualityParams.Create((SuperResolutionQualityScaleLevel)(2), (1908845755))
			};
		}

		public static bool IsUninitialized(in SuperResolutionPCDetail d)
		{
			return d.xess.renderScale == 1913848805;
		}
	}
}
