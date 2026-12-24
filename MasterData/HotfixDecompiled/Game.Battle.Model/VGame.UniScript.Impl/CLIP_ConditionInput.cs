namespace VGame.UniScript.Impl
{
	[Name("Condition Input", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_ConditionInput : EventClip, IMemoryPackable<CLIP_ConditionInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ConditionInputFormatter : MemoryPackFormatter<CLIP_ConditionInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ConditionInput value)
			{
				CLIP_ConditionInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ConditionInput value)
			{
				CLIP_ConditionInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("scs")]
		[MemoryPackOrder(-2)]
		[MemoryPackInclude]
		public List<ConditionTask> startConditions;

		[fsSerializeAs("cms")]
		[MemoryPackOrder(-3)]
		[fsHideInInspector]
		public ConditionList.ConditionsCheckMode checkMode_s;

		[fsSerializeAs("tcs")]
		[MemoryPackOrder(-1)]
		[MemoryPackInclude]
		public List<ConditionTask> updateConditions;

		[fsSerializeAs("cmu")]
		[MemoryPackOrder(-4)]
		[fsHideInInspector]
		public ConditionList.ConditionsCheckMode checkMode_u;

		[DevOnly]
		[fsSerializeAs("bde")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		public bool bDebug;

		[DevOnly]
		[fsSerializeAs("bd")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		public bool bDebugResult;

		[fsSerializeAs("cg")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public List<CancelInputGroup> cancelInputGroups;

		[NonSerialized]
		public bool bNeedCancel_s;

		[NonSerialized]
		public bool bNeedCancel_t;

		[NonSerialized]
		public FP targetTime;

		[NonSerialized]
		public EInputKey targetKey;

		public CLIP_ConditionInput()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					startConditions = new List<ConditionTask>();
					checkMode_s = (ConditionList.ConditionsCheckMode)(1);
					updateConditions = new List<ConditionTask>();
					checkMode_u = (ConditionList.ConditionsCheckMode)ExprUtility.Xor((-2097817526), (-2097817525));
					bDebug = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					cancelInputGroups = new List<CancelInputGroup>();
					targetTime = (FP)(0);
					base..ctor();
					num = ((updateConditions.Count != 0) ? 1 : 0);
					break;
				case 0:
				{
					cfg.script.CT_CompareNumeric cT_CompareNumeric = ScriptUtil.GetConditionTask((System.Type)(typeof(cfg.script.CT_CompareNumeric))) as cfg.script.CT_CompareNumeric;
					cT_CompareNumeric.Invert = (byte)(1) != 0;
					cT_CompareNumeric.Nid = (cfg.numeric.ENumericId)80;
					cT_CompareNumeric.Value = (FP)(0);
					cT_CompareNumeric.CmpType = (cfg.script.ENumericCmpType)(1);
					cT_CompareNumeric.IsTeam = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					cT_CompareNumeric.IsEnemy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					CT_IsCurAttker cT_IsCurAttker = ScriptUtil.GetConditionTask((System.Type)(typeof(CT_IsCurAttker))) as CT_IsCurAttker;
					cT_IsCurAttker.Invert = (byte)(1) != 0;
					cT_IsCurAttker.isEnemy = (byte)(0) != 0;
					updateConditions.Add(cT_CompareNumeric);
					updateConditions.Add(cT_IsCurAttker);
					return;
				}
				case 1:
					Log.Error((string)("CLIP_ConditionInput Init"));
					return;
				}
			}
		}

		static CLIP_ConditionInput()
		{
			CLIP_ConditionInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2332_default;
			__obf_state_2332_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CancelInputGroup>>)(new ListFormatter<CancelInputGroup>()));
				return;
			__obf_state_2332_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
				goto IL_00fa;
			__obf_state_2332_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
				{
					goto __obf_state_2332_1;
				}
				goto IL_00fa;
			__obf_state_2332_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ConditionInput>())
				{
					goto __obf_state_2332_9;
				}
				goto IL_00d0;
			__obf_state_2332_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CancelInputGroup>>())
				{
					goto __obf_state_2332_4;
				}
				return;
			__obf_state_2332_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ConditionInput>)(new CLIP_ConditionInputFormatter()));
				goto IL_00d0;
			__obf_state_2332_8:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ConditionInput[]>())
				{
					goto __obf_state_2332_0;
				}
				goto IL_0084;
			__obf_state_2332_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ConditionTask>>())
				{
					goto __obf_state_2332_7;
				}
				goto IL_0121;
			__obf_state_2332_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ConditionInput[]>)(new ArrayFormatter<CLIP_ConditionInput>()));
				goto IL_0084;
			__obf_state_2332_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ConditionTask>>)(new ListFormatter<ConditionTask>()));
					goto IL_0121;
				}
			IL_0121:
				goto __obf_state_2332_3;
			IL_0084:
				goto __obf_state_2332_5;
			IL_00fa:
				goto __obf_state_2332_6;
			IL_00d0:
				goto __obf_state_2332_8;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ConditionInput? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 13 : ExprUtility.Xor((2145438344), (2145438343)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value.checkMode_u, in value.checkMode_s);
			writer.WriteValue(in value.startConditions);
			writer.WriteValue(in value.updateConditions);
			ListFormatter.SerializePackable(ref writer, value.cancelInputGroups);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value.bDebugResult);
			}
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value.bDebug);
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ConditionInput? value)
		{
			int num = 53;
			bool flag = default;
			string text = default;
			byte b = default;
			byte b2 = default;
			bool enable = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode2 = default;
			bool flag2 = default;
			List<ConditionTask> list2 = default;
			List<CancelInputGroup> list3 = default;
			int id = default;
			int uid = default;
			FP fP2 = default;
			bool once = default;
			string text2 = default;
			FP fP = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			List<ConditionTask> list = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 42:
					flag = value.bDebugResult;
					goto IL_0c17;
				case 83:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 67;
						break;
					}
					goto IL_0d32;
				case 107:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ConditionInput)), ((b2)), ((b)));
					return;
				case 18:
					value._enable = enable;
					goto IL_0a0b;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode2);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 35;
						break;
					}
					goto IL_0d32;
				case 16:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_13a6;
				case 88:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 81;
						break;
					}
					goto IL_0ca9;
				case 31:
					value.startConditions = list2;
					goto IL_0732;
				case 65:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_0d32;
				case 114:
					value.cancelInputGroups = list3;
					return;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_0d32;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 90;
						break;
					}
					goto IL_0d32;
				case 95:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_094f;
				case 55:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP = value._length;
					text = value.Name;
					uid = value._uid;
					conditionsCheckMode = value.checkMode_u;
					conditionsCheckMode2 = value.checkMode_s;
					list2 = value.startConditions;
					list = value.updateConditions;
					list3 = value.cancelInputGroups;
					num = ((!MemoryPackSerializer.release) ? 93 : 42);
					break;
				case 24:
					value.bDebug = flag2;
					return;
				case 81:
					value.bDebugResult = flag;
					goto IL_0ca9;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0d32;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 102;
						break;
					}
					goto IL_0d32;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0f5a;
				case 49:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)(0) != 0;
					once = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text2 = null;
					fP = default;
					text = null;
					uid = 0;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)(0);
					conditionsCheckMode2 = (ConditionList.ConditionsCheckMode)(0);
					list2 = null;
					list = null;
					list3 = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_13a6;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 72;
						break;
					}
					goto IL_0d32;
				case 96:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_130d;
				case 47:
					if (5 <= b)
					{
						num = 87;
						break;
					}
					goto IL_035c;
				case 21:
					value._uid = uid;
					goto IL_0a9b;
				case 43:
					if ((12) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0374;
				case 116:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP = value._length;
					text = value.Name;
					uid = value._uid;
					conditionsCheckMode = value.checkMode_u;
					conditionsCheckMode2 = value.checkMode_s;
					list2 = value.startConditions;
					list = value.updateConditions;
					list3 = value.cancelInputGroups;
					num = ((!MemoryPackSerializer.release) ? 39 : 22);
					break;
				case 0:
					if ((12) <= b)
					{
						num = 5;
						break;
					}
					goto IL_01f7;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 110;
						break;
					}
					goto IL_0d32;
				case 40:
					num = ((value != null) ? 116 : 49);
					break;
				case 7:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 24;
						break;
					}
					return;
				case 108:
					if (value != null)
					{
						goto IL_0f9d;
					}
					goto IL_104c;
				case 112:
					value.fireEventName = text2;
					goto IL_1435;
				case 4:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					_ = 13;
					goto IL_0d32;
				case 27:
					if (11 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0732;
				case 45:
					if (5 <= b)
					{
						num = 112;
						break;
					}
					goto IL_1435;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode2);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 13;
						break;
					}
					goto IL_0d32;
				case 39:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0a31;
				case 44:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text2;
					value._length = fP;
					value.Name = text;
					value._uid = uid;
					value.checkMode_u = conditionsCheckMode;
					value.checkMode_s = conditionsCheckMode2;
					value.startConditions = list2;
					value.updateConditions = list;
					value.cancelInputGroups = list3;
					if (MemoryPackSerializer.release)
					{
						num = 37;
						break;
					}
					goto IL_1325;
				case 82:
					flag2 = value.bDebug;
					goto IL_13a6;
				case 33:
					flag = (byte)(0) != 0;
					goto IL_0b6e;
				case 74:
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
					}
					goto IL_0d32;
				case 58:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 13)
					{
						if (!MemoryPackSerializer.release)
						{
							num = 41;
							break;
						}
						goto IL_025e;
					}
					goto IL_0d32;
				case 99:
					if (b == 14)
					{
						goto IL_0d32;
					}
					if (!MemoryPackSerializer.release)
					{
						num = 77;
						break;
					}
					goto IL_10e7;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_10e7;
				case 80:
					num = ((b > b2) ? 107 : 40);
					break;
				case 52:
					value._enable = enable;
					goto IL_0b93;
				case 87:
					value.fireEventName = text2;
					goto IL_035c;
				case 37:
					value.bDebugResult = flag;
					goto IL_1325;
				case 62:
					value.startConditions = list2;
					goto IL_087b;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != 9)
					{
						num = 30;
						break;
					}
					goto IL_0d32;
				case 68:
					value.checkMode_s = conditionsCheckMode2;
					goto IL_094f;
				case 70:
					if (4 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0ddf;
				case 12:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07aa;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_0d32;
				case 78:
					flag2 = (byte)(0) != 0;
					goto IL_104c;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 6)
					{
						num = 83;
						break;
					}
					goto IL_0d32;
				case 94:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b93;
				case 20:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_12f5;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != 9)
					{
						num = 113;
						break;
					}
					goto IL_0d32;
				case 15:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0997;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_0d32;
				case 54:
					if (13 <= b)
					{
						num = 51;
						break;
					}
					goto IL_1301;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_025e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						if (MemoryPackSerializer.release)
						{
							num3 = 13;
							goto IL_1473;
						}
						num = 101;
						break;
					}
					num = 17;
					break;
				case 101:
					num3 = 0x7FE0CA88 ^ 2145438343;
					goto IL_1473;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0d32;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != (12))
					{
						num = 58;
						break;
					}
					goto IL_0d32;
				case 36:
					num = ((value == null) ? 100 : 55);
					break;
				case 76:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_04c0;
				case 89:
					value._length = fP;
					goto IL_0dad;
				case 19:
					value.checkMode_u = conditionsCheckMode;
					goto IL_079e;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 73;
						break;
					}
					goto IL_0ce1;
				case 11:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_0d11;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP2, out enable, out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, ConditionList.ConditionsCheckMode, ConditionList.ConditionsCheckMode>(out uid, out conditionsCheckMode, out conditionsCheckMode2);
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ConditionTask>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ConditionTask>>();
					list3 = ListFormatter.DeserializePackable<CancelInputGroup>(ref reader);
					num = ((!MemoryPackSerializer.release) ? 111 : 33);
					break;
				case 22:
					flag = value.bDebugResult;
					goto IL_0a31;
				case 51:
					value.cancelInputGroups = list3;
					goto IL_1301;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 109;
						break;
					}
					goto IL_0d32;
				case 98:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0a0b;
				case 6:
					value._length = fP;
					goto IL_1369;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 79;
						break;
					}
					goto IL_0d32;
				case 61:
					if (9 <= b)
					{
						num = 19;
						break;
					}
					goto IL_079e;
				case 115:
					if (6 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0dad;
				case 64:
					value._uid = uid;
					goto IL_0d95;
				case 84:
					value.Once = once;
					goto IL_0ddf;
				case 32:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0d95;
				case 73:
					value.Once = once;
					goto IL_0ce1;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_104c;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 104;
						break;
					}
					goto IL_0d32;
				case 85:
					value.Name = text;
					goto IL_130d;
				case 38:
					value._startTime = fP2;
					goto IL_07aa;
				case 1:
					value.bDebug = flag2;
					return;
				case 28:
					value.checkMode_u = conditionsCheckMode;
					goto IL_0997;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0d32;
				case 14:
					flag2 = (byte)(0) != 0;
					goto IL_0ed2;
				case 71:
					value.checkMode_s = conditionsCheckMode2;
					goto IL_0d11;
				case 105:
					b2 = (byte)num2;
					num = ((b != b2) ? 80 : 36);
					break;
				case 92:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_1369;
				case 34:
					if (13 <= b)
					{
						num = 114;
						break;
					}
					return;
				case 103:
					if (7 <= b)
					{
						num = 69;
						break;
					}
					goto IL_064f;
				case 50:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 62;
						break;
					}
					goto IL_087b;
				case 111:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0b6e;
				case 46:
					flag2 = value.bDebug;
					goto IL_0ed2;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != (12))
					{
						num = 4;
						break;
					}
					goto IL_0d32;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (!MemoryPackSerializer.release)
					{
						num = 2;
						break;
					}
					goto IL_0f5a;
				case 93:
					flag = (byte)(0) != 0;
					goto IL_0c17;
				case 56:
					value._id = id;
					goto IL_12f5;
				case 17:
					value = null;
					return;
				case 91:
					value._id = id;
					goto IL_04cc;
				case 5:
					value.updateConditions = list;
					goto IL_01f7;
				case 66:
					value.updateConditions = list;
					goto IL_0374;
				case 69:
					value.Name = text;
					goto IL_064f;
				case 86:
					if ((1) <= b)
					{
						num = 91;
						break;
					}
					goto IL_04cc;
				case 25:
					value._startTime = fP2;
					goto IL_04c0;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_0d32;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 97;
						break;
					}
					goto IL_0d32;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_0f9d;
				case 75:
					value = new CLIP_ConditionInput();
					num = (MemoryPackSerializer.release ? 86 : 20);
					break;
				case 26:
					{
						if (8 <= b)
						{
							num = 21;
							break;
						}
						goto IL_0a9b;
					}
					IL_1325:
					if (MemoryPackSerializer.release)
					{
						num = 1;
						break;
					}
					return;
					IL_0c17:
					num = ((!MemoryPackSerializer.release) ? 14 : 46);
					break;
					IL_0a31:
					num = (MemoryPackSerializer.release ? 82 : 16);
					break;
					IL_0d32:
					num = 108;
					break;
					IL_04cc:
					num = 12;
					break;
					IL_094f:
					num = 27;
					break;
					IL_064f:
					num = 32;
					break;
					IL_0ed2:
					num = 117;
					break;
					IL_1435:
					num = 115;
					break;
					IL_104c:
					num = 75;
					break;
					IL_0d95:
					num = 61;
					break;
					IL_1369:
					num = 96;
					break;
					IL_0d11:
					num = 50;
					break;
					IL_0ce1:
					num = 45;
					break;
					IL_079e:
					num = 11;
					break;
					IL_0dad:
					num = 103;
					break;
					IL_01f7:
					num = 54;
					break;
					IL_04c0:
					num = 94;
					break;
					IL_0a0b:
					num = 70;
					break;
					IL_0732:
					num = 43;
					break;
					IL_0374:
					num = 34;
					break;
					IL_0a9b:
					num = 15;
					break;
					IL_1473:
					num2 = num3;
					num = 105;
					break;
					IL_1301:
					num = 88;
					break;
					IL_035c:
					num = 92;
					break;
					IL_0997:
					num = 95;
					break;
					IL_12f5:
					num = 76;
					break;
					IL_130d:
					num = 26;
					break;
					IL_0ca9:
					num = 7;
					break;
					IL_07aa:
					num = 98;
					break;
					IL_0ddf:
					num = 47;
					break;
					IL_0f5a:
					if (!MemoryPackSerializer.release)
					{
						num = 60;
						break;
					}
					goto IL_0f9d;
					IL_087b:
					num = 0;
					break;
					IL_0b93:
					num = 59;
					break;
					IL_0f9d:
					num = 44;
					break;
					IL_13a6:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 106 : 10);
						break;
					}
					goto IL_0d32;
					IL_10e7:
					num = 74;
					break;
					IL_025e:
					num = 99;
					break;
					IL_0b6e:
					num = ((!MemoryPackSerializer.release) ? 63 : 78);
					break;
				}
			}
		}
	}
}
