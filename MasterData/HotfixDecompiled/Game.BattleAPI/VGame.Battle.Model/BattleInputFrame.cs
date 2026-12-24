namespace VGame.Battle.Model
{
	public readonly struct BattleInputFrame(long sequence, int frameIndex, BattleInputCommand[] commands)
	{
		public long Sequence { get; } = sequence;

		public int FrameIndex { get; } = frameIndex;

		public BattleInputCommand[] Commands { get; } = commands;
	}
}
