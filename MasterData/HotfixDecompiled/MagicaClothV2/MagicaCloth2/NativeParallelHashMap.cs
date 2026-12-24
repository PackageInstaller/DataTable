namespace MagicaCloth2
{
	public static class NativeParallelHashMap
	{
		public static void MC2DisposeSafe<TKey, TValue>(this ref NativeParallelHashMap<TKey, TValue> map) where TKey : struct, IEquatable<TKey> where TValue : struct, IEquatable<TValue>
		{
			if (map.IsCreated)
			{
				map.Dispose();
			}
		}
	}
}
