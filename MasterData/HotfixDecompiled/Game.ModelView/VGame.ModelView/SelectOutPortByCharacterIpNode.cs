namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("根据传入的角色IP选择输出节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SelectOutPortByCharacterIpNode : CutsceneNodeBase, IMemoryPackable<SelectOutPortByCharacterIpNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SelectOutPortByCharacterIpNodeFormatter : MemoryPackFormatter<SelectOutPortByCharacterIpNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectOutPortByCharacterIpNode value)
			{
				SelectOutPortByCharacterIpNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SelectOutPortByCharacterIpNode value)
			{
				SelectOutPortByCharacterIpNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Dictionary<int, FlowOutput> ipOutPorts = new Dictionary<int, FlowOutput>();

		[NonSerialized]
		public ValueInput<int> ipInput;

		[fsSerializeAs("OutIPCharacterEnums")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("IP角色引脚定义", 0)]
		[HideInInspector]
		public List<int> OutIPCharacterEnums = new List<int>();

		static SelectOutPortByCharacterIpNode()
		{
			SelectOutPortByCharacterIpNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_997_default;
			__obf_state_997_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_997_7;
				}
				return;
			__obf_state_997_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_997_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SelectOutPortByCharacterIpNode[]>())
				{
					goto __obf_state_997_3;
				}
				goto IL_009e;
			__obf_state_997_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_00fa;
			__obf_state_997_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SelectOutPortByCharacterIpNode>())
				{
					goto __obf_state_997_0;
				}
				goto IL_0105;
			__obf_state_997_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SelectOutPortByCharacterIpNode[]>)(new ArrayFormatter<SelectOutPortByCharacterIpNode>()));
				goto IL_009e;
			__obf_state_997_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0047;
			__obf_state_997_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_997_5;
				}
				goto IL_00fa;
			__obf_state_997_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SelectOutPortByCharacterIpNode>)(new SelectOutPortByCharacterIpNodeFormatter()));
				goto IL_0105;
			__obf_state_997_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_997_6;
					}
					goto IL_0047;
				}
			IL_009e:
				goto __obf_state_997_4;
			IL_0047:
				goto __obf_state_997_9;
			IL_0105:
				goto __obf_state_997_2;
			IL_00fa:
				goto __obf_state_997_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectOutPortByCharacterIpNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (12) : (12));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteValue(in value.OutIPCharacterEnums);
			writer.WriteUnmanaged(in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SelectOutPortByCharacterIpNode? value)
		{
			int num = 58;
			List<int> outIPCharacterEnums = default;
			byte b2 = default;
			int num4 = default;
			byte b = default;
			int num2 = default;
			List<string> showGoList = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int graphIndex = default;
			List<string> hideGoList = default;
			string text3 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 61:
					value.OutIPCharacterEnums = outIPCharacterEnums;
					goto IL_0e54;
				case 83:
					b2 = (byte)num4;
					num = ((b != b2) ? 46 : 55);
					break;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SelectOutPortByCharacterIpNode)), ((b2)), ((b)));
					return;
				case 79:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_0dcf;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0dcf;
				case 62:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_06e9;
				case 20:
					value = null;
					return;
				case 3:
					value._name = text;
					goto IL_06e9;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_0dcf;
				case 22:
					value.nodeIndex = num2;
					goto IL_09e0;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0dcf;
				case 19:
					if (9 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0c67;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != (12))
					{
					}
					goto IL_0dcf;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0513;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					outIPCharacterEnums = value.OutIPCharacterEnums;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&outIPCharacterEnums)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0ddb;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					outIPCharacterEnums = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0ec8;
				case 26:
					value.res = text3;
					goto IL_0c2a;
				case 16:
					value.GraphIndex = graphIndex;
					goto IL_097f;
				case 44:
					if (9 <= b)
					{
						num = 22;
						break;
					}
					goto IL_09e0;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 69;
						break;
					}
					goto IL_0dcf;
				case 54:
					if (10 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0577;
				case 45:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0257;
				case 86:
					if (11 <= b)
					{
						num = 57;
						break;
					}
					goto IL_01b7;
				case 1:
					if ((12) <= b)
					{
						num = 24;
						break;
					}
					return;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_0dcf;
				case 87:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					outIPCharacterEnums = value.OutIPCharacterEnums;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_05f3;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0dcf;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0dcf;
				case 81:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0cbe;
				case 31:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text3 = null;
					outIPCharacterEnums = null;
					num2 = 0;
					graphIndex = ExprUtility.Multiply((-1691519837), (0));
					hideGoList = null;
					showGoList = null;
					goto IL_05f3;
				case 60:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.OutIPCharacterEnums = outIPCharacterEnums;
					value.nodeIndex = num2;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 8;
						break;
					}
					goto IL_0dcf;
				case 18:
					value.nodeIndex = num2;
					goto IL_0c67;
				case 11:
					num3 = 12;
					goto IL_0f40;
				case 14:
					value.HideGoList = hideGoList;
					goto IL_0a47;
				case 84:
					value = new SelectOutPortByCharacterIpNode();
					num = ((!MemoryPackSerializer.release) ? 0 : 15);
					break;
				case 64:
					if (8 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0206;
				case 25:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0c2a;
				case 33:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_0dcf;
				case 73:
					if (11 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0a47;
				case 32:
					value._grouptag = grouptag;
					goto IL_0e3c;
				case 70:
					if ((12) <= b)
					{
						num = 85;
						break;
					}
					return;
				case 74:
					value._inputPortValues = inputPortValues;
					goto IL_0cbe;
				case 21:
					value.res = text3;
					goto IL_0257;
				case 17:
					value.OutIPCharacterEnums = outIPCharacterEnums;
					goto IL_0206;
				case 72:
					if (4 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0b26;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0dcf;
				case 2:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_097f;
				case 46:
					num = ((b <= b2) ? 78 : 28);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&outIPCharacterEnums)));
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_0dcf;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_0dcf;
				case 80:
					value._UID = uID;
					goto IL_0c19;
				case 67:
					value._tag = text2;
					goto IL_0b26;
				case 41:
					value._ID = iD;
					goto IL_07b8;
				case 0:
					if ((1) <= b)
					{
						num = 80;
						break;
					}
					goto IL_0c19;
				case 7:
					if (value != null)
					{
						goto IL_0ddb;
					}
					goto IL_0ec8;
				case 75:
					value.GraphIndex = graphIndex;
					goto IL_0577;
				case 36:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07b8;
				case 85:
					value.ShowGoList = showGoList;
					return;
				case 51:
					value._name = text;
					goto IL_0355;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 47 : 11);
					}
					else
					{
						num = 20;
					}
					break;
				case 39:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_055f;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 63;
						break;
					}
					goto IL_0dcf;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 10)
					{
						num = 23;
						break;
					}
					goto IL_0dcf;
				case 82:
					value._ID = iD;
					goto IL_0e30;
				case 9:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0e54;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&outIPCharacterEnums)));
					if (b != 8)
					{
						num = 71;
						break;
					}
					goto IL_0dcf;
				case 57:
					value.HideGoList = hideGoList;
					goto IL_01b7;
				case 35:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0e3c;
				case 6:
					value._tag = text2;
					goto IL_0c0d;
				case 59:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_0dcf;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 10)
					{
						num = 27;
						break;
					}
					goto IL_0dcf;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_0dcf;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_055f;
				case 4:
					if (5 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0e30;
				case 68:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						break;
					}
					goto IL_0dcf;
				case 37:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0c0d;
				case 49:
					value._UID = uID;
					goto IL_0513;
				case 24:
					value.ShowGoList = showGoList;
					return;
				case 77:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0294;
				case 78:
					num = ((value != null) ? 87 : 31);
					break;
				case 47:
					num3 = 12;
					goto IL_0f40;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0dcf;
				case 56:
					value._grouptag = grouptag;
					goto IL_0294;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 11)
					{
						num = 66;
						break;
					}
					goto IL_0dcf;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 42;
						break;
					}
					goto IL_0dcf;
				case 76:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0355;
				case 55:
					{
						num = ((value == null) ? 13 : 43);
						break;
					}
					IL_0cbe:
					num = 25;
					break;
					IL_09e0:
					num = 2;
					break;
					IL_05f3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 68 : 79);
						break;
					}
					goto IL_0dcf;
					IL_0294:
					num = 72;
					break;
					IL_0c0d:
					num = 4;
					break;
					IL_01b7:
					num = 1;
					break;
					IL_0e30:
					num = 81;
					break;
					IL_06e9:
					num = 35;
					break;
					IL_0257:
					num = 64;
					break;
					IL_055f:
					num = 45;
					break;
					IL_0577:
					num = 86;
					break;
					IL_0355:
					num = 77;
					break;
					IL_07b8:
					num = 39;
					break;
					IL_0c19:
					num = 62;
					break;
					IL_097f:
					num = 73;
					break;
					IL_0c2a:
					num = 9;
					break;
					IL_0ec8:
					num = 84;
					break;
					IL_0b26:
					num = 36;
					break;
					IL_0ddb:
					num = 60;
					break;
					IL_0e3c:
					num = 37;
					break;
					IL_0e54:
					num = 19;
					break;
					IL_0513:
					num = 76;
					break;
					IL_0206:
					num = 44;
					break;
					IL_0dcf:
					num = 7;
					break;
					IL_0a47:
					num = 70;
					break;
					IL_0f40:
					num4 = num3;
					num = 83;
					break;
					IL_0c67:
					num = 54;
					break;
				}
			}
		}
	}
}
