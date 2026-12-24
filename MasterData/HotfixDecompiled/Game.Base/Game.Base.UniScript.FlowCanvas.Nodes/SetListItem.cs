namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class SetListItem<T> : CallableFunctionNode<List<T>, List<T>, int, T>, IMemoryPackable<SetListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetListItemFormatter : MemoryPackFormatter<SetListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetListItem<T> value)
			{
				SetListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SetListItem<T> value)
			{
				SetListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list, int index, T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E1((473692880), (index));
			}
			try
			{
				if (TraceRt.On)
				{
					TraceRt.WS((290277778));
				}
				list[index] = item;
			}
			catch (Exception ex)
			{
				Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Execution"), (((SimplexNode)(this)).parentNode));
			}
			return list;
		}

		static SetListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SetListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new SetListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SetListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SetListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetListItem<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? (0) : (0));
			if (b == b2)
			{
				if (value != null)
				{
					return;
				}
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetListItem<T>)), ((b2)), ((b)));
					return;
				}
				_ = value;
				if (b != 0)
				{
					_ = MemoryPackSerializer.release;
				}
				if (value != null)
				{
					return;
				}
			}
			value = new SetListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
