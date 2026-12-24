namespace Animancer.Units
{
	[Conditional("UNITY_EDITOR")]
	public class UnitsAttribute : PropertyAttribute
	{
		public readonly float[] Multipliers;

		public readonly string[] Suffixes;

		public readonly int UnitIndex;

		public Validate.Value Rule { get; set; }

		public bool IsOptional { get; set; }

		public float DefaultValue { get; set; }

		public string DisabledText { get; set; }

		protected UnitsAttribute()
		{
		}

		public UnitsAttribute(string suffix)
		{
			Multipliers = new float[1] { 1f };
			Suffixes = new string[1] { suffix };
		}

		public UnitsAttribute(float[] multipliers, string[] suffixes, int unitIndex = 0)
		{
			Multipliers = multipliers;
			Suffixes = suffixes;
			UnitIndex = unitIndex;
		}
	}
}
