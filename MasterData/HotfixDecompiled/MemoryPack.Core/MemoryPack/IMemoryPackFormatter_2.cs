namespace MemoryPack
{
	[Preserve]
	public interface IMemoryPackFormatter<T>
	{
		[Preserve]
		void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value) where TBufferWriter : class, IBufferWriter<byte>;

		[Preserve]
		void Deserialize(ref MemoryPackReader reader, scoped ref T? value);
	}
}
