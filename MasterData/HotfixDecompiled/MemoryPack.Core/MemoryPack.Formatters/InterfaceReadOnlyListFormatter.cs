namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class InterfaceReadOnlyListFormatter<T> : MemoryPackFormatter<IReadOnlyList<T?>>
	{
		static InterfaceReadOnlyListFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<List<T>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<T>());
			}
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref IReadOnlyList<T?>? value)
		{
			<InterfaceCollectionFormatters>F0628620B82DA3B77340F4406F0C7D58BD34A60BA3EA16ACDC80F776A58904FE2__InterfaceCollectionFormatterUtils.SerializeReadOnlyCollection<TBufferWriter, IReadOnlyList<T>, T>(ref writer, ref value);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref IReadOnlyList<T?>? value)
		{
			value = <InterfaceCollectionFormatters>F0628620B82DA3B77340F4406F0C7D58BD34A60BA3EA16ACDC80F776A58904FE2__InterfaceCollectionFormatterUtils.ReadList<T>(ref reader);
		}
	}
}
