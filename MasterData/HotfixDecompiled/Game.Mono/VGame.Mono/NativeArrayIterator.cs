namespace VGame.Mono
{
	public struct NativeArrayIterator<T> where T : struct
	{
		public NativeArray<T> Array;

		public int Index;
	}
}
