namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct HighQualityBloomSettingData(bool enable = true)
	{
		public bool enable = enable;

		public bool enableSecondBloom = (byte)(1) != 0;

		public HighQualityBloom.Quality quality = (HighQualityBloom.Quality)(1);

		public HighQualityBloom.RenderPriority renderPriority = (HighQualityBloom.RenderPriority)ExprUtility.Xor((-2097817526), (-2097817525));
	}
}
