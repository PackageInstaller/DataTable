namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TeamShowUnit : IBattleLogicEvent, ILogicThreadEvent
	{
		public TeamEntity team;

		public Unit unit;

		public bool bIgnoreEff;
	}
}
