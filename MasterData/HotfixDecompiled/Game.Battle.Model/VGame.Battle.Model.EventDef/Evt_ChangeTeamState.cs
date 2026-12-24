namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ChangeTeamState : IBattleLogicEvent, ILogicThreadEvent
	{
		public TeamEntity Team;
	}
}
