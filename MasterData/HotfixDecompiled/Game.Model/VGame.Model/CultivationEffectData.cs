namespace VGame.Model
{
	public class CultivationEffectData : IEquatable<CultivationEffectData>
	{
		public const float FormulaDenominator = 10000f;

		public const int CertainProbability = 10000;

		public int ID;

		public Cfg.Cultivation.EObjectType ObjectType;

		public Cfg.IpCharacter.IPCharacterEnum TargetIP;

		public Cfg.Cultivation.EValueModifierType ModificationType;

		public int ModificationValue;

		public int Probability;

		public CultivationEffectBase Effect;

		public List<CultivationStatusConditionBase> ConditionListSelf;

		public List<CultivationStatusConditionBase> ConditionListSrc;

		public bool Equals(CultivationEffectData other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((this != other) ? 5 : 0);
					break;
				case 5:
					num = ((ID == other.ID) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return object.Equals(Effect, other.Effect);
				case 1:
					return (byte)(0) != 0;
				}
			}
		}
	}
}
