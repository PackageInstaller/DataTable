namespace VGame.Battle.Model.EventDef
{
	public struct Evt_DamageShareHud
	{
		public TeamEntity Team;

		public int TeamId;

		public bool HpReduced;

		public bool GuardReduced;
	}
}
