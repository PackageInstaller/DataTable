namespace MemoryPack
{
	public sealed class MemoryPoolFormatterAttribute<T> : MemoryPackCustomFormatterAttribute<MemoryPoolFormatter<T>, Memory<T?>>
	{
		private static readonly MemoryPoolFormatter<T> formatter = new MemoryPoolFormatter<T>();

		public override MemoryPoolFormatter<T> GetFormatter()
		{
			return formatter;
		}
	}
}
