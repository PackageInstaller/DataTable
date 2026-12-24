namespace VGame.Battle.Model
{
	public readonly struct BattleWorkerCommand(long sequence, BattleWorkerCommandKind kind, int frameIndex, BattleInputFrame inputFrame, bool advanceFrame, long sessionId = 0L, long externalTimeScaleRaw = 4294967296L, bool countRoundTick = true)
	{
		public long Sequence { get; } = sequence;

		public BattleWorkerCommandKind Kind { get; } = kind;

		public int FrameIndex { get; } = frameIndex;

		public BattleInputFrame InputFrame { get; } = inputFrame;

		public bool AdvanceFrame { get; } = advanceFrame;

		public long SessionId { get; } = sessionId;

		public long ExternalTimeScaleRaw { get; } = externalTimeScaleRaw;

		public bool CountRoundTick { get; } = countRoundTick;
	}
}
