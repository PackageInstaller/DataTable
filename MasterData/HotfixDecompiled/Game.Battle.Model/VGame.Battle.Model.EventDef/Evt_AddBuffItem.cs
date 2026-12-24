namespace VGame.Battle.Model.EventDef
{
	public struct Evt_AddBuffItem
	{
		public Entity owner;

		public int OwnerId;

		public int OwnerTeamId;

		public long handler;

		public int SourceSkillId;

		public EPSkillSourceType SourceType;
	}
}
