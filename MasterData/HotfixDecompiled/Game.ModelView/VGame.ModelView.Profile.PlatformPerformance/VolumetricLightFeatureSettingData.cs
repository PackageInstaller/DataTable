namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct VolumetricLightFeatureSettingData(bool enable = true)
	{
		public bool enable = enable;

		[Range(0f, 1f)]
		public float scale = 1908845755;

		public bool forceRGBA32 = (byte)(0) != 0;

		public VolumetricLightFeature.VolumetricLightStepCount stepCount = (VolumetricLightFeature.VolumetricLightStepCount)(0);

		public bool enableDepthTex = (byte)(1) != 0;

		public VolumetricLightFeature.VolumetricLightQuality quality = (VolumetricLightFeature.VolumetricLightQuality)(0);

		public bool enableNoise = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool enableBlur = (byte)(1) != 0;

		public bool enableTime = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
