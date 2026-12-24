namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class BrotliStringFormatter : MemoryPackFormatter<string>
	{
		[ThreadStatic]
		private static StrongBox<int>? threadStaticConsumedBox;

		internal const int DefaultDecompssionSizeLimit = 134217728;

		public static readonly BrotliStringFormatter Default = new BrotliStringFormatter();

		private readonly CompressionLevel compressionLevel;

		private readonly int window;

		private readonly int decompressionSizeLimit;

		public BrotliStringFormatter()
			: this(CompressionLevel.Fastest)
		{
		}

		public BrotliStringFormatter(CompressionLevel compressionLevel)
			: this(compressionLevel, 22)
		{
			this.compressionLevel = compressionLevel;
		}

		public BrotliStringFormatter(CompressionLevel compressionLevel, int window)
			: this(compressionLevel, window, 134217728)
		{
		}

		public BrotliStringFormatter(CompressionLevel compressionLevel, int window, int decompressionSizeLimit)
		{
			this.compressionLevel = compressionLevel;
			this.window = window;
			this.decompressionSizeLimit = decompressionSizeLimit;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref string? value)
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
				int num = value.Length * 2;
				int num2 = BrotliUtils.BrotliEncoderMaxCompressedSize(num);
				ref byte spanReference = ref writer.GetSpanReference(num2 + 4);
				OperationStatus operationStatus = brotliEncoder.Compress(destination: MemoryMarshal.CreateSpan(ref Unsafe.Add(ref spanReference, 4), num2), source: MemoryMarshal.AsBytes<char>(value), bytesConsumed: out var bytesConsumed, bytesWritten: out var bytesWritten, isFinalBlock: true);
				if (operationStatus != OperationStatus.Done)
				{
					MemoryPackSerializationException.ThrowCompressionFailed(operationStatus);
				}
				if (bytesConsumed != num)
				{
					MemoryPackSerializationException.ThrowCompressionFailed();
				}
				Unsafe.WriteUnaligned(ref spanReference, value.Length);
				writer.Advance(bytesWritten + 4);
			}
			finally
			{
				((IDisposable)brotliEncoder/*cast due to constrained. prefix*/).Dispose();
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, scoped ref string? value)
		{
			if (!reader.DangerousTryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			if (length == 0)
			{
				value = "";
				return;
			}
			int num = length * 2;
			if (decompressionSizeLimit < num)
			{
				MemoryPackSerializationException.ThrowDecompressionSizeLimitExceeded(decompressionSizeLimit, num);
			}
			reader.GetRemainingSource(out var singleSource, out var remainingSource);
			StrongBox<int> strongBox = threadStaticConsumedBox;
			if (strongBox == null)
			{
				strongBox = (threadStaticConsumedBox = new StrongBox<int>());
			}
			else
			{
				strongBox.Value = 0;
			}
			if (singleSource.Length != 0)
			{
				fixed (byte* ptr = singleSource)
				{
					value = string.Create(length, ((IntPtr)ptr, singleSource.Length, num, strongBox), (Span<char> stringSpan, (IntPtr, int Length, int byteLength, StrongBox<int> consumedBox) state) =>
					{
						Span<byte> span = MemoryMarshal.CreateSpan(ref Unsafe.AsRef<byte>((void*)state.Item1), state.Length);
						Span<byte> destination = MemoryMarshal.AsBytes(stringSpan);
						using BrotliDecoder brotliDecoder = default;
						OperationStatus operationStatus = brotliDecoder.Decompress(span, destination, out var bytesConsumed, out var bytesWritten);
						if (operationStatus != OperationStatus.Done)
						{
							MemoryPackSerializationException.ThrowCompressionFailed(operationStatus);
						}
						if (bytesWritten != state.byteLength)
						{
							MemoryPackSerializationException.ThrowCompressionFailed();
						}
						state.consumedBox.Value = bytesConsumed;
					});
					reader.Advance(strongBox.Value);
				}
				return;
			}
			value = string.Create(length, (remainingSource, remainingSource.Length, num, strongBox), (Span<char> stringSpan, (ReadOnlySequence<byte> remainingSource, long Length, int byteLength, StrongBox<int> consumedBox) state) =>
			{
				Span<byte> destination = MemoryMarshal.AsBytes(stringSpan);
				using BrotliDecoder brotliDecoder = default;
				int num2 = 0;
				OperationStatus operationStatus = OperationStatus.DestinationTooSmall;
				foreach (ReadOnlyMemory<byte> item in state.remainingSource)
				{
					operationStatus = brotliDecoder.Decompress(item.Span, destination, out var bytesConsumed, out var bytesWritten);
					num2 += bytesConsumed;
					destination = destination.Slice(bytesWritten);
					if (operationStatus == OperationStatus.Done)
					{
						break;
					}
				}
				if (operationStatus != OperationStatus.Done)
				{
					MemoryPackSerializationException.ThrowCompressionFailed(operationStatus);
				}
				state.consumedBox.Value = num2;
			});
			reader.Advance(strongBox.Value);
		}
	}
}
