namespace VGame.Battle.Model
{
	public readonly struct BattleInputCommand(long sequence, int frameIndex, int commandIndex, int vkey, int playerId, int clientFrameId, int[] arguments)
	{
		public long Sequence { get; } = sequence;

		public int FrameIndex { get; } = frameIndex;

		public int CommandIndex { get; } = commandIndex;

		public int VKey { get; } = vkey;

		public int PlayerId { get; } = playerId;

		public int ClientFrameId { get; } = clientFrameId;

		public int[] Arguments { get; } = arguments;
	}
}
