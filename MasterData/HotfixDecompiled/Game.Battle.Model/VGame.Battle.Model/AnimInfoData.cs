namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class AnimInfoData : IMemoryPackable<AnimInfoData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimInfoDataFormatter : MemoryPackFormatter<AnimInfoData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimInfoData value)
			{
				AnimInfoData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimInfoData value)
			{
				AnimInfoData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("animClipLength")]
		[MemoryPackOrder(0)]
		public FP animClipLength;

		static AnimInfoData()
		{
			AnimInfoData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<AnimInfoData[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimInfoData>)(new AnimInfoDataFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimInfoData[]>)(new ArrayFormatter<AnimInfoData>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AnimInfoData>())
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimInfoData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.animClipLength);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimInfoData? value)
		{
			int num = 2;
			byte b = default;
			FP fP = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 12);
					}
					else
					{
						num = 9;
					}
					break;
				case 18:
					if (value == null)
					{
						goto IL_01f6;
					}
					goto IL_02bd;
				case 12:
					num2 = 1;
					goto IL_02dc;
				case 14:
					value.animClipLength = fP;
					return;
				case 13:
					num = ((value == null) ? 19 : 3);
					break;
				case 1:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					return;
				case 21:
					value.animClipLength = fP;
					return;
				case 0:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 8);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_01f6;
				case 4:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					return;
				case 19:
					fP = default;
					goto IL_0072;
				case 20:
					fP = value.animClipLength;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_02bd;
				case 7:
					value = new AnimInfoData();
					num = (MemoryPackSerializer.release ? 4 : 1);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != (1))
					{
					}
					goto IL_0130;
				case 16:
					value.animClipLength = fP;
					return;
				case 8:
					num = ((value != null) ? 20 : 6);
					break;
				case 3:
					fP = value.animClipLength;
					goto IL_0072;
				case 15:
					num2 = 1;
					goto IL_02dc;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimInfoData)), ((b2)), ((b)));
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0130;
				case 17:
					{
						num = ((b <= b2) ? 13 : 10);
						break;
					}
					IL_02bd:
					num = 21;
					break;
					IL_01f6:
					num = 7;
					break;
					IL_0072:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 11);
						break;
					}
					goto IL_0130;
					IL_0130:
					num = 18;
					break;
					IL_02dc:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}
	}
}
