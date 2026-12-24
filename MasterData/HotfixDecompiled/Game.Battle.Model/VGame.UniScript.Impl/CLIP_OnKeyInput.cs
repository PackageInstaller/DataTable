namespace VGame.UniScript.Impl
{
	[Name("监听按键", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnKeyInput : EventClip, IMemoryPackable<CLIP_OnKeyInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnKeyInputFormatter : MemoryPackFormatter<CLIP_OnKeyInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnKeyInput value)
			{
				CLIP_OnKeyInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnKeyInput value)
			{
				CLIP_OnKeyInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("InputKeyInfos")]
		[MemoryPackOrder(1)]
		public List<TKeyInput> InputKeyInfos = new List<TKeyInput>();

		[fsSerializeAs("checkMode")]
		[MemoryPackOrder(2)]
		public ConditionList.ConditionsCheckMode checkMode;

		[fsSerializeAs("forceTrigger")]
		[MemoryPackOrder(3)]
		public bool forceTrigger;

		public bool bSetInputAbort;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_000b;
				}
				goto IL_010c;
				IL_010c:
				num = 5;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				string text = default;
				string text2 = default;
				object obj = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (num2 < InputKeyInfos.Count)
						{
							num = 2;
							continue;
						}
						return text;
					case 6:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004c;
					case 7:
						text2 = (string)obj;
						num2 = 0;
						goto IL_004c;
					case 0:
						text = text + "[" + ((EInputKey)((int)InputKeyInfos[num2].key)).ToCachedString() + "]";
						if (num2 != ExprUtility.Subtract((InputKeyInfos.Count), (ExprUtility.Xor((-2097817526), (-2097817525)))))
						{
							num = 3;
							continue;
						}
						goto IL_00f8;
					case 3:
						text = text + " " + text2 + " ";
						goto IL_00f8;
					case 2:
						if (InputKeyInfos[num2].fsmStateChange)
						{
							num = 0;
							continue;
						}
						goto IL_00f8;
					case 5:
						{
							text = ((EventClip)(this)).info;
							obj = ((checkMode != ConditionList.ConditionsCheckMode.AllTrueRequired) ? "||" : "&&");
							num = 7;
							continue;
						}
						IL_00f8:
						num = 6;
						continue;
						IL_004c:
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((406390167));
				goto IL_010c;
			}
		}

		public override bool isValid => InputKeyInfos.Count > 0;

		static CLIP_OnKeyInput()
		{
			CLIP_OnKeyInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2350_default;
			__obf_state_2350_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnKeyInput>())
				{
					goto __obf_state_2350_0;
				}
				goto IL_00a3;
			__obf_state_2350_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
				return;
			__obf_state_2350_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnKeyInput[]>())
				{
					goto __obf_state_2350_1;
				}
				goto IL_006e;
			__obf_state_2350_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
				{
					goto __obf_state_2350_3;
				}
				return;
			__obf_state_2350_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnKeyInput[]>)(new ArrayFormatter<CLIP_OnKeyInput>()));
				goto IL_006e;
			__obf_state_2350_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnKeyInput>)(new CLIP_OnKeyInputFormatter()));
				goto IL_00a3;
			__obf_state_2350_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TKeyInput>>)(new ListFormatter<TKeyInput>()));
				goto IL_003c;
			__obf_state_2350_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<TKeyInput>>())
					{
						goto __obf_state_2350_6;
					}
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_2350_5;
			IL_00a3:
				goto __obf_state_2350_4;
			IL_006e:
				goto __obf_state_2350_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnKeyInput? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid);
			ListFormatter.SerializePackable(ref writer, value.InputKeyInfos);
			writer.WriteUnmanaged(in value.checkMode, in value.forceTrigger);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnKeyInput? value)
		{
			int num = 69;
			List<TKeyInput> inputKeyInfos = default;
			byte b = default;
			int id = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			bool once = default;
			bool enable = default;
			int uid = default;
			bool flag = default;
			byte b2 = default;
			int num2 = default;
			FP fP = default;
			string text = default;
			FP fP2 = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 80:
					ListFormatter.DeserializePackable(ref reader, ref inputKeyInfos);
					if (b != 9)
					{
						num = 26;
						break;
					}
					goto IL_0c76;
				case 25:
					value._id = id;
					goto IL_0857;
				case 61:
					value._id = id;
					goto IL_0df0;
				case 18:
					value.checkMode = conditionsCheckMode;
					goto IL_0ccc;
				case 68:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_0c76;
				case 5:
					num = ((value != null) ? 16 : 38);
					break;
				case 36:
					value.Once = once;
					goto IL_0575;
				case 42:
					value._enable = enable;
					goto IL_0746;
				case 2:
					value._uid = uid;
					goto IL_094b;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 46;
						break;
					}
					goto IL_0c76;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0c76;
				case 59:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e16;
				case 21:
					value.forceTrigger = flag;
					return;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						break;
					}
					goto IL_0c76;
				case 52:
					num3 = 11;
					goto IL_0e16;
				case 79:
					b2 = (byte)num2;
					num = ((b == b2) ? 5 : 51);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != 10)
					{
						num = 9;
						break;
					}
					goto IL_0c76;
				case 58:
					value.fireEventName = text;
					goto IL_01e8;
				case 65:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0857;
				case 14:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_07ba;
				case 16:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					inputKeyInfos = value.InputKeyInfos;
					conditionsCheckMode = value.checkMode;
					flag = value.forceTrigger;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					ListFormatter.DeserializePackable(ref reader, ref inputKeyInfos);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0549;
				case 50:
					value._length = fP2;
					goto IL_015b;
				case 4:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0957;
				case 12:
					value.forceTrigger = flag;
					return;
				case 7:
					if (9 <= b)
					{
						num = 27;
						break;
					}
					goto IL_091b;
				case 10:
					num = ((value == null) ? 43 : 0);
					break;
				case 60:
					if (8 <= b)
					{
						num = 2;
						break;
					}
					goto IL_094b;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 68;
						break;
					}
					goto IL_0c76;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 77;
						break;
					}
					goto IL_0c76;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 62;
						break;
					}
					goto IL_0c76;
				case 23:
					value._enable = enable;
					goto IL_07ba;
				case 71:
					value.checkMode = conditionsCheckMode;
					goto IL_0da3;
				case 45:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0746;
				case 70:
					value._uid = uid;
					goto IL_0dd1;
				case 35:
					value._startTime = fP;
					goto IL_0e0a;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 80;
						break;
					}
					goto IL_0c76;
				case 34:
					value = null;
					return;
				case 31:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 21;
						break;
					}
					return;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 75;
						break;
					}
					goto IL_0c76;
				case 81:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0581;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_0c76;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_0c76;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 52 : 59);
					}
					else
					{
						num = 34;
					}
					break;
				case 67:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0282;
				case 51:
					num = ((b > b2) ? 56 : 10);
					break;
				case 24:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					goto IL_058d;
				case 44:
					ListFormatter.DeserializePackable(ref reader, ref inputKeyInfos);
					if (b != 9)
					{
						num = 47;
						break;
					}
					goto IL_0c76;
				case 15:
					value = new CLIP_OnKeyInput();
					num = (MemoryPackSerializer.release ? 72 : 65);
					break;
				case 32:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					value.InputKeyInfos = inputKeyInfos;
					value.checkMode = conditionsCheckMode;
					value.forceTrigger = flag;
					return;
				case 74:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0e0a;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0c76;
				case 54:
					value._length = fP2;
					goto IL_0334;
				case 53:
					if (11 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 6:
					if (9 <= b)
					{
						num = 57;
						break;
					}
					goto IL_031c;
				case 72:
					if ((1) <= b)
					{
						num = 61;
						break;
					}
					goto IL_0df0;
				case 0:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					inputKeyInfos = value.InputKeyInfos;
					conditionsCheckMode = value.checkMode;
					flag = value.forceTrigger;
					goto IL_028e;
				case 43:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					inputKeyInfos = null;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)(0);
					flag = (byte)(0) != 0;
					goto IL_028e;
				case 49:
					if (8 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0dd1;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 11)
					{
					}
					goto IL_0c76;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					inputKeyInfos = ListFormatter.DeserializePackable<TKeyInput>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode, bool>(out conditionsCheckMode, out flag);
					goto IL_0328;
				case 30:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0575;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 78;
						break;
					}
					goto IL_0c76;
				case 56:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnKeyInput)), ((b2)), ((b)));
					return;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0c76;
				case 19:
					value.Name = text2;
					goto IL_0581;
				case 28:
					value.Once = once;
					goto IL_0957;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 8;
						break;
					}
					goto IL_0c76;
				case 29:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0250;
				case 41:
					value.Name = text2;
					goto IL_058d;
				case 17:
					value._startTime = fP;
					goto IL_0282;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 63;
						break;
					}
					goto IL_0c76;
				case 22:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0334;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0c76;
				case 73:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_015b;
				case 39:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_01e8;
				case 63:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 66;
						break;
					}
					goto IL_0c76;
				case 11:
					value.fireEventName = text;
					goto IL_0250;
				case 76:
					if (value == null)
					{
						goto IL_0328;
					}
					goto IL_0549;
				case 27:
					value.InputKeyInfos = inputKeyInfos;
					goto IL_091b;
				case 64:
					if (10 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0ccc;
				case 13:
					if (10 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0da3;
				case 57:
					{
						value.InputKeyInfos = inputKeyInfos;
						goto IL_031c;
					}
					IL_0746:
					num = 30;
					break;
					IL_0575:
					num = 29;
					break;
					IL_091b:
					num = 64;
					break;
					IL_0250:
					num = 73;
					break;
					IL_0857:
					num = 67;
					break;
					IL_0957:
					num = 39;
					break;
					IL_0328:
					num = 15;
					break;
					IL_028e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 37);
						break;
					}
					goto IL_0c76;
					IL_015b:
					num = 24;
					break;
					IL_0549:
					num = 32;
					break;
					IL_031c:
					num = 13;
					break;
					IL_07ba:
					num = 4;
					break;
					IL_0334:
					num = 81;
					break;
					IL_01e8:
					num = 22;
					break;
					IL_058d:
					num = 60;
					break;
					IL_0c76:
					num = 76;
					break;
					IL_0282:
					num = 14;
					break;
					IL_0ccc:
					num = 31;
					break;
					IL_0e16:
					num2 = num3;
					num = 79;
					break;
					IL_0581:
					num = 49;
					break;
					IL_0df0:
					num = 74;
					break;
					IL_0e0a:
					num = 45;
					break;
					IL_0dd1:
					num = 6;
					break;
					IL_0da3:
					num = 53;
					break;
					IL_094b:
					num = 7;
					break;
				}
			}
		}
	}
}
