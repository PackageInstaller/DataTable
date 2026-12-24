namespace VGame.Battle.Model
{
	public class CharacterRoundData
	{
		public FP damage;

		public FP hpDamage;

		public int styleSkillTime;

		public int dodgeTime;

		public int blockTime;

		public int focusTime;

		public int crushTime;

		public bool bOnStage;

		public FP heal;

		public int changeTime;

		public int supportTime;

		public int createPuppet;

		public int destroyPuppet;

		public int reviveTime;

		public CharacterRoundData Clone()
		{
			return (CharacterRoundData)MemberwiseClone();
		}
	}
}
