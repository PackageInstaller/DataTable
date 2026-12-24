namespace MemoryPack.Compression
{
	public class BrotliCompressor : IBufferWriter<byte>, IDisposable
	{
		private ReusableLinkedArrayBufferWriter? bufferWriter;

		private readonly int quality;

		private readonly int window;

		public BrotliCompressor(CompressionLevel compressionLevel)
			: this(BrotliUtils.GetQualityFromCompressionLevel(compressionLevel))
		{
		}

		public BrotliCompressor(CompressionLevel compressionLevel, int window)
			: this(BrotliUtils.GetQualityFromCompressionLevel(compressionLevel), window)
		{
		}

		public BrotliCompressor(int quality = 1, int window = 22)
		{
			bufferWriter = ReusableLinkedArrayBufferWriterPool.Rent();
			this.quality = quality;
			this.window = window;
		}

		void IBufferWriter<byte>.Advance(int count)
		{
			ThrowIfDisposed();
			bufferWriter.Advance(count);
		}

		Memory<byte> IBufferWriter<byte>.GetMemory(int sizeHint)
		{
			ThrowIfDisposed();
			return bufferWriter.GetMemory(sizeHint);
		}

		Span<byte> IBufferWriter<byte>.GetSpan(int sizeHint)
		{
			ThrowIfDisposed();
			return bufferWriter.GetSpan(sizeHint);
		}

		public int GetMaxCompressedLength()
		{
			ThrowIfDisposed();
			return BrotliUtils.BrotliEncoderMaxCompressedSize(bufferWriter.TotalWritten);
		}

		public byte[] ToArray()
		{
			ThrowIfDisposed();
			using BrotliEncoder brotliEncoder = new BrotliEncoder(quality, window);
			int num = BrotliUtils.BrotliEncoderMaxCompressedSize(bufferWriter.TotalWritten);
			byte[] array = ArrayPool<byte>.Shared.Rent(num);
			try
			{
				int num2 = 0;
				Span<byte> destination = MemoryExtensions.AsSpan(array, 0, num);
				foreach (Memory<byte> item in bufferWriter)
				{
					OperationStatus operationStatus = brotliEncoder.Compress(item.Span, destination, out var bytesConsumed, out var bytesWritten, isFinalBlock: false);
					if (operationStatus != OperationStatus.Done)
					{
						MemoryPackSerializationException.ThrowCompressionFailed(operationStatus);
					}
					if (bytesConsumed != item.Span.Length)
					{
						MemoryPackSerializationException.ThrowCompressionFailed();
					}
					if (bytesWritten > 0)
					{
						destination = destination.Slice(bytesWritten);
						num2 += bytesWritten;
					}
				}
				brotliEncoder.Compress(ReadOnlySpan<byte>.Empty, destination, out var _, out var bytesWritten2, isFinalBlock: true);
				num2 += bytesWritten2;
				return MemoryExtensions.AsSpan(array, 0, num2).ToArray();
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(array);
			}
		}

		public void CopyTo<TBufferWriter>(in TBufferWriter destBufferWriter) where TBufferWriter : IBufferWriter<byte>
		{
			ThrowIfDisposed();
			BrotliEncoder encoder = new BrotliEncoder(quality, window);
			try
			{
				int num = 0;
				foreach (Memory<byte> item in bufferWriter)
				{
					num = CompressCore(ref encoder, item.Span, ref Unsafe.AsRef(in destBufferWriter), null, isFinalBlock: false);
				}
				int? initialLength = ((num == 0) ? ((int?)null) : new int?(num + 10));
				CompressCore(ref encoder, ReadOnlySpan<byte>.Empty, ref Unsafe.AsRef(in destBufferWriter), initialLength, isFinalBlock: true);
			}
			finally
			{
				encoder.Dispose();
			}
		}

		public async ValueTask CopyToAsync(Stream stream, int bufferSize = 65535, CancellationToken cancellationToken = default(CancellationToken))
		{
			ThrowIfDisposed();
			using BrotliEncoder encoder = new BrotliEncoder(quality, window);
			byte[] buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
			try
			{
				foreach (Memory<byte> item in bufferWriter)
				{
					Memory<byte> source = item;
					OperationStatus lastResult = OperationStatus.DestinationTooSmall;
					while (lastResult == OperationStatus.DestinationTooSmall)
					{
						lastResult = encoder.Compress(source.Span, buffer, out var bytesConsumed, out var bytesWritten, isFinalBlock: false);
						if (lastResult == OperationStatus.InvalidData)
						{
							MemoryPackSerializationException.ThrowCompressionFailed();
						}
						if (bytesWritten > 0)
						{
							await stream.WriteAsync(MemoryExtensions.AsMemory(buffer, 0, bytesWritten), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						}
						if (bytesConsumed > 0)
						{
							source = source.Slice(bytesConsumed);
						}
					}
				}
				OperationStatus finalStatus = OperationStatus.DestinationTooSmall;
				while (true)
				{
					switch (finalStatus)
					{
					case OperationStatus.DestinationTooSmall:
					{
						finalStatus = encoder.Compress(ReadOnlySpan<byte>.Empty, buffer, out var _, out var bytesWritten2, isFinalBlock: true);
						if (bytesWritten2 > 0)
						{
							await stream.WriteAsync(MemoryExtensions.AsMemory(buffer, 0, bytesWritten2), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						}
						break;
					}
					default:
						MemoryPackSerializationException.ThrowCompressionFailed(finalStatus);
						return;
					case OperationStatus.Done:
						return;
					}
				}
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(buffer);
			}
		}

		public void CopyTo<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> memoryPackWriter) where TBufferWriter : class, IBufferWriter<byte>
		{
			ThrowIfDisposed();
			BrotliEncoder encoder = new BrotliEncoder(quality, window);
			try
			{
				int num = 0;
				foreach (Memory<byte> item in bufferWriter)
				{
					Span<byte> span = item.Span;
					if (span.Length > 0)
					{
						num += CompressCore(ref encoder, span, ref memoryPackWriter, null, isFinalBlock: false);
					}
				}
				int value = BrotliUtils.BrotliEncoderMaxCompressedSize(num) - num;
				CompressCore(ref encoder, ReadOnlySpan<byte>.Empty, ref memoryPackWriter, value, isFinalBlock: true);
			}
			finally
			{
				encoder.Dispose();
			}
		}

		private static int CompressCore<TBufferWriter>(ref BrotliEncoder encoder, ReadOnlySpan<byte> source, ref TBufferWriter destBufferWriter, int? initialLength, bool isFinalBlock) where TBufferWriter : IBufferWriter<byte>
		{
			int num = 0;
			OperationStatus operationStatus = OperationStatus.DestinationTooSmall;
			while (operationStatus == OperationStatus.DestinationTooSmall)
			{
				Span<byte> span = destBufferWriter.GetSpan(initialLength ?? source.Length);
				operationStatus = encoder.Compress(source, span, out var bytesConsumed, out var bytesWritten, isFinalBlock);
				num += bytesConsumed;
				if (operationStatus == OperationStatus.InvalidData)
				{
					MemoryPackSerializationException.ThrowCompressionFailed();
				}
				if (bytesWritten > 0)
				{
					int count = bytesWritten;
					destBufferWriter.Advance(count);
					num = 0;
				}
				if (bytesConsumed > 0)
				{
					source = source.Slice(bytesConsumed);
				}
			}
			return num;
		}

		private static int CompressCore<TBufferWriter>(ref BrotliEncoder encoder, ReadOnlySpan<byte> source, ref MemoryPackWriter<TBufferWriter> destBufferWriter, int? initialLength, bool isFinalBlock) where TBufferWriter : class, IBufferWriter<byte>
		{
			int num = 0;
			OperationStatus operationStatus = OperationStatus.DestinationTooSmall;
			int sizeHint = initialLength ?? BrotliUtils.BrotliEncoderMaxCompressedSize(source.Length);
			while (operationStatus == OperationStatus.DestinationTooSmall)
			{
				Span<byte> destination = MemoryMarshal.CreateSpan(ref destBufferWriter.GetSpanReference(sizeHint), destBufferWriter.BufferLength);
				operationStatus = encoder.Compress(source, destination, out var bytesConsumed, out var bytesWritten, isFinalBlock);
				num += bytesWritten;
				if (operationStatus == OperationStatus.InvalidData)
				{
					MemoryPackSerializationException.ThrowCompressionFailed();
				}
				if (bytesWritten > 0)
				{
					destBufferWriter.Advance(bytesWritten);
				}
				if (bytesConsumed > 0)
				{
					source = source.Slice(bytesConsumed);
				}
			}
			return num;
		}

		public void Dispose()
		{
			if (bufferWriter != null)
			{
				bufferWriter.Reset();
				ReusableLinkedArrayBufferWriterPool.Return(bufferWriter);
				bufferWriter = null;
			}
		}

		private void ThrowIfDisposed()
		{
			if (bufferWriter == null)
			{
				throw new ObjectDisposedException(null);
			}
		}
	}
}
