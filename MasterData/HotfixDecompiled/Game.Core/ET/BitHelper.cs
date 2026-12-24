namespace ET
{
	internal ref struct BitHelper
	{
		private const int IntSize = 32;

		private readonly Span<int> _span;

		internal BitHelper(Span<int> span, bool clear)
		{
			if (clear)
			{
				span.Clear();
			}
			_span = span;
		}

		internal void MarkBit(int bitPosition)
		{
			if (WrappersManagerImpl.IsPatched(126))
			{
				WrappersManagerImpl.GetPatch(126).__Gen_Wrap_65(ref this, bitPosition);
				return;
			}
			uint num = (uint)bitPosition / 32u;
			Span<int> span = _span;
			if (num < (uint)span.Length)
			{
				span[(int)num] |= 1 << (int)((uint)bitPosition % 32u);
			}
		}

		internal bool IsMarked(int bitPosition)
		{
			if (WrappersManagerImpl.IsPatched(127))
			{
				return WrappersManagerImpl.GetPatch(127).__Gen_Wrap_66(ref this, bitPosition);
			}
			uint num = (uint)bitPosition / 32u;
			Span<int> span = _span;
			if (num < (uint)span.Length)
			{
				return (span[(int)num] & (1 << (int)((uint)bitPosition % 32u))) != 0;
			}
			return false;
		}

		internal static int ToIntArrayLength(int n)
		{
			if (WrappersManagerImpl.IsPatched(128))
			{
				return WrappersManagerImpl.GetPatch(128).__Gen_Wrap_67(n);
			}
			if (n <= 0)
			{
				return 0;
			}
			return (n - 1) / 32 + 1;
		}
	}
}
