namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class TupleFormatter<T1, T2> : MemoryPackFormatter<Tuple<T1?, T2?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Tuple<T1?, T2?>? value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			writer.WriteObjectHeader(2);
			writer.WriteValue<T1>(value.Item1);
			writer.WriteValue<T2>(value.Item2);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref Tuple<T1?, T2?>? value)
		{
			if (!reader.TryReadObjectHeader(out var memberCount))
			{
				value = null;
				return;
			}
			if (memberCount != 2)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(2, memberCount);
			}
			value = new Tuple<T1, T2>(reader.ReadValue<T1>(), reader.ReadValue<T2>());
		}
	}
}
