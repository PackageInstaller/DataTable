namespace Animancer.Units
{
	[Conditional("UNITY_EDITOR")]
	public sealed class AnimationSpeedAttribute : UnitsAttribute
	{
		public AnimationSpeedAttribute()
			: base("x")
		{
			Rule = Validate.Value.IsFiniteOrNaN;
			IsOptional = true;
			DefaultValue = 1f;
		}
	}
}
