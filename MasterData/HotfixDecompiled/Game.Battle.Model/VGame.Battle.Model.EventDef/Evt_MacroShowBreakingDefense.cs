namespace VGame.Battle.Model.EventDef
{
	public struct Evt_MacroShowBreakingDefense
	{
		public Unit unit;

		public int UnitId;

		public int breakingDefenseType;

		public FP maxDuration;
	}
}
