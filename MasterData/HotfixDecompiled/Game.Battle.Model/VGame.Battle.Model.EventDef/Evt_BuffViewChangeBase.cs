namespace VGame.Battle.Model.EventDef
{
	public struct Evt_BuffViewChangeBase
	{
		public Entity owner;

		public int OwnerId;

		public int OwnerTeamId;

		public long handler;
	}
}
