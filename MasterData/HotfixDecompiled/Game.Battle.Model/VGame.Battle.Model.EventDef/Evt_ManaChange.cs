namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ManaChange
	{
		public Entity entity;

		public int EntityId;

		public int EntityTeamId;

		public FP OldValue;

		public FP value;

		public FP value_Max;

		public bool ImmediatelyChange;
	}
}
