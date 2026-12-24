namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SuperResolutionIOSDetail
	{
		public MetalFxParams metalfx;

		public static SuperResolutionIOSDetail Create()
		{
			return new SuperResolutionIOSDetail
			{
				metalfx = MetalFxParams.Create((MetalFxMode)(1), (1671585825))
			};
		}

		public static bool IsUninitialized(in SuperResolutionIOSDetail d)
		{
			return d.metalfx.renderScale == 1913848805;
		}
	}
}
