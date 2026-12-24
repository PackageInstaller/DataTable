namespace VGame.Battle.Model.EventDef
{
	public struct Evt_EnterPVE
	{
		public int sceneId;

		public int seed;

		public EPreBattleType preBattleType;

		public cfg.DungeonConf.EDungeonType battleType;

		public string fakeSptName;

		public bool bNeedRecord;

		public bool bCloseAnimStream;

		public bool IsReconnect;
	}
}
