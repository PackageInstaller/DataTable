namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class MirrorRenderSettingData
	{
		public bool enable;

		public MirrorReflectionConfig sceneConfig;

		public MirrorReflectionConfig characterConfig;

		public MirrorRenderSettingData(MirrorReflectionConfig sceneConfig, MirrorReflectionConfig characterConfig, bool enable = true)
		{
			this.enable = enable;
			this.sceneConfig = sceneConfig;
			this.characterConfig = characterConfig;
		}
	}
}
