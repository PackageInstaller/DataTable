namespace VGame.UniScript.Impl
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct TInputListen : IMemoryPackable<TInputListen>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TInputListenFormatter : MemoryPackFormatter<TInputListen>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TInputListen value)
			{
				TInputListen.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TInputListen value)
			{
				TInputListen.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("key")]
		[MemoryPackOrder(0)]
		public EInputKey key;

		[fsSerializeAs("tap")]
		[MemoryPackOrder(1)]
		public bool tap;

		[fsSerializeAs("hold")]
		[MemoryPackOrder(2)]
		public bool hold;

		static TInputListen()
		{
			TInputListen.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2050_default;
			__obf_state_2050_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TInputListen>)(new TInputListenFormatter()));
				goto IL_0037;
			__obf_state_2050_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TInputListen>())
				{
					goto __obf_state_2050_0;
				}
				goto IL_0037;
			__obf_state_2050_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2050_1;
				}
				return;
			__obf_state_2050_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TInputListen[]>)(new ArrayFormatter<TInputListen>()));
				goto IL_005d;
			__obf_state_2050_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TInputListen[]>())
				{
					goto __obf_state_2050_5;
				}
				goto IL_005d;
			__obf_state_2050_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
					return;
				}
			IL_0037:
				goto __obf_state_2050_4;
			IL_005d:
				goto __obf_state_2050_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TInputListen value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TInputListen value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TInputListen>(out value);
		}
	}
}
