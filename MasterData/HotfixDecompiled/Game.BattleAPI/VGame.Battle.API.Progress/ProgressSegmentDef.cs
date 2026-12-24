namespace VGame.Battle.API.Progress
{
	public struct ProgressSegmentDef
	{
		public ProgressSegment Segment;

		public ProgressSegment Parent;

		public float Weight;

		public float AutoFillHalfLifeMs;

		public float AutoFillCeiling;

		public static ProgressSegmentDef Of(ProgressSegment segment, float weight, float halfLifeMs = 0f, ProgressSegment parent = null)
		{
			return new ProgressSegmentDef
			{
				Segment = segment,
				Parent = parent,
				Weight = weight,
				AutoFillHalfLifeMs = halfLifeMs
			};
		}
	}
}
