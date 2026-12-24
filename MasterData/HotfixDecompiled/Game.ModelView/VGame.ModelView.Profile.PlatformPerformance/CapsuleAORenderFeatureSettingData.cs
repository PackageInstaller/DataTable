namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct CapsuleAORenderFeatureSettingData(bool enable = true)
	{
		public bool enable = enable;

		public CapsuleAOQuality Quality = (CapsuleAOQuality)ExprUtility.Multiply((-1691519837), (0));

		[Range(0.1f, 1f)]
		public float ScreenScale = 1908845755;

		[Range(0.01f, 4f)]
		public float AOScale = 1908845755;
	}
}
