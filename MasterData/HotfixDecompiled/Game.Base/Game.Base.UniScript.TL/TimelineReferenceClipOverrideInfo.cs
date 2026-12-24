namespace Game.Base.UniScript.TL
{
	[MemoryPackable(GenerateType.Object)]
	public class TimelineReferenceClipOverrideInfo : IMemoryPackable<TimelineReferenceClipOverrideInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TimelineReferenceClipOverrideInfoFormatter : MemoryPackFormatter<TimelineReferenceClipOverrideInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimelineReferenceClipOverrideInfo value)
			{
				TimelineReferenceClipOverrideInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TimelineReferenceClipOverrideInfo value)
			{
				TimelineReferenceClipOverrideInfo.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TimelineReferenceClipOverrideInfo?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("active")]
		[MemoryPackOrder(0)]
		public bool Active;

		static TimelineReferenceClipOverrideInfo()
		{
			TimelineReferenceClipOverrideInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_9_default;
			__obf_state_9_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineReferenceClipOverrideInfo>)(new TimelineReferenceClipOverrideInfoFormatter()));
				goto IL_0045;
			__obf_state_9_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TimelineReferenceClipOverrideInfo[]>())
				{
					goto __obf_state_9_1;
				}
				return;
			__obf_state_9_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineReferenceClipOverrideInfo[]>)(new ArrayFormatter<TimelineReferenceClipOverrideInfo>()));
				return;
			__obf_state_9_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TimelineReferenceClipOverrideInfo>())
					{
						goto __obf_state_9_0;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_9_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimelineReferenceClipOverrideInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Active);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TimelineReferenceClipOverrideInfo? value)
		{
			int num = 6;
			byte b2 = default;
			byte b = default;
			bool active = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TimelineReferenceClipOverrideInfo)), ((b2)), ((b)));
					return;
				case 17:
					value = new TimelineReferenceClipOverrideInfo();
					num = ((!MemoryPackSerializer.release) ? 3 : 10);
					break;
				case 16:
					if (value == null)
					{
						goto IL_009e;
					}
					goto IL_0228;
				case 18:
					num = ((value != null) ? 8 : 4);
					break;
				case 15:
					active = (byte)(0) != 0;
					goto IL_0080;
				case 8:
					active = value.Active;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					goto IL_0228;
				case 1:
					num = ((value != null) ? 9 : 15);
					break;
				case 5:
					value.Active = active;
					return;
				case 19:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02ef;
				case 13:
					value.Active = active;
					return;
				case 12:
					num = ((b > b2) ? 0 : 1);
					break;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 11);
					}
					else
					{
						num = 2;
					}
					break;
				case 9:
					active = value.Active;
					goto IL_0080;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 18 : 12);
					break;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != (1))
					{
					}
					goto IL_0150;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					goto IL_009e;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					_ = 1;
					goto IL_0150;
				case 2:
					value = null;
					return;
				case 11:
					num2 = 1;
					goto IL_02ef;
				case 21:
					value.Active = active;
					return;
				case 3:
					{
						if ((1) <= b)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_0080:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 14);
						break;
					}
					goto IL_0150;
					IL_0228:
					num = 13;
					break;
					IL_009e:
					num = 17;
					break;
					IL_0150:
					num = 16;
					break;
					IL_02ef:
					num3 = num2;
					num = 7;
					break;
				}
			}
		}
	}
}
