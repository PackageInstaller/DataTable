namespace MemoryPack
{
	public sealed class BrotliFormatterAttribute : MemoryPackCustomFormatterAttribute<BrotliFormatter, byte[]>
	{
		public CompressionLevel CompressionLevel { get; }

		public int Window { get; }

		public int DecompressionSizeLimit { get; }

		public BrotliFormatterAttribute(CompressionLevel compressionLevel = CompressionLevel.Fastest, int window = 22, int decompressionSizeLimit = 134217728)
		{
			CompressionLevel = compressionLevel;
			Window = window;
			DecompressionSizeLimit = decompressionSizeLimit;
		}

		public override BrotliFormatter GetFormatter()
		{
			return new BrotliFormatter(CompressionLevel, Window, DecompressionSizeLimit);
		}
	}
}
