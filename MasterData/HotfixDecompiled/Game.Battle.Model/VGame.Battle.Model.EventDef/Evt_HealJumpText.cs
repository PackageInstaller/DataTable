namespace VGame.Battle.Model.EventDef
{
	public struct Evt_HealJumpText
	{
		public JumpTextType jumpTextType;

		public Unit Owner;

		public int OwnerId;

		public Unit Target;

		public int TargetId;

		public FP Value;

		public FP ModificationIndicator;

		public BattleModSources ModSources;
	}
}
