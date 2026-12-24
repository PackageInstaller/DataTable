namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SetGoShowState_View
	{
		public int OwnerId;

		public int OwnerTeamId;

		public bool bShow;

		public bool IgnoreTS;

		public bool bIgnoreEff;
	}
}
