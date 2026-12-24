namespace VGame.Battle.Model.EventDef
{
	public struct Evt_AddIntoTeam
	{
		public TeamEntity team;

		public int TeamId;

		public Unit unit;

		public int UnitId;
	}
}
