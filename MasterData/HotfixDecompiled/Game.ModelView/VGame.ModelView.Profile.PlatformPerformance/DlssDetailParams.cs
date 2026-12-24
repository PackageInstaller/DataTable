namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct DlssDetailParams
	{
		public SuperResolutionQualityScaleLevel quality;

		public DlssPresetHint preset;

		public static DlssDetailParams Create(SuperResolutionQualityScaleLevel quality = SuperResolutionQualityScaleLevel.x1_5)
		{
			return new DlssDetailParams
			{
				quality = quality,
				preset = (DlssPresetHint)(0)
			};
		}
	}
}
