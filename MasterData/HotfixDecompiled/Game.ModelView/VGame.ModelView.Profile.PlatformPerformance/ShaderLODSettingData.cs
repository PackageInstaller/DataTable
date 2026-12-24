namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct ShaderLODSettingData(bool enable = true)
	{
		public bool enable = enable;

		public ShaderLODLevel ShaderLODLevel = (ShaderLODLevel)300;
	}
}
