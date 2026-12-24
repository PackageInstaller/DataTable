namespace VGame.UniScript.Impl
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct TKeyInput : IMemoryPackable<TKeyInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TKeyInputFormatter : MemoryPackFormatter<TKeyInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TKeyInput value)
			{
				TKeyInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TKeyInput value)
			{
				TKeyInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("key")]
		[MemoryPackOrder(0)]
		public EInputKey key;

		[fsSerializeAs("invert")]
		[MemoryPackOrder(1)]
		public bool invert;

		[fsSerializeAs("fsmStateChange")]
		[MemoryPackOrder(2)]
		public bool fsmStateChange;

		static TKeyInput()
		{
			TKeyInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2349_default;
			__obf_state_2349_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TKeyInput>())
				{
					goto __obf_state_2349_2;
				}
				goto IL_0063;
			__obf_state_2349_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TKeyInput[]>)(new ArrayFormatter<TKeyInput>()));
				goto IL_004d;
			__obf_state_2349_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TKeyInput[]>())
				{
					goto __obf_state_2349_5;
				}
				goto IL_004d;
			__obf_state_2349_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TKeyInput>)(new TKeyInputFormatter()));
				goto IL_0063;
			__obf_state_2349_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2349_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
					{
						goto __obf_state_2349_1;
					}
					return;
				}
			IL_0063:
				goto __obf_state_2349_0;
			IL_004d:
				goto __obf_state_2349_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TKeyInput value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TKeyInput value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TKeyInput>(out value);
		}
	}
}
