namespace VGame.UniScript.Impl
{
	[Name("条件检测", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("脚本")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnConditionTrue : EventClip, IMemoryPackable<CLIP_OnConditionTrue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnConditionTrueFormatter : MemoryPackFormatter<CLIP_OnConditionTrue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnConditionTrue value)
			{
				CLIP_OnConditionTrue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnConditionTrue value)
			{
				CLIP_OnConditionTrue.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private new FP _length;

		[fsSerializeAs("cl")]
		[MemoryPackOrder(1)]
		public List<ConditionTask> conditionList = new List<ConditionTask>();

		[fsSerializeAs("checkMode")]
		[MemoryPackOrder(2)]
		public ConditionList.ConditionsCheckMode checkMode;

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
				goto IL_004e;
				IL_004e:
				num = 3;
				goto IL_0008;
				IL_0008:
				CLIP_OnConditionTrue cLIP_OnConditionTrue = default;
				FP fP = default;
				while (true)
				{
					CLIP_OnConditionTrue cLIP_OnConditionTrue2;
					FP fP2;
					switch (num)
					{
					case 2:
						cLIP_OnConditionTrue2 = cLIP_OnConditionTrue;
						fP2 = __TraceHelpers.W_FP((fP), (422635285));
						goto IL_0088;
					case 3:
						cLIP_OnConditionTrue2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_OnConditionTrue = cLIP_OnConditionTrue2;
							num = 2;
							continue;
						}
						goto IL_0088;
					case 1:
						{
							cLIP_OnConditionTrue._length = fP;
							return;
						}
						IL_0088:
						fP = fP2;
						cLIP_OnConditionTrue = cLIP_OnConditionTrue2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 392243109;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_004e;
			}
		}

		static CLIP_OnConditionTrue()
		{
			CLIP_OnConditionTrue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnConditionTrue>)(new CLIP_OnConditionTrueFormatter()));
					goto IL_0059;
				case 6:
					if (!MemoryPackFormatterProvider.IsRegistered<List<ConditionTask>>())
					{
						num = 2;
						continue;
					}
					goto IL_0088;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ConditionTask>>)(new ListFormatter<ConditionTask>()));
					goto IL_0088;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnConditionTrue[]>)(new ArrayFormatter<CLIP_OnConditionTrue>()));
					break;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnConditionTrue[]>())
					{
						num = 5;
						continue;
					}
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnConditionTrue>())
						{
							num = 4;
							continue;
						}
						goto IL_0059;
					}
					IL_0059:
					num = 1;
					continue;
					IL_0088:
					num = 0;
					continue;
				}
				num = 6;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnConditionTrue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value._length);
			writer.WriteValue(in value.conditionList);
			writer.WriteUnmanaged(in value.checkMode);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnConditionTrue? value)
		{
			int num = 36;
			byte b = default;
			FP fP = default;
			List<ConditionTask> list = default;
			byte b2 = default;
			int id = default;
			bool enable = default;
			bool once = default;
			string text = default;
			string text2 = default;
			int uid = default;
			FP fP2 = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_0c5c;
				case 74:
					value.fireEventName = text;
					goto IL_05b9;
				case 59:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0431;
				case 69:
					value._startTime = fP;
					goto IL_0242;
				case 26:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 66;
						break;
					}
					return;
				case 19:
					if (value != null)
					{
						goto IL_0276;
					}
					goto IL_04b3;
				case 53:
					if (4 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0731;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 9)
					{
						num = 12;
						break;
					}
					goto IL_0c5c;
				case 6:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0504;
				case 21:
					if (9 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0ae0;
				case 70:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0c5c;
				case 64:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0c76;
				case 1:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0b5a;
				case 17:
					num = ((b <= b2) ? 2 : 24);
					break;
				case 22:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					text2 = value.Name;
					uid = value._uid;
					fP2 = value._length;
					list = value.conditionList;
					conditionsCheckMode = value.checkMode;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					goto IL_0276;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					_ = 10;
					goto IL_0c5c;
				case 0:
					value._enable = enable;
					goto IL_0504;
				case 72:
					value.Once = once;
					goto IL_0c06;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0c5c;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 7)
					{
						num = 47;
						break;
					}
					goto IL_0c5c;
				case 67:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 28;
						break;
					}
					return;
				case 11:
					value.fireEventName = text;
					goto IL_0c76;
				case 68:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value.Name = text2;
					value._uid = uid;
					value._length = fP2;
					value.conditionList = list;
					value.checkMode = conditionsCheckMode;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0c5c;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0c5c;
				case 20:
					value._id = id;
					goto IL_0b4e;
				case 66:
					value.checkMode = conditionsCheckMode;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 50);
					}
					else
					{
						num = 39;
					}
					break;
				case 30:
					value._id = id;
					goto IL_0a85;
				case 2:
					num = ((value == null) ? 14 : 4);
					break;
				case 29:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0a85;
				case 40:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0b4e;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 8)
					{
						num = 16;
						break;
					}
					goto IL_0c5c;
				case 39:
					value = null;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0c5c;
				case 75:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0b42;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_0c5c;
				case 73:
					value.Once = once;
					goto IL_0731;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0c5c;
				case 42:
					value._startTime = fP;
					goto IL_0bc1;
				case 38:
					value._uid = uid;
					goto IL_024e;
				case 61:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					goto IL_04bf;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 70;
						break;
					}
					goto IL_0c5c;
				case 4:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					text2 = value.Name;
					uid = value._uid;
					fP2 = value._length;
					list = value.conditionList;
					conditionsCheckMode = value.checkMode;
					goto IL_0748;
				case 48:
					value = new CLIP_OnConditionTrue();
					num = ((!MemoryPackSerializer.release) ? 40 : 29);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_0c5c;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0c5c;
				case 33:
					value.Name = text2;
					goto IL_0b5a;
				case 14:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					once = (byte)(0) != 0;
					text = null;
					text2 = null;
					uid = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					list = null;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)(0);
					goto IL_0748;
				case 25:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_063d;
				case 31:
					value.conditionList = list;
					goto IL_0bcd;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0c5c;
				case 50:
					num3 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cf8;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 9)
					{
						num = 10;
						break;
					}
					goto IL_0c5c;
				case 9:
					value._length = fP2;
					goto IL_04bf;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_0c5c;
				case 37:
					num = ((value == null) ? 51 : 22);
					break;
				case 8:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0219;
				case 55:
					value._uid = uid;
					goto IL_0431;
				case 18:
					num3 = 10;
					goto IL_0cf8;
				case 46:
					if (5 <= b)
					{
						num = 74;
						break;
					}
					goto IL_05b9;
				case 52:
					if (9 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0bcd;
				case 44:
					value._length = fP2;
					goto IL_063d;
				case 63:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_024e;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP>(out uid, out fP2);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ConditionTask>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					goto IL_04b3;
				case 45:
					value._enable = enable;
					goto IL_0b42;
				case 71:
					b2 = (byte)num2;
					num = ((b == b2) ? 37 : 17);
					break;
				case 23:
					value.Name = text2;
					goto IL_0219;
				case 34:
					value.conditionList = list;
					goto IL_0ae0;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_0c5c;
				case 56:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 72;
						break;
					}
					goto IL_0c06;
				case 28:
					value.checkMode = conditionsCheckMode;
					return;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnConditionTrue)), ((b2)), ((b)));
					return;
				case 60:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0bc1;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0c5c;
				case 27:
					{
						if (2 <= b)
						{
							num = 69;
							break;
						}
						goto IL_0242;
					}
					IL_0b4e:
					num = 60;
					break;
					IL_05b9:
					num = 8;
					break;
					IL_0731:
					num = 46;
					break;
					IL_0276:
					num = 68;
					break;
					IL_0219:
					num = 59;
					break;
					IL_04b3:
					num = 48;
					break;
					IL_0c06:
					num = 64;
					break;
					IL_0cf8:
					num2 = num3;
					num = 71;
					break;
					IL_0bcd:
					num = 67;
					break;
					IL_063d:
					num = 21;
					break;
					IL_0748:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 62);
						break;
					}
					goto IL_0c5c;
					IL_0b5a:
					num = 63;
					break;
					IL_04bf:
					num = 52;
					break;
					IL_024e:
					num = 25;
					break;
					IL_0bc1:
					num = 6;
					break;
					IL_0242:
					num = 75;
					break;
					IL_0c76:
					num = 1;
					break;
					IL_0b42:
					num = 53;
					break;
					IL_0c5c:
					num = 19;
					break;
					IL_0ae0:
					num = 26;
					break;
					IL_0431:
					num = 61;
					break;
					IL_0a85:
					num = 27;
					break;
					IL_0504:
					num = 56;
					break;
				}
			}
		}
	}
}
