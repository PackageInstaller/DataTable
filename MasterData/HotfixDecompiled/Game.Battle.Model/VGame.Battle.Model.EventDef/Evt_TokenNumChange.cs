namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TokenNumChange
	{
		public Entity owner;

		public int OwnerId;

		public int OwnerTeamId;

		public cfg.token.ETokenType type;

		public int selfNum;

		public int teamNum;
	}
}
