namespace VGame.Battle.Model.EventDef
{
	[ReplayAfterCatchUp]
	public struct Evt_SetGlobalTacticChangeStatus
	{
		public EGlobalTacticChangeStatus Status;

		public bool Timeout;
	}
}
