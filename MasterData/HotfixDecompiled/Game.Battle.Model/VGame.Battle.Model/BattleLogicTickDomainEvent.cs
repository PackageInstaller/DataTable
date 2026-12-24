namespace VGame.Battle.Model
{
	public readonly struct BattleLogicTickDomainEvent(long tick, int frameIndex, bool completed)
	{
		public long Tick { get; } = tick;

		public int FrameIndex { get; } = frameIndex;

		public bool Completed { get; } = completed;
	}
}
