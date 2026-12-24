namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("舞台Animator设参", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame/Stage")]
	[Color("2b5d34", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StageAnimatorParamNode : TriggerNode, IMemoryPackable<StageAnimatorParamNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StageAnimatorParamNodeFormatter : MemoryPackFormatter<StageAnimatorParamNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageAnimatorParamNode value)
			{
				StageAnimatorParamNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StageAnimatorParamNode value)
			{
				StageAnimatorParamNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("演员Key列表", 0)]
		[fsSerializeAs("actorKeys")]
		[MemoryPackOrder(0)]
		public List<string> actorKeys = new List<string>();

		[Game.Base.UniScript.CanvasCore.Design.Name("参数名", 0)]
		[fsSerializeAs("paramName")]
		[MemoryPackOrder(1)]
		public string paramName = string.Empty;

		[Game.Base.UniScript.CanvasCore.Design.Name("参数类型", 0)]
		[fsSerializeAs("paramType")]
		[MemoryPackOrder(2)]
		public EStageAnimatorParamType paramType;

		[Game.Base.UniScript.CanvasCore.Design.Name("Int值", 0)]
		[fsSerializeAs("intValue")]
		[MemoryPackOrder(3)]
		public int intValue;

		[Game.Base.UniScript.CanvasCore.Design.Name("Float值", 0)]
		[fsSerializeAs("floatValue")]
		[MemoryPackOrder(4)]
		public float floatValue;

		[Game.Base.UniScript.CanvasCore.Design.Name("Bool值", 0)]
		[fsSerializeAs("boolValue")]
		[MemoryPackOrder(5)]
		public bool boolValue;

		[Game.Base.UniScript.CanvasCore.Design.Name("门控演员Key(空=不门控)", 0)]
		[fsSerializeAs("gateActorKey")]
		[MemoryPackOrder(6)]
		public string gateActorKey = string.Empty;

		[Game.Base.UniScript.CanvasCore.Design.Name("门控状态名列表", 0)]
		[fsSerializeAs("gateStates")]
		[MemoryPackOrder(7)]
		public List<string> gateStates = new List<string>();

		[Game.Base.UniScript.CanvasCore.Design.Name("门控组(空=节点独占)", 0)]
		[fsSerializeAs("gateGroup")]
		[MemoryPackOrder(8)]
		public string gateGroup = string.Empty;

		static StageAnimatorParamNode()
		{
			StageAnimatorParamNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1005_default;
			__obf_state_1005_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EStageAnimatorParamType>)(new UnmanagedFormatter<EStageAnimatorParamType>()));
				return;
			__obf_state_1005_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1005_6;
				}
				goto IL_0099;
			__obf_state_1005_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_00c8;
			__obf_state_1005_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageAnimatorParamNode[]>)(new ArrayFormatter<StageAnimatorParamNode>()));
				goto IL_00fa;
			__obf_state_1005_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0099;
			__obf_state_1005_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_1005_3;
				}
				goto IL_00c8;
			__obf_state_1005_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageAnimatorParamNode>)(new StageAnimatorParamNodeFormatter()));
				goto IL_0105;
			__obf_state_1005_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StageAnimatorParamNode>())
				{
					goto __obf_state_1005_2;
				}
				goto IL_0105;
			__obf_state_1005_8:
				if (!MemoryPackFormatterProvider.IsRegistered<EStageAnimatorParamType>())
				{
					goto __obf_state_1005_4;
				}
				return;
			__obf_state_1005_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<StageAnimatorParamNode[]>())
					{
						goto __obf_state_1005_5;
					}
					goto IL_00fa;
				}
			IL_00c8:
				goto __obf_state_1005_8;
			IL_0105:
				goto __obf_state_1005_0;
			IL_0099:
				goto __obf_state_1005_7;
			IL_00fa:
				goto __obf_state_1005_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageAnimatorParamNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.actorKeys);
			writer.WriteString(value.paramName);
			writer.WriteUnmanaged(in value.paramType, in value.intValue, in value.floatValue, in value.boolValue);
			writer.WriteString(value.gateActorKey);
			writer.WriteValue(in value.gateStates);
			writer.WriteString(value.gateGroup);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StageAnimatorParamNode? value)
		{
			int num = 56;
			byte b = default;
			List<string> list = default;
			bool flag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<string> list2 = default;
			EStageAnimatorParamType eStageAnimatorParamType = default;
			int num2 = default;
			float num3 = default;
			int num4 = default;
			byte b2 = default;
			int num5 = default;
			string uID = default;
			string text3 = default;
			string grouptag = default;
			string text4 = default;
			string text5 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 57:
					if (13 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0ffd;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 14)
					{
						num = 108;
						break;
					}
					goto IL_0c19;
				case 74:
					value.gateGroup = text2;
					goto IL_10b3;
				case 104:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0c19;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 0;
						break;
					}
					goto IL_0c19;
				case 27:
					uID = null;
					text3 = null;
					grouptag = null;
					text4 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list2 = null;
					text5 = null;
					eStageAnimatorParamType = (EStageAnimatorParamType)(0);
					num2 = 0;
					num3 = 1913848805;
					flag = (byte)(0) != 0;
					text = null;
					list = null;
					text2 = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0dcc;
				case 76:
					if (11 <= b)
					{
						num = 68;
						break;
					}
					goto IL_11cd;
				case 47:
					value.gateActorKey = text;
					goto IL_0931;
				case 107:
					value._name = text3;
					goto IL_0fd9;
				case 83:
					b2 = (byte)num5;
					num = ((b != b2) ? 105 : 90);
					break;
				case 72:
					if (16 <= b)
					{
						num = 98;
						break;
					}
					return;
				case 32:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 74;
						break;
					}
					goto IL_10b3;
				case 35:
					value._UID = uID;
					goto IL_12e3;
				case 18:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0875;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStageAnimatorParamType>(out *(EStageAnimatorParamType*)((UIntPtr)(&eStageAnimatorParamType)));
					if (b != 9)
					{
						num = 100;
						break;
					}
					goto IL_0c19;
				case 103:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 96;
						break;
					}
					goto IL_0c19;
				case 66:
					value.gateGroup = text2;
					goto IL_11c1;
				case 93:
					value.intValue = num2;
					goto IL_0de3;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 7;
						break;
					}
					goto IL_0c19;
				case 79:
					if ((1) <= b)
					{
						num = 109;
						break;
					}
					goto IL_03cb;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 30;
						break;
					}
					num5 = (MemoryPackSerializer.release ? 16 : 16);
					num = 83;
					break;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 7)
					{
						num = 3;
						break;
					}
					goto IL_0c19;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0c19;
				case 22:
					if (2 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0fd9;
				case 102:
					value.gateStates = list;
					goto IL_0830;
				case 63:
					if (3 <= b)
					{
						num = 99;
						break;
					}
					goto IL_132f;
				case 34:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 103;
						break;
					}
					goto IL_0c19;
				case 64:
					value._ID = iD;
					goto IL_0a32;
				case 97:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 102;
						break;
					}
					goto IL_0830;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_0c19;
				case 4:
					value._name = text3;
					goto IL_12ef;
				case 15:
					value.gateStates = list;
					goto IL_0c3f;
				case 37:
					if (14 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0c3f;
				case 10:
					if ((12) <= b)
					{
						num = 17;
						break;
					}
					goto IL_10cb;
				case 8:
					if (9 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0466;
				case 90:
					num = ((value != null) ? 71 : 36);
					break;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStageAnimatorParamType, int, float, bool>(out *(EStageAnimatorParamType*)((UIntPtr)(&eStageAnimatorParamType)), out *(int*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_11fd;
				case 42:
					if (5 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0a32;
				case 50:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0f03;
				case 49:
					if (7 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0824;
				case 13:
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 95;
						break;
					}
					goto IL_0c19;
				case 77:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 104;
						break;
					}
					goto IL_0c19;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 14)
					{
						num = 26;
						break;
					}
					goto IL_0c19;
				case 29:
					if (6 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0216;
				case 78:
					if (10 <= b)
					{
						num = 2;
						break;
					}
					goto IL_11a9;
				case 40:
					value._tag = text4;
					goto IL_0875;
				case 109:
					value._UID = uID;
					goto IL_03cb;
				case 25:
					if (7 <= b)
					{
						num = 106;
						break;
					}
					goto IL_04f6;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 88;
						break;
					}
					goto IL_0c19;
				case 99:
					value._grouptag = grouptag;
					goto IL_132f;
				case 46:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					goto IL_1117;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 69;
						break;
					}
					goto IL_0c19;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 77;
						break;
					}
					goto IL_0c19;
				case 48:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_12e3;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 86;
						break;
					}
					goto IL_0c19;
				case 39:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0848;
				case 52:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					goto IL_03bf;
				case 60:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 66;
						break;
					}
					goto IL_11c1;
				case 55:
					if ((12) <= b)
					{
						num = 58;
						break;
					}
					goto IL_061d;
				case 68:
					value.floatValue = num3;
					goto IL_11cd;
				case 71:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text4 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list2 = value.actorKeys;
					text5 = value.paramName;
					eStageAnimatorParamType = value.paramType;
					num2 = value.intValue;
					num3 = value.floatValue;
					flag = value.boolValue;
					text = value.gateActorKey;
					list = value.gateStates;
					text2 = value.gateGroup;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStageAnimatorParamType>(out *(EStageAnimatorParamType*)((UIntPtr)(&eStageAnimatorParamType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0beb;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
						num = 92;
						break;
					}
					goto IL_0c19;
				case 16:
					value.paramType = eStageAnimatorParamType;
					goto IL_1117;
				case 98:
					value.nodeIndex = num4;
					return;
				case 2:
					value.intValue = num2;
					goto IL_11a9;
				case 51:
					value.paramName = text5;
					goto IL_03bf;
				case 82:
					if (13 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0931;
				case 53:
					value.nodeIndex = num4;
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 16;
					goto IL_0c19;
				case 84:
					num = ((value == null) ? 27 : 94);
					break;
				case 67:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0374;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStageAnimatorParamType>(out *(EStageAnimatorParamType*)((UIntPtr)(&eStageAnimatorParamType)));
					if (b != 9)
					{
						num = 87;
						break;
					}
					goto IL_0c19;
				case 21:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 73;
						break;
					}
					goto IL_0f1b;
				case 58:
					value.boolValue = flag;
					goto IL_061d;
				case 19:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 93;
						break;
					}
					goto IL_0de3;
				case 17:
					value.boolValue = flag;
					goto IL_10cb;
				case 101:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StageAnimatorParamNode)), ((b2)), ((b)));
					return;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
						num = 85;
						break;
					}
					goto IL_0c19;
				case 94:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text4 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list2 = value.actorKeys;
					text5 = value.paramName;
					eStageAnimatorParamType = value.paramType;
					num2 = value.intValue;
					num3 = value.floatValue;
					flag = value.boolValue;
					text = value.gateActorKey;
					list = value.gateStates;
					text2 = value.gateGroup;
					num4 = value.nodeIndex;
					goto IL_0dcc;
				case 96:
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 80;
						break;
					}
					goto IL_0c19;
				case 11:
					value._ID = iD;
					goto IL_0374;
				case 44:
					value.gateActorKey = text;
					goto IL_0ffd;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0f03;
				case 106:
					value.actorKeys = list2;
					goto IL_04f6;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 33;
						break;
					}
					goto IL_0c19;
				case 91:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0c19;
				case 61:
					value._inputPortValues = inputPortValues;
					goto IL_0216;
				case 108:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 59;
						break;
					}
					goto IL_0c19;
				case 3:
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 28;
						break;
					}
					goto IL_0c19;
				case 6:
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_0c19;
				case 73:
					value.floatValue = num3;
					goto IL_0f1b;
				case 30:
					value = null;
					return;
				case 70:
					value.actorKeys = list2;
					goto IL_0824;
				case 20:
					if (16 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 89:
					value.paramType = eStageAnimatorParamType;
					goto IL_0466;
				case 41:
					value._tag = text4;
					goto IL_0848;
				case 38:
					if (value != null)
					{
						goto IL_0beb;
					}
					goto IL_11fd;
				case 81:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0661;
				case 9:
					value = new StageAnimatorParamNode();
					num = (MemoryPackSerializer.release ? 79 : 48);
					break;
				case 31:
					value.paramName = text5;
					goto IL_01d7;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 16)
					{
					}
					goto IL_0c19;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 54;
						break;
					}
					goto IL_0c19;
				case 45:
					value._grouptag = grouptag;
					goto IL_0661;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 1;
						break;
					}
					goto IL_0c19;
				case 43:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_12ef;
				case 62:
					value._UID = uID;
					value._name = text3;
					value._grouptag = grouptag;
					value._tag = text4;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.actorKeys = list2;
					value.paramName = text5;
					value.paramType = eStageAnimatorParamType;
					value.intValue = num2;
					value.floatValue = num3;
					value.boolValue = flag;
					value.gateActorKey = text;
					value.gateStates = list;
					value.gateGroup = text2;
					value.nodeIndex = num4;
					return;
				case 105:
					num = ((b > b2) ? 101 : 84);
					break;
				case 24:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_01d7;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 12;
						break;
					}
					goto IL_0c19;
				case 0:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 13)
						{
							num = 75;
							break;
						}
						goto IL_0c19;
					}
					IL_0c3f:
					num = 32;
					break;
					IL_12ef:
					num = 81;
					break;
					IL_01d7:
					num = 46;
					break;
					IL_0c19:
					num = 38;
					break;
					IL_0661:
					num = 39;
					break;
					IL_0a32:
					num = 50;
					break;
					IL_132f:
					num = 18;
					break;
					IL_0830:
					num = 60;
					break;
					IL_0f1b:
					num = 10;
					break;
					IL_0374:
					num = 29;
					break;
					IL_0fd9:
					num = 63;
					break;
					IL_0beb:
					num = 62;
					break;
					IL_0931:
					num = 97;
					break;
					IL_061d:
					num = 57;
					break;
					IL_11cd:
					num = 55;
					break;
					IL_03bf:
					num = 8;
					break;
					IL_0848:
					num = 42;
					break;
					IL_03cb:
					num = 22;
					break;
					IL_0dcc:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 91);
						break;
					}
					goto IL_0c19;
					IL_1117:
					num = 78;
					break;
					IL_0de3:
					num = 21;
					break;
					IL_04f6:
					num = 24;
					break;
					IL_11a9:
					num = 76;
					break;
					IL_11c1:
					num = 72;
					break;
					IL_0216:
					num = 25;
					break;
					IL_10b3:
					num = 20;
					break;
					IL_0824:
					num = 52;
					break;
					IL_0f03:
					num = 49;
					break;
					IL_0ffd:
					num = 37;
					break;
					IL_11fd:
					num = 9;
					break;
					IL_0875:
					num = 67;
					break;
					IL_12e3:
					num = 43;
					break;
					IL_0466:
					num = 19;
					break;
					IL_10cb:
					num = 82;
					break;
				}
			}
		}
	}
}
