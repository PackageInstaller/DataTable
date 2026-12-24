namespace VGame.Battle.Model.EventDef
{
	public struct ChangeScale : IBattleLogicEvent, ILogicThreadEvent
	{
		public Unit Unit;

		public TSVector OldScale;
	}
}
