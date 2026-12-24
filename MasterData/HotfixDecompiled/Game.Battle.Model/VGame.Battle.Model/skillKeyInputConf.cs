namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct skillKeyInputConf : IMemoryPackable<skillKeyInputConf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class skillKeyInputConfFormatter : MemoryPackFormatter<skillKeyInputConf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref skillKeyInputConf value)
			{
				skillKeyInputConf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref skillKeyInputConf value)
			{
				skillKeyInputConf.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("value")]
		[MemoryPackOrder(0)]
		public int value;

		[fsSerializeAs("bEnemy")]
		[MemoryPackOrder(1)]
		public bool bEnemy;

		[fsSerializeAs("unitID")]
		[MemoryPackOrder(2)]
		public int unitID;

		static skillKeyInputConf()
		{
			skillKeyInputConf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2407_default;
			__obf_state_2407_0:
				if (!MemoryPackFormatterProvider.IsRegistered<skillKeyInputConf[]>())
				{
					goto __obf_state_2407_1;
				}
				return;
			__obf_state_2407_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<skillKeyInputConf>)(new skillKeyInputConfFormatter()));
				goto IL_004e;
			__obf_state_2407_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<skillKeyInputConf[]>)(new ArrayFormatter<skillKeyInputConf>()));
				return;
			__obf_state_2407_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<skillKeyInputConf>())
					{
						goto __obf_state_2407_3;
					}
					goto IL_004e;
				}
			IL_004e:
				goto __obf_state_2407_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref skillKeyInputConf value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref skillKeyInputConf value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<skillKeyInputConf>(out value);
		}
	}
}
