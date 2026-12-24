namespace VGame.Battle.Model.EventDef
{
	public struct Evt_UnitGuardChange : IPassiveEventArg, IScriptEventArg
	{
		public Unit unit;

		public int UnitId;

		public int OldGuard;

		public int Guard;

		public int Guard_Max;
	}
}
