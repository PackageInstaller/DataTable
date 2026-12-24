namespace VGame.Battle.Model
{
	public readonly struct BattleWorkerSnapshot(long commandSequence, int frameIndex, int roundBattleTick, int winGroup, int tacticChangeIndex, bool roundBegin, bool controlBegin, long sessionId = 0L)
	{
		public long CommandSequence { get; } = commandSequence;

		public int FrameIndex { get; } = frameIndex;

		public int RoundBattleTick { get; } = roundBattleTick;

		public int WinGroup { get; } = winGroup;

		public int TacticChangeIndex { get; } = tacticChangeIndex;

		public bool RoundBegin { get; } = roundBegin;

		public bool ControlBegin { get; } = controlBegin;

		public long SessionId { get; } = sessionId;

		public bool IsValid { get; } = (byte)(1) != 0;

		public unsafe BattleWorkerSnapshot WithSessionId(long sessionId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return this;
				case 1:
					return new BattleWorkerSnapshot(((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->CommandSequence, ((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->FrameIndex, ((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->RoundBattleTick, ((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WinGroup, ((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->TacticChangeIndex, ((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->RoundBegin, ((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->ControlBegin, sessionId);
				}
				num = ((((BattleWorkerSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->SessionId == sessionId) ? 2 : 1);
			}
		}
	}
}
