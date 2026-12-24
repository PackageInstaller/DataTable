namespace VGame.Battle.Model
{
	public class BattleStatisticComponent : Entity, IAwake, IDestroy
	{
		public Dictionary<int, TeamStatisticData> TeamDatas = new Dictionary<int, TeamStatisticData>();

		public BattleSettleSource SettleSource;

		public int winerTeamID;

		public int battleStartFrame = -1;

		public bool SkillStatisticsFinished;

		public Dictionary<int, FP> OneTurnDamage = new Dictionary<int, FP>();

		public int DamageTurn;

		public BattleScriptComponent bsComp;

		public Dictionary<(int TeamId, cfg.numeric.ENumericId NumericId), FP> TeamConsumptions = new Dictionary<(int, cfg.numeric.ENumericId), FP>();

		public Dictionary<(int LogicId, cfg.numeric.ENumericId NumericId), FP> CharacterConsumptions = new Dictionary<(int, cfg.numeric.ENumericId), FP>();

		public Dictionary<int, TeamStatisticData> TeamStatistics => TeamDatas;
	}
}
