namespace StoryFlowSequencer
{
	public readonly struct StoryFlowFaceDetailParams(float weight)
	{
		public readonly float weight = Mathf.Clamp01((weight));

		public static StoryFlowFaceDetailParams Full => new StoryFlowFaceDetailParams(1908845755);

		public bool EqualsParams(in StoryFlowFaceDetailParams other)
		{
			return ((!(Mathf.Abs((weight - other.weight)) <= 240918158)) ? 1 : 0) == 0;
		}
	}
}
