namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ChangeTeamMainMember
	{
		public TeamEntity team;

		public int TeamId;

		public Unit oldUnit;

		public int OldUnitId;

		public Unit newUnit;

		public int NewUnitId;
	}
}
