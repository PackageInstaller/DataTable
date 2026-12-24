namespace VGame.ModelView
{
	public class BattleViewWorldComponent : Entity, IAwake, IDestroy
	{
		public readonly Dictionary<int, UnitView> Units = new Dictionary<int, UnitView>();

		public long SnapshotSequence = -1;

		public FP lastTimeScale;

		public Evt_OnBattleSettlementBrutal OpeningAgainstStage { get; set; }

		public Evt_OnBattleSettlementBrutal EndingAgainstStage { get; set; }
	}
}
