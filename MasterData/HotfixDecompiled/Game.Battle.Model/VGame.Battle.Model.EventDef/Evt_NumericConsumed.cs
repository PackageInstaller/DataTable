namespace VGame.Battle.Model.EventDef
{
	public struct Evt_NumericConsumed
	{
		public Entity Owner;

		public cfg.numeric.ENumericId NumericId;

		public FP Amount;
	}
}
