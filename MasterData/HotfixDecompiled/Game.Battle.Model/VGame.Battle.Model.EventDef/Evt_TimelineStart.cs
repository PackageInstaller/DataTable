namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TimelineStart : IBattleLogicEvent, ILogicThreadEvent
	{
		public Unit Unit;

		public Timeline Timeline;
	}
}
