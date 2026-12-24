namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PauseUnitLogic : IBattleLogicEvent, ILogicThreadEvent
	{
		public Unit unit;
	}
}
