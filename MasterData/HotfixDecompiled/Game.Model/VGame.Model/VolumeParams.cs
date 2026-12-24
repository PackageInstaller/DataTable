namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct VolumeParams : IMemoryPackable<VolumeParams>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class VolumeParamsFormatter : MemoryPackFormatter<VolumeParams>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref VolumeParams value)
			{
				VolumeParams.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref VolumeParams value)
			{
				VolumeParams.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("BFrameRate")]
		[MemoryPackOrder(0)]
		public bool BFrameRate;

		[fsSerializeAs("FrameRate")]
		[MemoryPackOrder(1)]
		public uint FrameRate;

		[fsSerializeAs("Key")]
		[MemoryPackOrder(2)]
		public string Key;

		static VolumeParams()
		{
			VolumeParams.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1189_default;
			__obf_state_1189_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VolumeParams[]>)(new ArrayFormatter<VolumeParams>()));
				return;
			__obf_state_1189_1:
				if (!MemoryPackFormatterProvider.IsRegistered<VolumeParams[]>())
				{
					goto __obf_state_1189_3;
				}
				return;
			__obf_state_1189_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VolumeParams>)(new VolumeParamsFormatter()));
				goto IL_002f;
			__obf_state_1189_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<VolumeParams>())
					{
						goto __obf_state_1189_2;
					}
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_1189_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref VolumeParams value) where TBufferWriter : class, IBufferWriter<byte>
		{
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.BFrameRate, in value.FrameRate);
			writer.WriteString(value.Key);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref VolumeParams value)
		{
			int num = 8;
			bool bFrameRate = default;
			byte b = default;
			uint frameRate = default;
			string key = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&bFrameRate)));
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0143;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out *(uint*)((UIntPtr)(&frameRate)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0143;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&bFrameRate)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_0143;
				case 9:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0109;
				case 16:
					bFrameRate = (byte)(0) != 0;
					frameRate = (uint)(0);
					key = null;
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 24);
						break;
					}
					goto IL_0143;
				case 22:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 14:
					value = default;
					num = (MemoryPackSerializer.release ? 9 : 15);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out *(uint*)((UIntPtr)(&frameRate)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_0143;
				case 21:
					value.Key = key;
					return;
				case 5:
					b2 = (byte)num2;
					num = ((b == b2) ? 1 : 11);
					break;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(VolumeParams)), ((b2)), ((b)));
					return;
				case 17:
					value.FrameRate = frameRate;
					goto IL_03a7;
				case 15:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0281;
				case 4:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 20:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
					}
					goto IL_0143;
				case 18:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03a7;
				case 7:
					value.BFrameRate = bFrameRate;
					goto IL_0109;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, uint>(out *(bool*)((UIntPtr)(&bFrameRate)), out *(uint*)((UIntPtr)(&frameRate)));
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0143;
				case 11:
					num = ((b <= b2) ? 16 : 25);
					break;
				case 13:
					value.BFrameRate = bFrameRate;
					goto IL_0281;
				case 6:
					value = default;
					return;
				case 10:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_0143;
				case 23:
					value.FrameRate = frameRate;
					goto IL_0167;
				case 19:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0167;
				case 0:
					value.Key = key;
					return;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
							num = 5;
						}
						else
						{
							num = 6;
						}
						break;
					}
					IL_0167:
					num = 22;
					break;
					IL_0143:
					num = 14;
					break;
					IL_0109:
					num = 18;
					break;
					IL_0281:
					num = 19;
					break;
					IL_03a7:
					num = 4;
					break;
				}
			}
		}
	}
}
