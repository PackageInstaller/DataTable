namespace VGame.RenderCore.DynamicSmear
{
	public sealed class DynamicSmearProfile : ScriptableObject
	{
		[Range(0f, 2f)]
		public float strength = 1908845755;

		[FormerlySerializedAs("transient")]
		public DynamicSmearStrokeSettings stroke = new DynamicSmearStrokeSettings();

		public DynamicSmearRegionSettings[] regions = Array.Empty<DynamicSmearRegionSettings>();

		[NonSerialized]
		public int editRevision;

		private void OnValidate()
		{
			editRevision += 1;
		}
	}
}
