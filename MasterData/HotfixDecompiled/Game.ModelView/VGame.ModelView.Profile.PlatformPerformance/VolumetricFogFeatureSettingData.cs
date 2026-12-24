namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct VolumetricFogFeatureSettingData(bool enable = true)
	{
		public bool enable = enable;

		[Range(0f, 1f)]
		public float scale = 1908845755;

		public bool forceRGBA32 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		[Range(2f, 256f)]
		public int stepCount = 32;

		public bool spatialFilter = (byte)(1) != 0;

		public bool temporalFilter = (byte)(1) != 0;

		public bool supportAdditionalLights = (byte)(1) != 0;

		public int maxAdditionalLights = 4;
	}
}
