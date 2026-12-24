namespace Game.Base.UniScript.TL
{
	[MemoryPackable(GenerateType.Object)]
	public class TimelineReferenceOverrideInfo : IMemoryPackable<TimelineReferenceOverrideInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TimelineReferenceOverrideInfoFormatter : MemoryPackFormatter<TimelineReferenceOverrideInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimelineReferenceOverrideInfo value)
			{
				TimelineReferenceOverrideInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TimelineReferenceOverrideInfo value)
			{
				TimelineReferenceOverrideInfo.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TimelineReferenceOverrideInfo?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("tInfos")]
		[MemoryPackOrder(0)]
		public Dictionary<int, TimelineReferenceTrackOverrideInfo> TrackInfos = new Dictionary<int, TimelineReferenceTrackOverrideInfo>();

		[fsSerializeAs("cInfos")]
		[MemoryPackOrder(1)]
		public Dictionary<int, TimelineReferenceClipOverrideInfo> ClipInfos = new Dictionary<int, TimelineReferenceClipOverrideInfo>();

		public bool IsEmpty
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ClipInfos.Count == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((TrackInfos.Count != 0) ? 0 : 1);
				}
			}
		}

		static TimelineReferenceOverrideInfo()
		{
			TimelineReferenceOverrideInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_8_default;
			__obf_state_8_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineReferenceOverrideInfo>)(new TimelineReferenceOverrideInfoFormatter()));
				goto IL_0076;
			__obf_state_8_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineReferenceOverrideInfo[]>)(new ArrayFormatter<TimelineReferenceOverrideInfo>()));
				goto IL_009a;
			__obf_state_8_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, TimelineReferenceTrackOverrideInfo>>())
				{
					goto __obf_state_8_0;
				}
				goto IL_00bb;
			__obf_state_8_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TimelineReferenceOverrideInfo>())
				{
					goto __obf_state_8_2;
				}
				goto IL_0076;
			__obf_state_8_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, TimelineReferenceClipOverrideInfo>>())
				{
					goto __obf_state_8_3;
				}
				return;
			__obf_state_8_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, TimelineReferenceTrackOverrideInfo>>)(new DictionaryFormatter<int, TimelineReferenceTrackOverrideInfo>()));
				goto IL_00bb;
			__obf_state_8_7:
				if (!MemoryPackFormatterProvider.IsRegistered<TimelineReferenceOverrideInfo[]>())
				{
					goto __obf_state_8_5;
				}
				goto IL_009a;
			__obf_state_8_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, TimelineReferenceClipOverrideInfo>>)(new DictionaryFormatter<int, TimelineReferenceClipOverrideInfo>()));
					return;
				}
			IL_009a:
				goto __obf_state_8_1;
			IL_0076:
				goto __obf_state_8_7;
			IL_00bb:
				goto __obf_state_8_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimelineReferenceOverrideInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.TrackInfos);
			writer.WriteValue(in value.ClipInfos);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TimelineReferenceOverrideInfo? value)
		{
			int num = 15;
			Dictionary<int, TimelineReferenceClipOverrideInfo> clipInfos = default;
			byte b = default;
			Dictionary<int, TimelineReferenceTrackOverrideInfo> trackInfos = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value.ClipInfos = clipInfos;
					return;
				case 18:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 21:
					trackInfos = value.TrackInfos;
					clipInfos = value.ClipInfos;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, TimelineReferenceTrackOverrideInfo>?*)((UIntPtr)(&trackInfos)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, TimelineReferenceClipOverrideInfo>?*)((UIntPtr)(&clipInfos)));
					goto IL_03b4;
				case 10:
					num = ((value != null) ? 21 : 8);
					break;
				case 0:
					value = null;
					return;
				case 8:
					trackInfos = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, TimelineReferenceTrackOverrideInfo>>();
					clipInfos = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, TimelineReferenceClipOverrideInfo>>();
					goto IL_037b;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 13;
					}
					else
					{
						num = 0;
					}
					break;
				case 16:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 2:
					trackInfos = value.TrackInfos;
					clipInfos = value.ClipInfos;
					goto IL_0370;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, TimelineReferenceClipOverrideInfo>?*)((UIntPtr)(&clipInfos)));
					_ = 2;
					goto IL_0282;
				case 5:
					num = ((value == null) ? 22 : 2);
					break;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, TimelineReferenceTrackOverrideInfo>?*)((UIntPtr)(&trackInfos)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0282;
				case 13:
					b2 = (byte)num2;
					num = ((b == b2) ? 10 : 7);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0276;
				case 7:
					num = ((b <= b2) ? 5 : 4);
					break;
				case 6:
					if (value == null)
					{
						goto IL_037b;
					}
					goto IL_03b4;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, TimelineReferenceTrackOverrideInfo>?*)((UIntPtr)(&trackInfos)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0282;
				case 22:
					trackInfos = null;
					clipInfos = null;
					goto IL_0370;
				case 9:
					value.ClipInfos = clipInfos;
					return;
				case 1:
					value = new TimelineReferenceOverrideInfo();
					num = (MemoryPackSerializer.release ? 19 : 3);
					break;
				case 11:
					value.TrackInfos = trackInfos;
					goto IL_0084;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, TimelineReferenceClipOverrideInfo>?*)((UIntPtr)(&clipInfos)));
					if (b != 2)
					{
					}
					goto IL_0282;
				case 25:
					value.TrackInfos = trackInfos;
					value.ClipInfos = clipInfos;
					return;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TimelineReferenceOverrideInfo)), ((b2)), ((b)));
					return;
				case 3:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0084;
				case 23:
					{
						value.TrackInfos = trackInfos;
						goto IL_0276;
					}
					IL_0370:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 20);
						break;
					}
					goto IL_0282;
					IL_0084:
					num = 18;
					break;
					IL_037b:
					num = 1;
					break;
					IL_0282:
					num = 6;
					break;
					IL_0276:
					num = 16;
					break;
					IL_03b4:
					num = 25;
					break;
				}
			}
		}
	}
}
