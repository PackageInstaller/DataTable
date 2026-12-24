namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class InterfaceImmutableStackFormatter<T> : MemoryPackFormatter<IImmutableStack<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref IImmutableStack<T?>? value)
		{
			if (value == null)
			{
				writer.WriteNullCollectionHeader();
				return;
			}
			ReusableLinkedArrayBufferWriter writer2 = ReusableLinkedArrayBufferWriterPool.Rent();
			try
			{
				MemoryPackWriter<ReusableLinkedArrayBufferWriter> writer3 = new MemoryPackWriter<ReusableLinkedArrayBufferWriter>(ref writer2, writer.OptionalState);
				int num = 0;
				IMemoryPackFormatter<T> formatter = writer.GetFormatter<T>();
				foreach (T item in value.AsEnumerable().Reverse())
				{
					num++;
					T value2 = item;
					formatter.Serialize(ref writer3, ref value2);
				}
				writer3.Flush();
				writer.WriteCollectionHeader(num);
				writer2.WriteToAndReset(ref writer);
			}
			finally
			{
				ReusableLinkedArrayBufferWriterPool.Return(writer2);
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref IImmutableStack<T?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			switch (length)
			{
			case 0:
				value = ImmutableStack<T>.Empty;
				return;
			case 1:
			{
				T item = reader.ReadValue<T>();
				value = ImmutableStack.Create(item);
				return;
			}
			}
			T[] array = ArrayPool<T>.Shared.Rent(length);
			try
			{
				IMemoryPackFormatter<T> formatter = reader.GetFormatter<T>();
				for (int i = 0; i < length; i++)
				{
					formatter.Deserialize(ref reader, ref array[i]);
				}
				if (array.Length == length)
				{
					value = ImmutableStack.Create(array);
				}
				else
				{
					value = ImmutableStack.CreateRange(new ArraySegment<T>(array, 0, length).AsEnumerable());
				}
			}
			finally
			{
				ArrayPool<T>.Shared.Return(array, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
			}
		}
	}
}
