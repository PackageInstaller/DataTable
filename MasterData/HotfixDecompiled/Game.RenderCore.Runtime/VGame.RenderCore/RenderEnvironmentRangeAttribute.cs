namespace VGame.RenderCore
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class RenderEnvironmentRangeAttribute : PropertyAttribute
	{
		public readonly float Min;

		public readonly float Max;

		public readonly string LeftLabel;

		public readonly string RightLabel;

		public RenderEnvironmentRangeAttribute(float min, float max)
		{
			Min = min;
			Max = max;
		}

		public RenderEnvironmentRangeAttribute(float min, float max, string leftLabel, string rightLabel)
		{
			Min = min;
			Max = max;
			LeftLabel = leftLabel;
			RightLabel = rightLabel;
		}
	}
}
