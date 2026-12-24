namespace VGame.Battle.Model.EventDef
{
	public struct Evt_UI_NewbieGuide
	{
		public int GuideID;

		public System.Action CompleteCallback;

		public bool ForceTrigger;

		public bool ForceCallComplete;
	}
}
