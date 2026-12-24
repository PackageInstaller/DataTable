namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class TupleFormatter<T1> : MemoryPackFormatter<Tuple<T1?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Tuple<T1?>? value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			writer.WriteObjectHeader(1);
			writer.WriteValue<T1>(value.Item1);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref Tuple<T1?>? value)
		{
			if (!reader.TryReadObjectHeader(out var memberCount))
			{
				value = null;
				return;
			}
			if (memberCount != 1)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(1, memberCount);
			}
			value = new Tuple<T1>(reader.ReadValue<T1>());
		}
	}
}
