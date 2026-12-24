namespace MagicaCloth2
{
	internal static class NativeReferenceExtensions
	{
		[MethodImpl((MethodImplOptions)256)]
		public unsafe static int MC2InterlockedStartIndex(this ref NativeReference<int> counter, int dataCount)
		{
			if (WrappersManagerImpl.IsPatched(44))
			{
				return WrappersManagerImpl.GetPatch(44).__Gen_Wrap_25(ref counter, dataCount);
			}
			int* unsafePtr = (int*)counter.GetUnsafePtr();
			return Interlocked.Add(ref *unsafePtr, dataCount) - dataCount;
		}
	}
}
