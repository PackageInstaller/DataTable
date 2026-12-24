namespace MemoryPack
{
	public sealed class ReadOnlyMemoryPoolFormatterAttribute<T> : MemoryPackCustomFormatterAttribute<ReadOnlyMemoryPoolFormatter<T>, ReadOnlyMemory<T?>>
	{
		private static readonly ReadOnlyMemoryPoolFormatter<T> formatter = new ReadOnlyMemoryPoolFormatter<T>();

		public override ReadOnlyMemoryPoolFormatter<T> GetFormatter()
		{
			return formatter;
		}
	}
}
