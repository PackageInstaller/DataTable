namespace VGame.UniScript.Impl
{
	[Name("监听按键模板", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnKeyTemplateInput : EventClip, IMemoryPackable<CLIP_OnKeyTemplateInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnKeyTemplateInputFormatter : MemoryPackFormatter<CLIP_OnKeyTemplateInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnKeyTemplateInput value)
			{
				CLIP_OnKeyTemplateInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnKeyTemplateInput value)
			{
				CLIP_OnKeyTemplateInput.Deserialize(ref reader, ref value);
			}
		}

		public bool bSetInputAbort;

		[fsSerializeAs("cm")]
		[MemoryPackOrder(0)]
		public ConditionList.ConditionsCheckMode checkMode = (ConditionList.ConditionsCheckMode)(1);

		public List<EInputKey> inputKeyInfos = new List<EInputKey>();

		[fsSerializeAs("vkeytid")]
		[MemoryPackOrder(1)]
		public int vkeyTemplateID;

		[NonSerialized]
		private static Dictionary<int, string> _infoCache;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 8;
				goto IL_0008;
				IL_0008:
				string result = default;
				object obj = default;
				int num2 = default;
				Dictionary<int, string> dictionary = default;
				Dictionary<int, string> dictionary3 = default;
				while (true)
				{
					Dictionary<int, string> dictionary2;
					int num3;
					object obj2;
					Dictionary<int, string> dictionary4;
					switch (num)
					{
					case 2:
						dictionary2 = _infoCache;
						num3 = vkeyTemplateID;
						obj2 = (result = ((CLIP_OnKeyTemplateInput)(this)).GetInfo((vkeyTemplateID)));
						if (TraceRt.On)
						{
							obj = obj2;
							num2 = num3;
							dictionary = dictionary2;
							num = 7;
							continue;
						}
						goto IL_0157;
					case 8:
						if (_infoCache == null)
						{
							num = 6;
							continue;
						}
						goto IL_0087;
					case 6:
						dictionary4 = new Dictionary<int, string>();
						if (TraceRt.On)
						{
							dictionary3 = dictionary4;
							num = 4;
							continue;
						}
						goto IL_013a;
					case 4:
						dictionary4 = dictionary3;
						TraceRt.WO((dictionary4), (409955423));
						goto IL_013a;
					case 3:
						_infoCache = dictionary3;
						goto IL_0087;
					case 7:
						dictionary2 = dictionary;
						num3 = num2;
						obj2 = obj;
						TraceRt.WS((260429825));
						goto IL_0157;
					case 1:
						dictionary[num2] = (string)obj;
						return result;
					case 0:
						{
							if (!_infoCache.TryGetValue(vkeyTemplateID, out var value))
							{
								num = 2;
								continue;
							}
							return value;
						}
						IL_0157:
						obj = obj2;
						num2 = num3;
						dictionary = dictionary2;
						num = 1;
						continue;
						IL_0087:
						num = 0;
						continue;
						IL_013a:
						dictionary3 = dictionary4;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((270419953));
				goto IL_0037;
			}
		}

		public override bool isValid
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((vkeyTemplateID)) != null;
				}
				TraceRt.E0((230532062));
				goto IL_0040;
			}
		}

		private string GetInfo(int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_0060;
			IL_0060:
			num = 0;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			CVKeyTemplate cVKeyTemplate = default;
			StringBuilder stringBuilder = default;
			string result = default;
			object obj = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += 1;
					goto IL_009e;
				case 2:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num2];
					stringBuilder.Append(ZString.Format((string)("[{0}]"), (EInputKey)((int)eInputKey)));
					if (num2 != ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						continue;
					}
					goto IL_0124;
				}
				case 0:
					stringBuilder = new StringBuilder();
					result = ((EventClip)(this)).info;
					obj = ((checkMode == ConditionList.ConditionsCheckMode.AllTrueRequired) ? "&&" : "||");
					num = 5;
					continue;
				case 5:
					text = (string)obj;
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((id));
					if (cVKeyTemplate == null)
					{
						return result;
					}
					num = 6;
					continue;
				case 4:
					stringBuilder.Append(ZString.Format((string)(" {0} "), (string)(text)));
					goto IL_0124;
				case 7:
					num = ((num2 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 2 : 1);
					continue;
				case 6:
					num2 = 0;
					goto IL_009e;
				case 1:
					{
						return stringBuilder.ToString();
					}
					IL_0124:
					num = 8;
					continue;
					IL_009e:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((-97256816), (609083175))), (id));
			goto IL_0060;
		}

		static CLIP_OnKeyTemplateInput()
		{
			CLIP_OnKeyTemplateInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2351_default;
			__obf_state_2351_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnKeyTemplateInput[]>())
				{
					goto __obf_state_2351_4;
				}
				goto IL_0026;
			__obf_state_2351_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnKeyTemplateInput>())
				{
					goto __obf_state_2351_5;
				}
				goto IL_0084;
			__obf_state_2351_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnKeyTemplateInput>)(new CLIP_OnKeyTemplateInputFormatter()));
				goto IL_0084;
			__obf_state_2351_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnKeyTemplateInput[]>)(new ArrayFormatter<CLIP_OnKeyTemplateInput>()));
				goto IL_0026;
			__obf_state_2351_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
				return;
			__obf_state_2351_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
					{
						goto __obf_state_2351_2;
					}
					return;
				}
			IL_0026:
				goto __obf_state_2351_1;
			IL_0084:
				goto __obf_state_2351_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnKeyTemplateInput? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value.checkMode, in value.vkeyTemplateID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnKeyTemplateInput? value)
		{
			int num = 32;
			int num4 = default;
			byte b2 = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			bool once = default;
			FP fP2 = default;
			int uid = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			string text2 = default;
			string text = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b2 != 10)
					{
					}
					goto IL_0645;
				case 40:
					value._id = id;
					goto IL_0a3e;
				case 75:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP2 = value._length;
					text = value.Name;
					uid = value._uid;
					conditionsCheckMode = value.checkMode;
					num4 = value.vkeyTemplateID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_0be1;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 10;
						break;
					}
					goto IL_0645;
				case 29:
					value = new CLIP_OnKeyTemplateInput();
					num = ((!MemoryPackSerializer.release) ? 52 : 12);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 16;
						break;
					}
					goto IL_0645;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != (1))
					{
						num = 7;
						break;
					}
					goto IL_0645;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 7)
					{
						num = 25;
						break;
					}
					goto IL_0645;
				case 9:
					value.Name = text;
					goto IL_02bd;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != (1))
					{
						num = 0;
						break;
					}
					goto IL_0645;
				case 38:
					if (2 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0521;
				case 63:
					value._uid = uid;
					goto IL_08ae;
				case 22:
					num = ((b2 <= b) ? 42 : 49);
					break;
				case 41:
					value.vkeyTemplateID = num4;
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 6)
					{
						num = 58;
						break;
					}
					goto IL_0645;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 7)
					{
						num = 46;
						break;
					}
					goto IL_0645;
				case 47:
					value.fireEventName = text2;
					goto IL_0b53;
				case 44:
					if (6 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_060f;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnKeyTemplateInput)), ((b)), ((b2)));
					return;
				case 50:
					if (3 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_0abb;
				case 45:
					value.Once = once;
					goto IL_027a;
				case 31:
					if (9 <= b2)
					{
						num = 59;
						break;
					}
					goto IL_04e4;
				case 20:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 72 : 54);
					}
					else
					{
						num = 20;
					}
					break;
				case 37:
					if (ExprUtility.Add((-201418147), (201418157)) <= b2)
					{
						num = 71;
						break;
					}
					return;
				case 59:
					value.checkMode = conditionsCheckMode;
					goto IL_04e4;
				case 34:
					value._uid = uid;
					goto IL_0b87;
				case 64:
					num = ((value == null) ? 69 : 75);
					break;
				case 67:
					if (10 <= b2)
					{
						num = 41;
						break;
					}
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 6)
					{
						num = 27;
						break;
					}
					goto IL_0645;
				case 23:
					value.Name = text;
					goto IL_0c18;
				case 42:
					num = ((value != null) ? 36 : 26);
					break;
				case 48:
					value.checkMode = conditionsCheckMode;
					goto IL_08d4;
				case 54:
					num3 = 10;
					goto IL_0cb5;
				case 55:
					if (4 <= b2)
					{
						num = 60;
						break;
					}
					goto IL_0691;
				case 18:
					if (9 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_08d4;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					_ = 10;
					goto IL_0645;
				case 30:
					if (7 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_02bd;
				case 74:
					if (7 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0c18;
				case 11:
					value._enable = enable;
					goto IL_0a96;
				case 26:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text2 = null;
					fP2 = default;
					text = null;
					uid = 0;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)(0);
					num4 = 0;
					goto IL_041a;
				case 66:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 8;
						break;
					}
					goto IL_0645;
				case 51:
					value._enable = enable;
					goto IL_0abb;
				case 12:
					if ((1) <= b2)
					{
						num = 40;
						break;
					}
					goto IL_0a3e;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, ConditionList.ConditionsCheckMode, int>(out uid, out conditionsCheckMode, out num4);
					goto IL_0a4a;
				case 4:
					if (2 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_0286;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b2 != 4)
					{
						num = 33;
						break;
					}
					goto IL_0645;
				case 52:
					if ((1) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0356;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b2 != 9)
					{
						num = 13;
						break;
					}
					goto IL_0645;
				case 70:
					value._length = fP2;
					goto IL_0c3c;
				case 36:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP2 = value._length;
					text = value.Name;
					uid = value._uid;
					conditionsCheckMode = value.checkMode;
					num4 = value.vkeyTemplateID;
					goto IL_041a;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 43;
						break;
					}
					goto IL_0645;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 8)
					{
						num = 21;
						break;
					}
					goto IL_0645;
				case 17:
					if (5 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_0b53;
				case 65:
					if (3 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0a96;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 8)
					{
						num = 15;
						break;
					}
					goto IL_0645;
				case 73:
					if (5 <= b2)
					{
						num = 3;
						break;
					}
					goto IL_0292;
				case 68:
					if (4 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_027a;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 56;
						break;
					}
					goto IL_0645;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b2 != 4)
					{
						num = 66;
						break;
					}
					goto IL_0645;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 1;
						break;
					}
					goto IL_0645;
				case 6:
					value._id = id;
					goto IL_0356;
				case 39:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text2;
					value._length = fP2;
					value.Name = text;
					value._uid = uid;
					value.checkMode = conditionsCheckMode;
					value.vkeyTemplateID = num4;
					return;
				case 60:
					value.Once = once;
					goto IL_0691;
				case 24:
					value._length = fP2;
					goto IL_060f;
				case 2:
					if (6 <= b2)
					{
						num = 70;
						break;
					}
					goto IL_0c3c;
				case 57:
					if (8 <= b2)
					{
						num = 63;
						break;
					}
					goto IL_08ae;
				case 71:
					value.vkeyTemplateID = num4;
					return;
				case 3:
					value.fireEventName = text2;
					goto IL_0292;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b2 != 9)
					{
						num = 35;
						break;
					}
					goto IL_0645;
				case 19:
					value._startTime = fP;
					goto IL_0286;
				case 61:
					if (8 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_0b87;
				case 72:
					num3 = 10;
					goto IL_0cb5;
				case 62:
					if (value == null)
					{
						goto IL_0a4a;
					}
					goto IL_0be1;
				case 5:
					value._startTime = fP;
					goto IL_0521;
				case 53:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 64 : 22);
						break;
					}
					IL_0645:
					num = 62;
					break;
					IL_02bd:
					num = 57;
					break;
					IL_04e4:
					num = 67;
					break;
					IL_0292:
					num = 44;
					break;
					IL_027a:
					num = 17;
					break;
					IL_0be1:
					num = 39;
					break;
					IL_0abb:
					num = 68;
					break;
					IL_0c3c:
					num = 30;
					break;
					IL_0356:
					num = 38;
					break;
					IL_060f:
					num = 74;
					break;
					IL_0286:
					num = 65;
					break;
					IL_0a4a:
					num = 29;
					break;
					IL_0b53:
					num = 2;
					break;
					IL_041a:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 14);
						break;
					}
					goto IL_0645;
					IL_0a96:
					num = 55;
					break;
					IL_0a3e:
					num = 4;
					break;
					IL_0691:
					num = 73;
					break;
					IL_0cb5:
					num2 = num3;
					num = 53;
					break;
					IL_08d4:
					num = 37;
					break;
					IL_08ae:
					num = 31;
					break;
					IL_0c18:
					num = 61;
					break;
					IL_0521:
					num = 50;
					break;
					IL_0b87:
					num = 18;
					break;
				}
			}
		}
	}
}
