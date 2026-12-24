namespace VGame.ModelView
{
	[MemoryPackable(GenerateType.Object)]
	public class TerrainAudioInfo : IMemoryPackable<TerrainAudioInfo>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class TerrainAudioInfoFormatter : MemoryPackFormatter<TerrainAudioInfo>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TerrainAudioInfo value)
			{
				TerrainAudioInfo.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TerrainAudioInfo value)
			{
				TerrainAudioInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ver")]
		[MemoryPackOrder(0)]
		public int version;

		[fsSerializeAs("id")]
		[MemoryPackOrder(1)]
		public int id;

		[fsSerializeAs("audios")]
		[MemoryPackOrder(2)]
		public List<AudioSetting> audios = new List<AudioSetting>();

		static TerrainAudioInfo()
		{
			TerrainAudioInfo.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_870_default;
			__obf_state_870_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<AudioSetting>>())
				{
					goto __obf_state_870_1;
				}
				return;
			__obf_state_870_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TerrainAudioInfo>())
				{
					goto __obf_state_870_4;
				}
				goto IL_008a;
			__obf_state_870_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TerrainAudioInfo[]>())
				{
					goto __obf_state_870_2;
				}
				goto IL_002e;
			__obf_state_870_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TerrainAudioInfo>)(new TerrainAudioInfoFormatter()));
				goto IL_008a;
			__obf_state_870_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TerrainAudioInfo[]>)(new ArrayFormatter<TerrainAudioInfo>()));
				goto IL_002e;
			__obf_state_870_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AudioSetting>>)(new ListFormatter<AudioSetting>()));
					return;
				}
			IL_008a:
				goto __obf_state_870_5;
			IL_002e:
				goto __obf_state_870_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TerrainAudioInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.version, in value.id);
			ListFormatter.SerializePackable(ref writer, value.audios);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TerrainAudioInfo? value)
		{
			int num = 18;
			int num4 = default;
			int num3 = default;
			List<AudioSetting> list = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num3)));
					list = ListFormatter.DeserializePackable<AudioSetting>(ref reader);
					goto IL_0387;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 24;
					}
					else
					{
						num = 7;
					}
					break;
				case 7:
					value = null;
					return;
				case 9:
					num = ((value == null) ? 26 : 4);
					break;
				case 2:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_024b;
				case 1:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03b4;
				case 28:
					num = ((value != null) ? 19 : 13);
					break;
				case 23:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 21:
					value.version = num4;
					goto IL_024b;
				case 22:
					ListFormatter.DeserializePackable(ref reader, ref *(List<AudioSetting?>?*)((UIntPtr)(&list)));
					if (b != 3)
					{
					}
					goto IL_0257;
				case 13:
					num4 = 0;
					num3 = 0;
					list = null;
					goto IL_0483;
				case 16:
					num = ((b <= b2) ? 28 : 10);
					break;
				case 20:
					value.version = num4;
					goto IL_0090;
				case 30:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0257;
				case 25:
					ListFormatter.DeserializePackable(ref reader, ref *(List<AudioSetting?>?*)((UIntPtr)(&list)));
					_ = 3;
					goto IL_0257;
				case 4:
					num4 = value.version;
					num3 = value.id;
					list = value.audios;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<AudioSetting?>?*)((UIntPtr)(&list)));
					goto IL_029d;
				case 31:
					value.version = num4;
					value.id = num3;
					value.audios = list;
					return;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0090;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0257;
				case 19:
					num4 = value.version;
					num3 = value.id;
					list = value.audios;
					goto IL_0483;
				case 14:
					value.audios = list;
					return;
				case 5:
					value.audios = list;
					return;
				case 8:
					value.id = num3;
					goto IL_01bd;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0257;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TerrainAudioInfo)), ((b2)), ((b)));
					return;
				case 29:
					if (value != null)
					{
						goto IL_029d;
					}
					goto IL_0387;
				case 6:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01bd;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0257;
				case 3:
					value.id = num3;
					goto IL_03b4;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 16 : 9);
					break;
				case 15:
					{
						value = new TerrainAudioInfo();
						num = (MemoryPackSerializer.release ? 2 : 27);
						break;
					}
					IL_024b:
					num = 6;
					break;
					IL_0257:
					num = 29;
					break;
					IL_01bd:
					num = 30;
					break;
					IL_029d:
					num = 31;
					break;
					IL_0387:
					num = 15;
					break;
					IL_0090:
					num = 1;
					break;
					IL_03b4:
					num = 23;
					break;
					IL_0483:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 12);
						break;
					}
					goto IL_0257;
				}
			}
		}
	}
}
