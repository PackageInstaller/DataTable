namespace Spine.Unity
{
	public struct CoroutineIterator
	{
		private readonly uint state;

		private const uint DoneState = uint.MaxValue;

		public static readonly CoroutineIterator Done = new CoroutineIterator(uint.MaxValue);

		public bool IsDone => state == uint.MaxValue;

		public bool IsInitialState => state == 0;

		public CoroutineIterator(uint state = 0u)
		{
			this.state = state;
		}

		public uint State(uint mask)
		{
			return state & mask;
		}

		public CoroutineIterator NextState()
		{
			return new CoroutineIterator(state + 1);
		}

		public CoroutineIterator YieldReturnAtState(uint callerState, uint mask)
		{
			return new CoroutineIterator((state & ~mask) | callerState);
		}

		public CoroutineIterator ToNestedCall(int numCallerMaskBits)
		{
			return new CoroutineIterator(state >> numCallerMaskBits);
		}

		public CoroutineIterator FromNestedCall(uint callerState, int numCallerMaskBits)
		{
			return new CoroutineIterator((state << numCallerMaskBits) | callerState);
		}
	}
}
