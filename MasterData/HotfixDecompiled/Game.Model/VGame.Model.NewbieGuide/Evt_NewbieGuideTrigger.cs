namespace VGame.Model.NewbieGuide
{
	public struct Evt_NewbieGuideTrigger
	{
		public EGuideTriggerType Type;

		public GuideTriggerArgs Args;

		public System.Action CompleteCallback;

		public bool ForceTrigger;

		public bool ForceCallComplete;

		public Func<bool> TriggerAliveChecker;

		public bool IsReplay;
	}
}
