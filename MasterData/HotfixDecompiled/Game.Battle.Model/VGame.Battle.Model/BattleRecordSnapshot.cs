namespace VGame.Battle.Model
{
	public sealed class BattleRecordSnapshot
	{
		public int frameIndex;

		public int winGroup;

		public ulong hash;

		public bool isFinal;

		public List<SyncFrame> frames;

		public List<DungeonFrameHash> frameHashes;
	}
}
