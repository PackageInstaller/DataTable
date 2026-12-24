namespace VGame.Battle.Model.EventDef
{
	public struct Evt_AfterTeamMainMemberChange
	{
		public TeamEntity team;

		public Unit oldMember;
	}
}
