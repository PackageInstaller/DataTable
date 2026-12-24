namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Name("逻辑时间缩放", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_LogicTimeScale : ActionClip, IMemoryPackable<CLIP_LogicTimeScale>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_LogicTimeScaleFormatter : MemoryPackFormatter<CLIP_LogicTimeScale>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_LogicTimeScale value)
			{
				CLIP_LogicTimeScale.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_LogicTimeScale value)
			{
				CLIP_LogicTimeScale.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("l")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		[fsSerializeAs("st")]
		[MemoryPackOrder(2)]
		public List<FP> serializeTimeScale;

		[fsSerializeAs("no")]
		[MemoryPackOrder(3)]
		public bool disableOverride;

		[fsSerializeAs("p")]
		[MemoryPackOrder(4)]
		public int priority;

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
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_LogicTimeScale cLIP_LogicTimeScale = default;
				while (true)
				{
					CLIP_LogicTimeScale cLIP_LogicTimeScale2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_LogicTimeScale2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_LogicTimeScale = cLIP_LogicTimeScale2;
							num = 3;
							continue;
						}
						goto IL_0082;
					case 3:
						cLIP_LogicTimeScale2 = cLIP_LogicTimeScale;
						fP2 = __TraceHelpers.W_FP((fP), (59903836));
						goto IL_0082;
					case 1:
						{
							cLIP_LogicTimeScale._length = fP;
							return;
						}
						IL_0082:
						fP = fP2;
						cLIP_LogicTimeScale = cLIP_LogicTimeScale2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 316096106;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		public FP GetSampleData(int frameIdx)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((frameIdx + (1) >= serializeTimeScale.Count) ? 1 : 2);
					break;
				case 1:
				{
					List<FP> list = serializeTimeScale;
					return list[list.Count - (1)];
				}
				case 2:
					return serializeTimeScale[frameIdx];
				}
			}
		}

		public FP GetSampleData(FP time)
		{
			int num = TSMath.RoundToInt(((time) / (EngineTime.fixedDeltaTime_Orignal)));
			return ((CLIP_LogicTimeScale)(this)).GetSampleData((num));
		}

		static CLIP_LogicTimeScale()
		{
			CLIP_LogicTimeScale.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2340_default;
			__obf_state_2340_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<FP>>())
				{
					goto __obf_state_2340_0;
				}
				return;
			__obf_state_2340_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_LogicTimeScale>)(new CLIP_LogicTimeScaleFormatter()));
				goto IL_003a;
			__obf_state_2340_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_LogicTimeScale[]>())
				{
					goto __obf_state_2340_1;
				}
				goto IL_00a4;
			__obf_state_2340_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_LogicTimeScale>())
				{
					goto __obf_state_2340_3;
				}
				goto IL_003a;
			__obf_state_2340_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FP>>)(new ListFormatter<FP>()));
				return;
			__obf_state_2340_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_LogicTimeScale[]>)(new ArrayFormatter<CLIP_LogicTimeScale>()));
					goto IL_00a4;
				}
			IL_003a:
				goto __obf_state_2340_4;
			IL_00a4:
				goto __obf_state_2340_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_LogicTimeScale? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
			writer.WriteValue(in value.serializeTimeScale);
			writer.WriteUnmanaged(in value.disableOverride, in value.priority);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_LogicTimeScale? value)
		{
			int num = 12;
			FP fP = default;
			byte b = default;
			byte b2 = default;
			bool enable = default;
			List<FP> list = default;
			int num3 = default;
			int id = default;
			int uid = default;
			FP fP2 = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0435;
				case 54:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_094f;
				case 45:
					num = ((value != null) ? 20 : 49);
					break;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_06b3;
				case 60:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_095b;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_LogicTimeScale)), ((b2)), ((b)));
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0435;
				case 18:
					value.serializeTimeScale = list;
					goto IL_01d3;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 47 : 37);
					break;
				case 20:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					list = value.serializeTimeScale;
					flag = value.disableOverride;
					num2 = value.priority;
					goto IL_08c9;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0435;
				case 39:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0877;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 4;
					}
					else
					{
						num = 25;
					}
					break;
				case 25:
					value = null;
					return;
				case 13:
					if (value == null)
					{
						goto IL_010b;
					}
					goto IL_06a7;
				case 30:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02ff;
				case 10:
					value._enable = enable;
					goto IL_0785;
				case 26:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_01d3;
				case 19:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_083c;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0435;
				case 57:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_03a5;
				case 49:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP2 = default;
					list = null;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08c9;
				case 48:
					value.priority = num2;
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 43;
						break;
					}
					goto IL_0435;
				case 14:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					list = value.serializeTimeScale;
					flag = value.disableOverride;
					num2 = value.priority;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06a7;
				case 27:
					value._uid = uid;
					goto IL_06b3;
				case 32:
					value = new CLIP_LogicTimeScale();
					num = (MemoryPackSerializer.release ? 57 : 3);
					break;
				case 47:
					num = ((b > b2) ? 58 : 45);
					break;
				case 46:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_070a;
				case 29:
					value.disableOverride = flag;
					goto IL_02ff;
				case 53:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_0435;
				case 56:
					value._length = fP2;
					goto IL_0214;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<FP>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_010b;
				case 24:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0830;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0435;
				case 28:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0785;
				case 51:
					value._length = fP2;
					goto IL_0429;
				case 40:
					value._startTime = fP;
					goto IL_094f;
				case 16:
					value._startTime = fP;
					goto IL_095b;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_0435;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0435;
				case 1:
					value.serializeTimeScale = list;
					goto IL_070a;
				case 0:
					value.priority = num2;
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0435;
				case 5:
					value._uid = uid;
					goto IL_083c;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_0435;
				case 52:
					if (5 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0214;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_0435;
				case 8:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value.serializeTimeScale = list;
					value.disableOverride = flag;
					value.priority = num2;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0435;
				case 50:
					value.disableOverride = flag;
					goto IL_0830;
				case 37:
					num = ((value != null) ? 14 : 22);
					break;
				case 11:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0779;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_0435;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 35;
						break;
					}
					goto IL_0435;
				case 2:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0429;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0435;
				case 21:
					value._id = id;
					goto IL_03a5;
				case 59:
					value._id = id;
					goto IL_0779;
				case 31:
					{
						value._enable = enable;
						goto IL_0877;
					}
					IL_0785:
					num = 19;
					break;
					IL_02ff:
					num = 11;
					break;
					IL_0779:
					num = 60;
					break;
					IL_06a7:
					num = 8;
					break;
					IL_010b:
					num = 32;
					break;
					IL_01d3:
					num = 24;
					break;
					IL_0429:
					num = 26;
					break;
					IL_0830:
					num = 53;
					break;
					IL_0214:
					num = 46;
					break;
					IL_0877:
					num = 36;
					break;
					IL_095b:
					num = 39;
					break;
					IL_070a:
					num = 30;
					break;
					IL_08c9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 15);
						break;
					}
					goto IL_0435;
					IL_0435:
					num = 13;
					break;
					IL_06b3:
					num = 52;
					break;
					IL_03a5:
					num = 54;
					break;
					IL_083c:
					num = 2;
					break;
					IL_094f:
					num = 28;
					break;
				}
			}
		}
	}
}
