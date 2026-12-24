namespace VGame.UniScript.Impl
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct CancelInput : IMemoryPackable<CancelInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CancelInputFormatter : MemoryPackFormatter<CancelInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CancelInput value)
			{
				CancelInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CancelInput value)
			{
				CancelInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public EInputKey key;

		[fsSerializeAs("w")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		public FP randWeight;

		static CancelInput()
		{
			CancelInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CancelInput>)(new CancelInputFormatter()));
					goto IL_0047;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CancelInput>())
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CancelInput[]>)(new ArrayFormatter<CancelInput>()));
					break;
				case 0:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<CancelInput[]>())
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0047:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CancelInput value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CancelInput value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CancelInput>(out value);
		}
	}
}
