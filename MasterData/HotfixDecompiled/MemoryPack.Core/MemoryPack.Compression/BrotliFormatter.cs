namespace MemoryPack.Compression
{
	[Preserve]
	public sealed class BrotliFormatter : MemoryPackFormatter<byte[]>
	{
		internal const int DefaultDecompssionSizeLimit = 134217728;

		public static readonly BrotliFormatter Default = new BrotliFormatter();

		private readonly CompressionLevel compressionLevel;

		private readonly int window;

		private readonly int decompressionSizeLimit;

		public BrotliFormatter()
			: this(CompressionLevel.Fastest)
		{
		}

		public BrotliFormatter(CompressionLevel compressionLevel)
			: this(compressionLevel, 22)
		{
		}

		public BrotliFormatter(CompressionLevel compressionLevel, int window)
			: this(compressionLevel, window, 134217728)
		{
		}

		public BrotliFormatter(CompressionLevel compressionLevel, int window, int decompressionSizeLimit)
		{
			this.compressionLevel = compressionLevel;
			this.window = window;
			this.decompressionSizeLimit = decompressionSizeLimit;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref byte[]? value)
		{
			if (value == null)
			{
				writer.WriteNullCollectionHeader();
				return;
			}
			if (value.Length == 0)
			{
				writer.WriteCollectionHeader(0);
				return;
			}
			int qualityFromCompressionLevel = BrotliUtils.GetQualityFromCompressionLevel(compressionLevel);
			BrotliEncoder brotliEncoder = new BrotliEncoder(qualityFromCompressionLevel, window);
			try
			{
				int num = BrotliUtils.BrotliEncoderMaxCompressedSize(value.Length);
				ref byte spanReference = ref writer.GetSpanReference(num + 8);
				OperationStatus operationStatus = brotliEncoder.Compress(destination: MemoryMarshal.CreateSpan(ref Unsafe.Add(ref spanReference, 8), num), source: MemoryExtensions.AsSpan(value), bytesConsumed: out var bytesConsumed, bytesWritten: out var bytesWritten, isFinalBlock: true);
				if (operationStatus != OperationStatus.Done)
				{
					MemoryPackSerializationException.ThrowCompressionFailed(operationStatus);
				}
				if (bytesConsumed != value.Length)
				{
					MemoryPackSerializationException.ThrowCompressionFailed();
				}
				Unsafe.WriteUnaligned(ref spanReference, value.Length);
				Unsafe.WriteUnaligned(ref Unsafe.Add(ref spanReference, 4), bytesWritten);
				writer.Advance(bytesWritten + 8);
			}
			finally
			{
				((IDisposable)brotliEncoder/*cast due to constrained. prefix*/).Dispose();
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref byte[]? value)
		{
			int num = reader.ReadUnmanaged<int>();
			reader.DangerousReadUnmanagedSpanView<byte>(out var isNull, out var view);
			if (isNull)
			{
				value = null;
				return;
			}
			if (view.Length == 0)
			{
				value = Array.Empty<byte>();
				return;
			}
			if (decompressionSizeLimit < num)
			{
				MemoryPackSerializationException.ThrowDecompressionSizeLimitExceeded(decompressionSizeLimit, num);
			}
			if (value == null || value.Length != num)
			{
				value = new byte[num];
			}
			using BrotliDecoder brotliDecoder = default;
			OperationStatus operationStatus = brotliDecoder.Decompress(view, value, out var bytesConsumed, out var bytesWritten);
			if (operationStatus != OperationStatus.Done)
			{
				MemoryPackSerializationException.ThrowCompressionFailed(operationStatus);
			}
			if (bytesConsumed != view.Length || bytesWritten != value.Length)
			{
				MemoryPackSerializationException.ThrowCompressionFailed();
			}
		}
	}
}
