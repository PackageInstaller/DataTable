namespace VGame.Battle.Model
{
	[Serializable]
	public class CharacterBattleReport
	{
		public cfg.ip_character.IPCharacterEnum ipID;

		public int teamIdx;

		public int vType;

		public int style;

		public bool bOnStage;
	}
}
