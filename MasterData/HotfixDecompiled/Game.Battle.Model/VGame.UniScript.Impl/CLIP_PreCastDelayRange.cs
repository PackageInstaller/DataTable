namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Name("前摇区间", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_PreCastDelayRange : ActionClip, IMemoryPackable<CLIP_PreCastDelayRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_PreCastDelayRangeFormatter : MemoryPackFormatter<CLIP_PreCastDelayRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PreCastDelayRange value)
			{
				CLIP_PreCastDelayRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PreCastDelayRange value)
			{
				CLIP_PreCastDelayRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(-397615711);

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_006d;
				IL_006d:
				num = 3;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_PreCastDelayRange cLIP_PreCastDelayRange = default;
				while (true)
				{
					CLIP_PreCastDelayRange cLIP_PreCastDelayRange2;
					FP fP2;
					switch (num)
					{
					case 3:
						cLIP_PreCastDelayRange2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_PreCastDelayRange = cLIP_PreCastDelayRange2;
							num = 2;
							continue;
						}
						goto IL_0088;
					case 2:
						cLIP_PreCastDelayRange2 = cLIP_PreCastDelayRange;
						fP2 = __TraceHelpers.W_FP((fP), (182966586));
						goto IL_0088;
					case 1:
						{
							cLIP_PreCastDelayRange._length = fP;
							return;
						}
						IL_0088:
						fP = fP2;
						cLIP_PreCastDelayRange = cLIP_PreCastDelayRange2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 225026553;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_006d;
			}
		}

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return "0";
				}
				TraceRt.E0((404648703));
				goto IL_0020;
			}
		}

		static CLIP_PreCastDelayRange()
		{
			CLIP_PreCastDelayRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2356_default;
			__obf_state_2356_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PreCastDelayRange>)(new CLIP_PreCastDelayRangeFormatter()));
				goto IL_0037;
			__obf_state_2356_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PreCastDelayRange[]>)(new ArrayFormatter<CLIP_PreCastDelayRange>()));
				return;
			__obf_state_2356_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PreCastDelayRange[]>())
				{
					goto __obf_state_2356_1;
				}
				return;
			__obf_state_2356_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PreCastDelayRange>())
					{
						goto __obf_state_2356_0;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_2356_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PreCastDelayRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PreCastDelayRange? value)
		{
			int num = 43;
			int id = default;
			FP fP = default;
			byte b2 = default;
			int uid = default;
			FP fP2 = default;
			byte b = default;
			bool enable = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					value._id = id;
					goto IL_024c;
				case 1:
					value._startTime = fP;
					goto IL_0560;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 18;
						break;
					}
					goto IL_00c3;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 4)
					{
						num = 34;
						break;
					}
					goto IL_00c3;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 5;
					goto IL_00c3;
				case 28:
					if (3 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0554;
				case 11:
					if (4 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_00e9;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 4)
					{
						num = 16;
						break;
					}
					goto IL_00c3;
				case 38:
					num = ((b2 <= b) ? 29 : 6);
					break;
				case 14:
					value._length = fP2;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
					goto IL_029d;
				case 41:
					if (3 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_020f;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_00c3;
				case 36:
					if ((1) <= b2)
					{
						num = 39;
						break;
					}
					goto IL_024c;
				case 13:
					if (2 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_0560;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 31;
						break;
					}
					goto IL_00c3;
				case 40:
					value = new CLIP_PreCastDelayRange();
					num = ((!MemoryPackSerializer.release) ? 5 : 36);
					break;
				case 8:
					if (2 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_038c;
				case 15:
					if (4 <= b2)
					{
						num = 32;
						break;
					}
					goto IL_0118;
				case 29:
					num = ((value != null) ? 3 : 22);
					break;
				case 21:
					value = null;
					return;
				case 32:
					value._uid = uid;
					goto IL_0118;
				case 2:
					num = ((value != null) ? 0 : 10);
					break;
				case 3:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					goto IL_050e;
				case 7:
					value._id = id;
					goto IL_0351;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 37;
						break;
					}
					goto IL_00c3;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PreCastDelayRange)), ((b)), ((b2)));
					return;
				case 30:
					value._enable = enable;
					goto IL_020f;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 17;
						break;
					}
					goto IL_00c3;
				case 20:
					value._length = fP2;
					return;
				case 27:
					if (5 <= b2)
					{
						num = 20;
						break;
					}
					return;
				case 22:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP2 = default;
					goto IL_050e;
				case 9:
					if (5 <= b2)
					{
						num = 14;
						break;
					}
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 33;
						break;
					}
					goto IL_00c3;
				case 25:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					return;
				case 26:
					value._enable = enable;
					goto IL_0554;
				case 4:
					value._uid = uid;
					goto IL_00e9;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 5)
					{
					}
					goto IL_00c3;
				case 5:
					if ((1) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_0351;
				case 24:
					if (value == null)
					{
						goto IL_029d;
					}
					goto IL_02bc;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 42;
					}
					else
					{
						num = 21;
					}
					break;
				case 0:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_02bc;
				case 23:
					value._startTime = fP;
					goto IL_038c;
				case 42:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 38 : 2);
						break;
					}
					IL_0560:
					num = 28;
					break;
					IL_0554:
					num = 11;
					break;
					IL_02bc:
					num = 25;
					break;
					IL_020f:
					num = 15;
					break;
					IL_0351:
					num = 8;
					break;
					IL_050e:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 35);
						break;
					}
					goto IL_00c3;
					IL_029d:
					num = 40;
					break;
					IL_024c:
					num = 13;
					break;
					IL_00c3:
					num = 24;
					break;
					IL_0118:
					num = 27;
					break;
					IL_038c:
					num = 41;
					break;
					IL_00e9:
					num = 9;
					break;
				}
			}
		}
	}
}
