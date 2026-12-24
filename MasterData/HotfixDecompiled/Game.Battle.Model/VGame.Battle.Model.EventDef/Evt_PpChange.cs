namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PpChange
	{
		public Entity entity;

		public int EntityId;

		public int EntityTeamId;

		public FP OldValue;

		public FP Pp;

		public FP Pp_Max;

		public bool ImmediatelyChange;
	}
}
