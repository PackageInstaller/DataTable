namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct DOFSettingData(bool enable)
	{
		public bool enable = enable;

		public bool overrideMode = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public DepthOfFieldMode preferredMode = (DepthOfFieldMode)2;

		public bool forceLowQualitySampling = (byte)(0) != 0;
	}
}
