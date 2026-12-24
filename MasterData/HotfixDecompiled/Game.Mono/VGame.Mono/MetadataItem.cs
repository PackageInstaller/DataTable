namespace VGame.Mono
{
	[MemoryPackable(GenerateType.Object)]
	public class MetadataItem : IMemoryPackable<MetadataItem>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MetadataItemFormatter : MemoryPackFormatter<MetadataItem>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MetadataItem value)
			{
				MetadataItem.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MetadataItem value)
			{
				MetadataItem.Deserialize(ref reader, ref value);
			}
		}

		public string TypeName { get; set; }

		public string Key { get; set; }

		public int Size { get; set; }

		public StoragePriority Priority { get; set; }

		public DateTime LastAccessTime { get; set; }

		static MetadataItem()
		{
			MetadataItem.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_100_default;
			__obf_state_100_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MetadataItem>)(new MetadataItemFormatter()));
				goto IL_0074;
			__obf_state_100_0:
				if (!MemoryPackFormatterProvider.IsRegistered<MetadataItem[]>())
				{
					goto __obf_state_100_1;
				}
				return;
			__obf_state_100_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MetadataItem>())
				{
					goto __obf_state_100_3;
				}
				goto IL_0074;
			__obf_state_100_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MetadataItem[]>)(new ArrayFormatter<MetadataItem>()));
					return;
				}
			IL_0074:
				goto __obf_state_100_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MetadataItem? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)ExprUtility.Multiply((-1691519837), (0)));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MetadataItem? value)
		{
			int num = 1;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					num2 = 0;
					goto IL_013f;
				case 4:
					num = ((b <= b2) ? 5 : 6);
					break;
				case 8:
					if (value == null)
					{
						goto IL_00c5;
					}
					return;
				case 10:
					if (value == null)
					{
						goto IL_00c5;
					}
					return;
				case 2:
					value = new MetadataItem();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MetadataItem)), ((b2)), ((b)));
					return;
				case 0:
					value = null;
					return;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 8 : 4);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 3);
					}
					else
					{
						num = 0;
					}
					break;
				case 3:
					num2 = 0;
					goto IL_013f;
				case 5:
					{
						_ = value;
						if (b != 0)
						{
							_ = MemoryPackSerializer.release;
						}
						num = 10;
						break;
					}
					IL_00c5:
					num = 2;
					break;
					IL_013f:
					num3 = num2;
					num = 7;
					break;
				}
			}
		}
	}
}
