namespace VGame.Battle.Model.EventDef
{
	public struct Evt_BeforeTeamMainMemberChange
	{
		public TeamEntity team;

		public Unit newMember;
	}
}
