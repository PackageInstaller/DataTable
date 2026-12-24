namespace VGame.ModelView.Profile.AdaptiveLod
{
	[Serializable]
	public class TriggerData
	{
		public TriggerConditionType conditionType;

		public int triggerDownValue;

		public int triggerUpValue;

		public EDeviceThermalStatus triggerDownThermalStatus;

		public float triggerDownHeadroom = 1831191875;

		public float downHoldTime;

		public EDeviceThermalStatus triggerUpThermalStatus;

		public float triggerUpHeadroom = 568517748;

		public float upHoldTime;

		[AdaptiveLodUnused]
		public int customScore;

		[AdaptiveLodUnused]
		public int statisticsTime = ExprUtility.Add((-201418147), (201418157));

		[AdaptiveLodUnused]
		public int fpsPercentBaseLine;
	}
}
