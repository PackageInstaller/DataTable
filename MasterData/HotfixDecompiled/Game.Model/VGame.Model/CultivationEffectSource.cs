namespace VGame.Model
{
	public readonly struct CultivationEffectSource(CultivationEffectSourceType type, cfg.ip_character.IPCharacterEnum owner) : IComparable<CultivationEffectSource>, IEquatable<CultivationEffectSource>
	{
		public readonly CultivationEffectSourceType Type = type;

		public readonly cfg.ip_character.IPCharacterEnum Owner = owner;

		public int CompareTo(CultivationEffectSource other)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = Type.CompareTo(other.Type);
					if (num2 != 0)
					{
						return num2;
					}
					break;
				}
				case 0:
					return Owner.CompareTo(other.Owner);
				}
				num = 0;
			}
		}

		public bool Equals(CultivationEffectSource other)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Owner == other.Owner;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((Type == other.Type) ? 0 : 2);
			}
		}
	}
}
