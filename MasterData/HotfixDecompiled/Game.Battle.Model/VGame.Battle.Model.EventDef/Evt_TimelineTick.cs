namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TimelineTick
	{
		public Unit unit;

		public int UnitId;

		public Timeline timeline;

		public bool changeFrame;

		public FP presentationTime;

		public FP logicFixedTime;

		public string OverrideEffectJsonPath;

		public bool CutBlend;
	}
}
