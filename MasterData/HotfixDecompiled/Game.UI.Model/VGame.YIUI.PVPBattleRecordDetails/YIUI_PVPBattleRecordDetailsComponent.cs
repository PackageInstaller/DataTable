namespace VGame.YIUI.PVPBattleRecordDetails
{
	public class YIUI_PVPBattleRecordDetailsComponent : Entity, IAwake, IDestroy
	{
		public List<BattleDataCardData> MyBattleCards = new List<BattleDataCardData>();

		public List<BattleDataCardData> EnemyBattleCards = new List<BattleDataCardData>();

		public List<CharacterAttriCellData> MyAttriCells = new List<CharacterAttriCellData>();

		public List<CharacterAttriCellData> EnemyAttriCells = new List<CharacterAttriCellData>();

		public List<SkillStatisticsCellData> MySkillCells = new List<SkillStatisticsCellData>();

		public List<SkillStatisticsCellData> EnemySkillCells = new List<SkillStatisticsCellData>();

		public List<StrategyDetailsCellData> StrategyRounds = new List<StrategyDetailsCellData>();

		public string TimeDes;

		public bool IsWin;

		public int MyTeamDamage;

		public int MyTeamTaken;

		public int MyTeamHeal;

		public int EnemyTeamDamage;

		public int EnemyTeamTaken;

		public int EnemyTeamHeal;

		public int DataVersion;
	}
}
