namespace VGame.Battle.Model.EventDef
{
	public struct Evt_OnPuppetLiveStateChange
	{
		public Unit owner;

		public Unit puppet;

		public bool bAlive;
	}
}
