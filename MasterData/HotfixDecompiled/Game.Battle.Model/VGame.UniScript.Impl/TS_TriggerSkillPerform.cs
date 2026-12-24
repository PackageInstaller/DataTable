namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Name("触发技能表演", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("触发一次指定类型的技能表演，可选择是否用输入的Value重载数值。表演过程中依次发出回合开始/攻击前/攻击开始/输入结束/攻击结束等事件；不可用时走CannotUse。Reset可提前取消。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_TriggerSkillPerform : ATargetScriptBase, IMemoryPackable<TS_TriggerSkillPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_TriggerSkillPerformFormatter : MemoryPackFormatter<TS_TriggerSkillPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_TriggerSkillPerform value)
			{
				TS_TriggerSkillPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_TriggerSkillPerform value)
			{
				TS_TriggerSkillPerform.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("perform")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public cfg.Perform.EPerformType perform;

		[fsSerializeAs("bo")]
		[MemoryPackOrder(1)]
		public bool bOverride;

		public ValueInput<int> Value;

		public ValueInput<FP> randNumPort;

		public ValueInput<int> idxPort;

		public ValueInput<bool> ContinuePort;

		public ValueInput<bool> bIgnoreConditionPort;

		[Name("启用指定等级", 0)]
		[fsSerializeAs("bl")]
		[MemoryPackOrder(2)]
		public bool bNeedLevel;

		[Name("指定等级", 0)]
		[fsSerializeAs("l")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("bNeedLevel", 1)]
		public List<int> levels = new List<int>();

		[Name("统计与充能归属技能", 0)]
		[fsSerializeAs("sp")]
		[MemoryPackOrder(4)]
		public int statPskillId;

		[Name("不参与计数", 0)]
		[fsSerializeAs("skipSkillUseCount")]
		[MemoryPackOrder(5)]
		public bool bSkipSkillUseCount;

		[NonSerialized]
		public FlowInput In;

		[NonSerialized]
		public new FlowInput Reset;

		[NonSerialized]
		public FlowOutput TurnStart;

		[NonSerialized]
		public FlowOutput PreAttackStart;

		[NonSerialized]
		public FlowOutput AttackStart;

		[NonSerialized]
		public FlowOutput AtkInputOver;

		[NonSerialized]
		public FlowOutput AttackEnd;

		[NonSerialized]
		public FlowOutput CannotUse;

		[NonSerialized]
		public new FlowOutput Fail;

		[NonSerialized]
		public int regID = -1;

		[NonSerialized]
		public int lastRegID = -1;

		[NonSerialized]
		public PassiveSkillInstance resolvedStatOwner;

		[NonSerialized]
		public bool bStatOwnerErrorLogged;

		static TS_TriggerSkillPerform()
		{
			TS_TriggerSkillPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2259_default;
			__obf_state_2259_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0098;
			__obf_state_2259_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2259_9;
				}
				return;
			__obf_state_2259_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2259_0;
				}
				goto IL_0098;
			__obf_state_2259_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2259_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_TriggerSkillPerform[]>)(new ArrayFormatter<TS_TriggerSkillPerform>()));
				goto IL_008d;
			__obf_state_2259_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_TriggerSkillPerform>())
				{
					goto __obf_state_2259_4;
				}
				goto IL_00cd;
			__obf_state_2259_8:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_TriggerSkillPerform[]>())
				{
					goto __obf_state_2259_7;
				}
				goto IL_008d;
			__obf_state_2259_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2259_6;
				}
				goto IL_005b;
			__obf_state_2259_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				goto IL_005b;
			__obf_state_2259_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_TriggerSkillPerform>)(new TS_TriggerSkillPerformFormatter()));
					goto IL_00cd;
				}
			IL_005b:
				goto __obf_state_2259_3;
			IL_0098:
				goto __obf_state_2259_2;
			IL_00cd:
				goto __obf_state_2259_8;
			IL_008d:
				goto __obf_state_2259_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_TriggerSkillPerform? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.perform, in value.bOverride, in value.bNeedLevel);
			writer.WriteValue(in value.levels);
			writer.WriteUnmanaged(in value.statPskillId, in value.bSkipSkillUseCount, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_TriggerSkillPerform? value)
		{
			int num = 25;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			cfg.Perform.EPerformType ePerformType = default;
			bool flag = default;
			bool flag2 = default;
			List<int> list = default;
			int num3 = default;
			bool flag3 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 90;
						break;
					}
					goto IL_051f;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					ePerformType = value.perform;
					flag = value.bOverride;
					flag2 = value.bNeedLevel;
					list = value.levels;
					num3 = value.statPskillId;
					flag3 = value.bSkipSkillUseCount;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_0c66;
				case 37:
					value.bSkipSkillUseCount = flag3;
					goto IL_0b3d;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_051f;
				case 7:
					value.bSkipSkillUseCount = flag3;
					goto IL_077d;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 10)
					{
						num = 52;
						break;
					}
					goto IL_051f;
				case 63:
					if (value == null)
					{
						goto IL_038c;
					}
					goto IL_0c66;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_051f;
				case 80:
					value = null;
					return;
				case 18:
					value._ID = iD;
					goto IL_064b;
				case 54:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0789;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 3;
						break;
					}
					goto IL_051f;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 71;
						break;
					}
					goto IL_051f;
				case 83:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType, bool, bool>(out ePerformType, out flag, out flag2);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out num3, out flag3, out num4);
					goto IL_038c;
				case 56:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0ca1;
				case 81:
					value._name = text;
					goto IL_08f0;
				case 38:
					value._name = text;
					goto IL_0505;
				case 17:
					value._UID = uID;
					goto IL_0a19;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 13)
					{
					}
					goto IL_051f;
				case 50:
					if (6 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0c17;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 24;
						break;
					}
					goto IL_051f;
				case 49:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0c5a;
				case 26:
					if (2 <= b)
					{
						num = 81;
						break;
					}
					goto IL_08f0;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					_ = 13;
					goto IL_051f;
				case 58:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0505;
				case 91:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					ePerformType = value.perform;
					flag = value.bOverride;
					flag2 = value.bNeedLevel;
					list = value.levels;
					num3 = value.statPskillId;
					flag3 = value.bSkipSkillUseCount;
					num4 = value.nodeIndex;
					goto IL_0e80;
				case 82:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.perform = ePerformType;
					value.bOverride = flag;
					value.bNeedLevel = flag2;
					value.levels = list;
					value.statPskillId = num3;
					value.bSkipSkillUseCount = flag3;
					value.nodeIndex = num4;
					return;
				case 43:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0a19;
				case 72:
					value.bOverride = flag;
					goto IL_04f9;
				case 8:
					if (9 <= b)
					{
						num = 77;
						break;
					}
					goto IL_05c5;
				case 33:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_09d9;
				case 6:
					if (3 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0cad;
				case 77:
					value.bNeedLevel = flag2;
					goto IL_05c5;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 87;
						break;
					}
					goto IL_051f;
				case 84:
					value._inputPortValues = inputPortValues;
					goto IL_0c17;
				case 70:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 68;
						break;
					}
					goto IL_051f;
				case 78:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_TriggerSkillPerform)), ((b2)), ((b)));
					return;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != (12))
					{
						num = 19;
						break;
					}
					goto IL_051f;
				case 48:
					if (13 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 4:
					value._UID = uID;
					goto IL_0c0b;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_051f;
				case 21:
					if (11 <= b)
					{
						num = 61;
						break;
					}
					goto IL_03e9;
				case 55:
					value.levels = list;
					goto IL_0c72;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_051f;
				case 62:
					value.nodeIndex = num4;
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_051f;
				case 68:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_051f;
				case 75:
					if (10 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0c72;
				case 30:
					value.perform = ePerformType;
					goto IL_0bbc;
				case 89:
					value._tag = text2;
					goto IL_0df4;
				case 32:
					value.nodeIndex = num4;
					return;
				case 66:
					if ((12) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0b3d;
				case 47:
					value._grouptag = grouptag;
					goto IL_0c2f;
				case 20:
					value.statPskillId = num3;
					goto IL_0c5a;
				case 73:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_077d;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 9)
					{
						num = 79;
						break;
					}
					goto IL_051f;
				case 2:
					value = new TS_TriggerSkillPerform();
					num = ((!MemoryPackSerializer.release) ? 43 : 46);
					break;
				case 40:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0a60;
				case 5:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0c2f;
				case 60:
					num = ((value == null) ? 83 : 11);
					break;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 70;
						break;
					}
					goto IL_051f;
				case 22:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0bbc;
				case 35:
					if (8 <= b)
					{
						num = 72;
						break;
					}
					goto IL_04f9;
				case 1:
					value.perform = ePerformType;
					goto IL_0a60;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 9)
					{
						num = 76;
						break;
					}
					goto IL_051f;
				case 42:
					if (10 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0c23;
				case 29:
					value.levels = list;
					goto IL_0c23;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 67;
						break;
					}
					goto IL_051f;
				case 12:
					value._ID = iD;
					goto IL_0789;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 11)
					{
						num = 85;
						break;
					}
					goto IL_051f;
				case 41:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0e97;
				case 61:
					value.statPskillId = num3;
					goto IL_03e9;
				case 87:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_051f;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_051f;
				case 36:
					if (13 <= b)
					{
						num = 62;
						break;
					}
					return;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 28;
						break;
					}
					goto IL_051f;
				case 34:
					num = ((b > b2) ? 78 : 86);
					break;
				case 16:
					value.bNeedLevel = flag2;
					goto IL_0421;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_09d9;
				case 74:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0421;
				case 86:
					num = ((value == null) ? 45 : 91);
					break;
				case 31:
					value._tag = text2;
					goto IL_0e97;
				case 10:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_064b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 80;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 13 : 13);
					num = 44;
					break;
				case 14:
					value.bOverride = flag;
					goto IL_0ca1;
				case 45:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					ePerformType = (cfg.Perform.EPerformType)(0);
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					list = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = 0;
					goto IL_0e80;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_051f;
				case 69:
					if (4 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0df4;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 64;
						break;
					}
					goto IL_051f;
				case 44:
					b2 = (byte)num2;
					num = ((b == b2) ? 60 : 34);
					break;
				case 88:
					value._grouptag = grouptag;
					goto IL_0cad;
				case 46:
					{
						if ((1) <= b)
						{
							num = 4;
							break;
						}
						goto IL_0c0b;
					}
					IL_0cad:
					num = 69;
					break;
					IL_064b:
					num = 50;
					break;
					IL_09d9:
					num = 40;
					break;
					IL_05c5:
					num = 75;
					break;
					IL_04f9:
					num = 8;
					break;
					IL_0e80:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 53);
						break;
					}
					goto IL_051f;
					IL_0c66:
					num = 82;
					break;
					IL_0421:
					num = 42;
					break;
					IL_038c:
					num = 2;
					break;
					IL_0e97:
					num = 10;
					break;
					IL_0c5a:
					num = 66;
					break;
					IL_0c23:
					num = 49;
					break;
					IL_077d:
					num = 48;
					break;
					IL_0c17:
					num = 22;
					break;
					IL_0a19:
					num = 58;
					break;
					IL_0a60:
					num = 35;
					break;
					IL_0505:
					num = 5;
					break;
					IL_08f0:
					num = 6;
					break;
					IL_0c2f:
					num = 41;
					break;
					IL_0df4:
					num = 54;
					break;
					IL_0bbc:
					num = 56;
					break;
					IL_051f:
					num = 63;
					break;
					IL_0ca1:
					num = 74;
					break;
					IL_0c72:
					num = 21;
					break;
					IL_03e9:
					num = 73;
					break;
					IL_0c0b:
					num = 26;
					break;
					IL_0b3d:
					num = 36;
					break;
					IL_0789:
					num = 33;
					break;
				}
			}
		}
	}
}
