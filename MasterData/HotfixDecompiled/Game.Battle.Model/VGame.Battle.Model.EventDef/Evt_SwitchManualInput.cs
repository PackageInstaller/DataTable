namespace VGame.Battle.Model.EventDef
{
	[ReplayAfterCatchUp]
	public struct Evt_SwitchManualInput
	{
		public int TeamId;

		public bool Enabled;

		public bool IsPlayer;

		public bool InputOnly;
	}
}
