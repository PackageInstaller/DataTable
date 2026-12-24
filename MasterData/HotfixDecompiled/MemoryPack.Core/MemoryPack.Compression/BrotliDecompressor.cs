namespace MemoryPack.Compression
{
	public struct BrotliDecompressor : IDisposable
	{
		private ReusableReadOnlySequenceBuilder? sequenceBuilder;

		public ReadOnlySequence<byte> Decompress(ReadOnlySpan<byte> compressedSpan)
		{
			int consumed;
			return Decompress(compressedSpan, out consumed);
		}

		public ReadOnlySequence<byte> Decompress(ReadOnlySpan<byte> compressedSpan, out int consumed)
		{
			if (sequenceBuilder != null)
			{
				MemoryPackSerializationException.ThrowAlreadyDecompressed();
			}
			sequenceBuilder = ReusableReadOnlySequenceBuilderPool.Rent();
			BrotliDecoder decoder = default;
			try
			{
				OperationStatus status = OperationStatus.DestinationTooSmall;
				DecompressCore(ref status, ref decoder, compressedSpan, out consumed);
				if (status == OperationStatus.NeedMoreData)
				{
					MemoryPackSerializationException.ThrowCompressionFailed(status);
				}
			}
			finally
			{
				decoder.Dispose();
			}
			return sequenceBuilder.Build();
		}

		public ReadOnlySequence<byte> Decompress(ReadOnlySequence<byte> compressedSequence)
		{
			int consumed;
			return Decompress(compressedSequence, out consumed);
		}

		public ReadOnlySequence<byte> Decompress(ReadOnlySequence<byte> compressedSequence, out int consumed)
		{
			if (sequenceBuilder != null)
			{
				MemoryPackSerializationException.ThrowAlreadyDecompressed();
			}
			sequenceBuilder = ReusableReadOnlySequenceBuilderPool.Rent();
			BrotliDecoder decoder = default;
			try
			{
				OperationStatus status = OperationStatus.DestinationTooSmall;
				consumed = 0;
				foreach (ReadOnlyMemory<byte> item in compressedSequence)
				{
					DecompressCore(ref status, ref decoder, item.Span, out var consumed2);
					consumed += consumed2;
				}
				if (status == OperationStatus.NeedMoreData)
				{
					MemoryPackSerializationException.ThrowCompressionFailed(status);
				}
			}
			finally
			{
				decoder.Dispose();
			}
			return sequenceBuilder.Build();
		}

		private void DecompressCore(ref OperationStatus status, ref BrotliDecoder decoder, ReadOnlySpan<byte> source, out int consumed)
		{
			consumed = 0;
			byte[] array = null;
			status = OperationStatus.DestinationTooSmall;
			int num = source.Length;
			while (status == OperationStatus.DestinationTooSmall)
			{
				if (array == null)
				{
					num = GetDoubleCapacity(num);
					array = ArrayPool<byte>.Shared.Rent(num);
				}
				status = decoder.Decompress(source, array, out var bytesConsumed, out var bytesWritten);
				consumed += bytesConsumed;
				if (status == OperationStatus.InvalidData)
				{
					MemoryPackSerializationException.ThrowCompressionFailed(status);
				}
				if (status == OperationStatus.NeedMoreData)
				{
					if (bytesWritten > 0)
					{
						sequenceBuilder.Add(MemoryExtensions.AsMemory(array, 0, bytesWritten), returnToPool: true);
					}
					if (bytesConsumed > 0)
					{
						source = source.Slice(bytesConsumed);
					}
					if (source.Length != 0)
					{
						MemoryPackSerializationException.ThrowCompressionFailed();
					}
					break;
				}
				if (bytesConsumed > 0)
				{
					source = source.Slice(bytesConsumed);
				}
				if (bytesWritten > 0)
				{
					sequenceBuilder.Add(MemoryExtensions.AsMemory(array, 0, bytesWritten), returnToPool: true);
					array = null;
				}
			}
		}

		public void Dispose()
		{
			if (sequenceBuilder != null)
			{
				ReusableReadOnlySequenceBuilderPool.Return(sequenceBuilder);
				sequenceBuilder = null;
			}
		}

		private int GetDoubleCapacity(int length)
		{
			int num = length * 2;
			if ((uint)num > 2147483647u)
			{
				num = int.MaxValue;
			}
			return Math.Max(num, 4096);
		}
	}
}
