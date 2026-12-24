namespace MemoryPack
{
	public sealed class BrotliFormatterAttribute<T> : MemoryPackCustomFormatterAttribute<BrotliFormatter<T>, T>
	{
		public CompressionLevel CompressionLevel { get; }

		public int Window { get; }

		public BrotliFormatterAttribute(CompressionLevel compressionLevel = CompressionLevel.Fastest, int window = 22)
		{
			CompressionLevel = compressionLevel;
			Window = window;
		}

		public override BrotliFormatter<T> GetFormatter()
		{
			return new BrotliFormatter<T>(CompressionLevel, Window);
		}
	}
}
