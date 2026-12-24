namespace VGame.Battle.Model.EventDef
{
	[Serializable]
	public struct Evt_FacePopup_Check
	{
		public cfg.NewbieGuideConf.EGuideType featureId;

		public System.Action closeCallback;

		public bool forceTrigger;
	}
}
