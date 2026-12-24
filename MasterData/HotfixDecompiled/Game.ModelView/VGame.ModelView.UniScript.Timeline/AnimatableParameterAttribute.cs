namespace VGame.ModelView.UniScript.Timeline
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class AnimatableParameterAttribute : PropertyAttribute
	{
		public string link;

		public readonly float? min;

		public readonly float? max;

		public readonly string customName;

		public AnimatableParameterAttribute()
		{
		}

		public AnimatableParameterAttribute(string customName)
		{
			this.customName = customName;
		}

		public AnimatableParameterAttribute(string customName, float min, float max)
		{
			this.customName = customName;
			this.min = min;
			this.max = max;
		}

		public AnimatableParameterAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}
	}
}
