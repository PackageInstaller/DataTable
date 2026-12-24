namespace VGame.Battle.Model.EventDef
{
	public struct Evt_EnterShowcasePVE
	{
		public int sceneId;

		public int seed;

		public cfg.DungeonConf.EDungeonType battleType;

		public string fakeSptName;

		public bool bNeedRecord;

		public bool bCloseAnimStream;

		public bool IsReconnect;

		public bool waitEntryConfirm;

		public string entryPanelName;

		public string stageTwoLoadingPanelName;
	}
}
