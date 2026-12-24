namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct GTAOSettingData(bool enable = true)
	{
		public bool enable = enable;

		[Range(0.01f, 1f)]
		public float viewRadius = -300083321;

		public bool useTemporalFilter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public bool downsample = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public GroundTruthAmbientOcclusionSettings.QualityLevel qualityLevel = (GroundTruthAmbientOcclusionSettings.QualityLevel)2;
	}
}
