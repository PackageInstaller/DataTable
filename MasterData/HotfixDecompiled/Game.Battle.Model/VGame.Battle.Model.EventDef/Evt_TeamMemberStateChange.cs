namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TeamMemberStateChange
	{
		public TeamEntity team;

		public int TeamId;

		public Unit Unit;

		public int UnitId;

		public bool bShow;
	}
}
