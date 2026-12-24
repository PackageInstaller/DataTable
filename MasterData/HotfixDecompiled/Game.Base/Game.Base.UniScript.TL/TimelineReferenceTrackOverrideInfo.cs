namespace Game.Base.UniScript.TL
{
	[MemoryPackable(GenerateType.Object)]
	public class TimelineReferenceTrackOverrideInfo : IMemoryPackable<TimelineReferenceTrackOverrideInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TimelineReferenceTrackOverrideInfoFormatter : MemoryPackFormatter<TimelineReferenceTrackOverrideInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimelineReferenceTrackOverrideInfo value)
			{
				TimelineReferenceTrackOverrideInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TimelineReferenceTrackOverrideInfo value)
			{
				TimelineReferenceTrackOverrideInfo.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TimelineReferenceTrackOverrideInfo?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("active")]
		[MemoryPackOrder(0)]
		public bool Active;

		static TimelineReferenceTrackOverrideInfo()
		{
			TimelineReferenceTrackOverrideInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<TimelineReferenceTrackOverrideInfo[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineReferenceTrackOverrideInfo[]>)(new ArrayFormatter<TimelineReferenceTrackOverrideInfo>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineReferenceTrackOverrideInfo>)(new TimelineReferenceTrackOverrideInfoFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TimelineReferenceTrackOverrideInfo>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimelineReferenceTrackOverrideInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Active);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TimelineReferenceTrackOverrideInfo? value)
		{
			int num = 12;
			bool active = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 16:
					num3 = 1;
					goto IL_02ef;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0221;
				case 0:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02ef;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 17 : 5);
					break;
				case 9:
					active = value.Active;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					goto IL_0069;
				case 5:
					num = ((value == null) ? 15 : 9);
					break;
				case 21:
					value.Active = active;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 16 : 0);
					}
					else
					{
						num = 7;
					}
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TimelineReferenceTrackOverrideInfo)), ((b2)), ((b)));
					return;
				case 7:
					value = null;
					return;
				case 4:
					value = new TimelineReferenceTrackOverrideInfo();
					num = ((!MemoryPackSerializer.release) ? 6 : 20);
					break;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					_ = 1;
					goto IL_0221;
				case 2:
					value.Active = active;
					return;
				case 13:
					active = value.Active;
					goto IL_0177;
				case 11:
					num = ((value != null) ? 13 : 19);
					break;
				case 17:
					num = ((b > b2) ? 14 : 11);
					break;
				case 6:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					value.Active = active;
					return;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					return;
				case 10:
					if (value != null)
					{
						goto IL_0069;
					}
					goto IL_0200;
				case 19:
					active = (byte)(0) != 0;
					goto IL_0177;
				case 15:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
						goto IL_0200;
					}
					IL_0200:
					num = 4;
					break;
					IL_02ef:
					num2 = num3;
					num = 8;
					break;
					IL_0177:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 1);
						break;
					}
					goto IL_0221;
					IL_0221:
					num = 10;
					break;
					IL_0069:
					num = 21;
					break;
				}
			}
		}
	}
}
