namespace Animancer.Units
{
	[Conditional("UNITY_EDITOR")]
	public sealed class PerSecondAttribute : UnitsAttribute
	{
		public PerSecondAttribute()
			: base(" /s")
		{
		}
	}
}
