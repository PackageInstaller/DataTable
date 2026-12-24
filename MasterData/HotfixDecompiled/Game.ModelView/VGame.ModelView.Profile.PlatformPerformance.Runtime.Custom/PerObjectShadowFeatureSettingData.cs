namespace VGame.ModelView.Profile.PlatformPerformance.Runtime.Custom
{
	[Serializable]
	public struct PerObjectShadowFeatureSettingData(bool enable = true)
	{
		public bool enable = enable;

		public bool enableTemporalDitherSample = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public bool enableShadowMerge = (byte)(0) != 0;

		[Range(0f, 10f)]
		public float mainLightDirThreshold = -2146324607;

		public int frameRate = 5;

		public int largeTileCount = 4;

		public PerObjectShadowFeature.PerObjectShadowSettings.TextureSize largeRoleTextureSize = (PerObjectShadowFeature.PerObjectShadowSettings.TextureSize)512;

		public int smallTileCount = 8;

		public PerObjectShadowFeature.PerObjectShadowSettings.TextureSize smallRoleTextureSize = (PerObjectShadowFeature.PerObjectShadowSettings.TextureSize)ExprUtility.Multiply((-1546547293), (589040384));

		[Range(0.2f, 1f)]
		public float mergeShadowRTScale = 1908845755;

		[Range(0f, 2f)]
		public float PCFRadius = 1908845755;
	}
}
