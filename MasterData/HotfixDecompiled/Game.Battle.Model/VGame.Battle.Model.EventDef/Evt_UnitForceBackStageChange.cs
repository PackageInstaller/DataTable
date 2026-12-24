namespace VGame.Battle.Model.EventDef
{
	public struct Evt_UnitForceBackStageChange : IPassiveEventArg, IScriptEventArg
	{
		public Unit unit;

		public int UnitId;

		public int OldValue;

		public int NewValue;

		public EBuffUIViewType UIViewType;
	}
}
