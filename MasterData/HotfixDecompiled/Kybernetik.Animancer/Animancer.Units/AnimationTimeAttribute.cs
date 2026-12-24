namespace Animancer.Units
{
	[Conditional("UNITY_EDITOR")]
	public sealed class AnimationTimeAttribute : UnitsAttribute
	{
		public enum Units
		{
			Normalized,
			Seconds,
			Frames
		}

		public const string Tooltip = "x = Normalized, s = Seconds, f = Frames";

		private new static readonly float[] Multipliers = new float[3];

		private new static readonly string[] Suffixes = new string[3] { "x", "s", "f" };

		public AnimationTimeAttribute(Units units)
			: base(Multipliers, Suffixes, (int)units)
		{
		}
	}
}
