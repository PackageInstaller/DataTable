namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TeamApChange : IPassiveEventArg, IScriptEventArg
	{
		public TeamEntity team;

		public int TeamId;

		public int OldValue;

		public int Ap;

		public int Ap_Max;
	}
}
