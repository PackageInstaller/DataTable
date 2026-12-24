namespace VGame.Model
{
	public class CultivationNightBattleOptionData
	{
		public int NightBattleInstanceID;

		public EnumZoneCultivateNightBattleState State;

		public int DungeonID;

		public int LevelID;

		public TeamSaveData SaveData;

		public VGame.Battle.Model.TeamExtraBuildData ExtraBuildData;

		public NightBattle AssistCfg;

		public BattleBuildConf BuildConf;
	}
}
