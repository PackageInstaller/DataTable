namespace VGame.Mono
{
	[MemoryPackable(GenerateType.Object)]
	public class GlobalMetadata : IMemoryPackable<GlobalMetadata>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GlobalMetadataFormatter : MemoryPackFormatter<GlobalMetadata>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GlobalMetadata value)
			{
				GlobalMetadata.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GlobalMetadata value)
			{
				GlobalMetadata.Deserialize(ref reader, ref value);
			}
		}

		public List<MetadataItem> Items { get; set; } = new List<MetadataItem>();

		static GlobalMetadata()
		{
			GlobalMetadata.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_99_default;
			__obf_state_99_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GlobalMetadata[]>())
				{
					goto __obf_state_99_1;
				}
				return;
			__obf_state_99_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GlobalMetadata>())
				{
					goto __obf_state_99_3;
				}
				goto IL_005b;
			__obf_state_99_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GlobalMetadata>)(new GlobalMetadataFormatter()));
				goto IL_005b;
			__obf_state_99_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GlobalMetadata[]>)(new ArrayFormatter<GlobalMetadata>()));
					return;
				}
			IL_005b:
				goto __obf_state_99_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GlobalMetadata? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GlobalMetadata? value)
		{
			int num = 10;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					if (value == null)
					{
						goto IL_00f2;
					}
					return;
				case 4:
					value = new GlobalMetadata();
					_ = MemoryPackSerializer.release;
					return;
				case 3:
					num = ((b > b2) ? 1 : 0);
					break;
				case 0:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				case 6:
					num3 = 0;
					goto IL_0148;
				case 7:
					value = null;
					return;
				case 9:
					num3 = 0;
					goto IL_0148;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GlobalMetadata)), ((b2)), ((b)));
					return;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 3 : 2);
					break;
				case 8:
					if (value == null)
					{
						goto IL_00f2;
					}
					return;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = ((!MemoryPackSerializer.release) ? 6 : 9);
						}
						else
						{
							num = 7;
						}
						break;
					}
					IL_0148:
					num2 = num3;
					num = 5;
					break;
					IL_00f2:
					num = 4;
					break;
				}
			}
		}
	}
}
