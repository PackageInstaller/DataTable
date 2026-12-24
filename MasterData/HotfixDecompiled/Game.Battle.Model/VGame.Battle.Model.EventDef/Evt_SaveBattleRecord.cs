namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SaveBattleRecord
	{
		public int currentFrame;

		public List<SyncFrame> frames;

		public int winGroup;

		public ulong productHash;

		public List<DungeonFrameHash> frameHashes;

		public string fix;

		public bool keepForFeedback;

		public bool nameWithoutTime;
	}
}
