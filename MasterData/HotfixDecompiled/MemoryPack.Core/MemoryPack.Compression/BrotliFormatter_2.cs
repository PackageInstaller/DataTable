namespace MemoryPack.Compression
{
	[Preserve]
	public sealed class BrotliFormatter<T> : MemoryPackFormatter<T>
	{
		internal const int DefaultDecompssionSizeLimit = 134217728;

		public static readonly BrotliFormatter Default = new BrotliFormatter();

		private readonly CompressionLevel compressionLevel;

		private readonly int window;

		public BrotliFormatter()
			: this(CompressionLevel.Fastest)
		{
		}

		public BrotliFormatter(CompressionLevel compressionLevel)
			: this(compressionLevel, 22)
		{
		}

		public BrotliFormatter(CompressionLevel compressionLevel, int window)
		{
			this.compressionLevel = compressionLevel;
			this.window = window;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value)
		{
			BrotliCompressor writer2 = new BrotliCompressor(compressionLevel, window);
			try
			{
				MemoryPackWriter<BrotliCompressor> memoryPackWriter = new MemoryPackWriter<BrotliCompressor>(ref writer2, writer.OptionalState);
				memoryPackWriter.WriteValue(in value);
				memoryPackWriter.Flush();
				writer2.CopyTo(ref writer);
			}
			finally
			{
				writer2.Dispose();
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref T? value)
		{
			using BrotliDecompressor brotliDecompressor = default;
			reader.GetRemainingSource(out var singleSource, out var remainingSource);
			int consumed;
			using MemoryPackReader memoryPackReader = new MemoryPackReader((singleSource.Length == 0) ? brotliDecompressor.Decompress(remainingSource, out consumed) : brotliDecompressor.Decompress(singleSource, out consumed), reader.OptionalState);
			memoryPackReader.ReadValue(ref value);
			reader.Advance(consumed);
		}
	}
}
