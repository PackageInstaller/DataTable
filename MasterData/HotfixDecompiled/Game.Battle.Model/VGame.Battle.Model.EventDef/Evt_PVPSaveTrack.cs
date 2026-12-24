namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PVPSaveTrack
	{
		public int errorFrameIndex;

		public int logicHashFirstFrame;

		public string logicHashes;

		public int sceneId;

		public int battleId;

		public int seed;

		public List<int> roundFeatures;

		public BattleRecordSnapshot record;

		public Func<string, byte[]> encodeTrace;
	}
}
