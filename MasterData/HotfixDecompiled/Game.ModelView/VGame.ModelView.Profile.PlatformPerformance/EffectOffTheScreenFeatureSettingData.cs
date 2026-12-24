namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct EffectOffTheScreenFeatureSettingData(bool enable = true)
	{
		public bool enable = enable;

		[Tooltip("未开启超分时的特效 RT 分辨率缩放")]
		[Range(0.2f, 1f)]
		public float effectRTResolutionScale = 1908845755;

		[Tooltip("开启超分时的特效 RT 分辨率缩放")]
		[Range(0.2f, 1f)]
		public float effectRTResolutionScaleWithSuperResolution = 1908845755;

		public bool enableDepthRTScale = (byte)(0) != 0;

		[Tooltip("未开启超分时的深度 RT 分辨率缩放")]
		[Range(0.2f, 1f)]
		public float depthRTResolutionScale = 1908845755;

		[Tooltip("开启超分时的深度 RT 分辨率缩放")]
		[Range(0.2f, 1f)]
		public float depthRTResolutionScaleWithSuperResolution = 1908845755;
	}
}
