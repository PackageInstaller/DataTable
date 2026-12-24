namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class BigIntegerFormatter : MemoryPackFormatter<BigInteger>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref BigInteger value)
		{
			Span<byte> destination = stackalloc byte[255];
			if (value.TryWriteBytes(destination, out var bytesWritten))
			{
				writer.WriteUnmanagedSpan(destination.Slice(bytesWritten));
				return;
			}
			byte[] value2 = value.ToByteArray();
			writer.WriteUnmanagedArray(value2);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref BigInteger value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = default;
				return;
			}
			value = new BigInteger(MemoryMarshal.CreateReadOnlySpan(ref reader.GetSpanReference(length), length));
			reader.Advance(length);
		}
	}
}
