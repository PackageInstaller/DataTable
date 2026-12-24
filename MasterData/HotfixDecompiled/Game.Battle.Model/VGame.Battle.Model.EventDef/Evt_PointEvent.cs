namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PointEvent : IPassiveEventArg, IScriptEventArg
	{
		public Unit Unit;

		public int UnitId;

		public TeamEntity Team;

		public int TeamId;

		public int EventID;

		public bool IsTeam;
	}
}
