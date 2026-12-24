namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct CameraInputConf : IMemoryPackable<CameraInputConf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CameraInputConfFormatter : MemoryPackFormatter<CameraInputConf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CameraInputConf value)
			{
				CameraInputConf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CameraInputConf value)
			{
				CameraInputConf.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cam")]
		[MemoryPackOrder(0)]
		public int cam;

		[fsSerializeAs("target")]
		[MemoryPackOrder(1)]
		public int target;

		static CameraInputConf()
		{
			CameraInputConf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2408_default;
			__obf_state_2408_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CameraInputConf[]>)(new ArrayFormatter<CameraInputConf>()));
				return;
			__obf_state_2408_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CameraInputConf>())
				{
					goto __obf_state_2408_2;
				}
				goto IL_001e;
			__obf_state_2408_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CameraInputConf[]>())
				{
					goto __obf_state_2408_1;
				}
				return;
			__obf_state_2408_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CameraInputConf>)(new CameraInputConfFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_2408_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CameraInputConf value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CameraInputConf value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CameraInputConf>(out value);
		}
	}
}
