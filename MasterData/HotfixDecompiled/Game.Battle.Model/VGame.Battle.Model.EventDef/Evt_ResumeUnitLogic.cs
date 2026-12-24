namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ResumeUnitLogic : IBattleLogicEvent, ILogicThreadEvent
	{
		public TeamEntity team;

		public int TeamId;

		public Unit unit;

		public int UnitId;
	}
}
