namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct VRSSettingData(bool enable = true)
	{
		public bool enable = enable;

		public VariableRateShadingMode mode = (VariableRateShadingMode)(4);
	}
}
