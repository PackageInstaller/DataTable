namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class InterfaceListFormatter<T> : MemoryPackFormatter<IList<T?>>
	{
		static InterfaceListFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<List<T>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<T>());
			}
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref IList<T?>? value)
		{
			<InterfaceCollectionFormatters>F0628620B82DA3B77340F4406F0C7D58BD34A60BA3EA16ACDC80F776A58904FE2__InterfaceCollectionFormatterUtils.SerializeCollection<TBufferWriter, IList<T>, T>(ref writer, ref value);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref IList<T?>? value)
		{
			value = <InterfaceCollectionFormatters>F0628620B82DA3B77340F4406F0C7D58BD34A60BA3EA16ACDC80F776A58904FE2__InterfaceCollectionFormatterUtils.ReadList<T>(ref reader);
		}
	}
}
