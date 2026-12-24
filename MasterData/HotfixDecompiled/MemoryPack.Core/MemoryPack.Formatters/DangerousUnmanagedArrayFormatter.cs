namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class DangerousUnmanagedArrayFormatter<T> : MemoryPackFormatter<T[]>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T[]? value)
		{
			writer.DangerousWriteUnmanagedArray(value);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref T[]? value)
		{
			reader.DangerousReadUnmanagedArray(ref value);
		}
	}
}
