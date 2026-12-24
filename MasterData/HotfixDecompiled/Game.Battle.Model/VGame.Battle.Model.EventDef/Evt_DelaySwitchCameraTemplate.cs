namespace VGame.Battle.Model.EventDef
{
	public struct Evt_DelaySwitchCameraTemplate
	{
		public int UnitId;

		public int delayframe;

		public ECameraTemplateType templateType;

		public ECameraTargetType targetType;

		public bool bLockPriority;

		public int priority;
	}
}
