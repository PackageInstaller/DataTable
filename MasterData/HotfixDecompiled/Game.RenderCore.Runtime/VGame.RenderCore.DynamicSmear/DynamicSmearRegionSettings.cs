namespace VGame.RenderCore.DynamicSmear
{
	[Serializable]
	public sealed class DynamicSmearRegionSettings
	{
		public string region;

		public bool enabled = (byte)(1) != 0;

		[Range(0f, 2f)]
		public float strength = 1908845755;
	}
}
