public static class XArrayPool
{
	public static void Free<T>(this T[] array)
	{
		FixedArrPool<T>.Free(array);
	}
}
