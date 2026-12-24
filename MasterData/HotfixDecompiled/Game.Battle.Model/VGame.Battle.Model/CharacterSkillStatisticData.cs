namespace VGame.Battle.Model
{
	public class CharacterSkillStatisticData
	{
		public int NumericSkillId;

		public int UseCount;

		public bool IsPassive;

		public CharacterSkillStatisticData Clone()
		{
			return (CharacterSkillStatisticData)MemberwiseClone();
		}
	}
}
