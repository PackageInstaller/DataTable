namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TeamHiddenUnit : IBattleLogicEvent, ILogicThreadEvent
	{
		public TeamEntity team;

		public Unit unit;

		public bool bPauseLogic;

		public bool bIgnoreEff;
	}
}
