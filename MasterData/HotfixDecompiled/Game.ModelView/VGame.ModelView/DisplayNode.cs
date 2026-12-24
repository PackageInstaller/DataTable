namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("系统剧情Cutscene", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayNode : CutsceneNodeBase, IMemoryPackable<DisplayNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayNodeFormatter : MemoryPackFormatter<DisplayNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayNode value)
			{
				DisplayNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayNode value)
			{
				DisplayNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("角色槽位", 0)]
		[fsSerializeAs("slotIndices")]
		[MemoryPackOrder(1)]
		public List<int> slotIndices = new List<int>();

		[Game.Base.UniScript.CanvasCore.Design.Name("动画状态", 0)]
		[fsSerializeAs("animState")]
		[MemoryPackOrder(2)]
		public EDisplayAnimState animState = (EDisplayAnimState)(100);

		[Game.Base.UniScript.CanvasCore.Design.Name("播放模式", 0)]
		[fsSerializeAs("wrapMode")]
		[MemoryPackOrder(3)]
		public Cutscene.WrapMode wrapMode;

		[Game.Base.UniScript.CanvasCore.Design.Name("可触发", 0)]
		[fsSerializeAs("trigger")]
		[MemoryPackOrder(4)]
		public bool trigger;

		[Game.Base.UniScript.CanvasCore.Design.Name("模型回收autoInactive", 0)]
		[fsSerializeAs("autoInactive")]
		[MemoryPackOrder(5)]
		public bool autoInactive;

		[Game.Base.UniScript.CanvasCore.Design.Name("启用MagicCloth", 0)]
		[fsSerializeAs("enableMagicCloth")]
		[MemoryPackOrder(6)]
		public bool enableMagicCloth = (byte)(1) != 0;

		[Game.Base.UniScript.CanvasCore.Design.Name("可交互", 0)]
		[fsSerializeAs("touchable")]
		[MemoryPackOrder(7)]
		public bool touchable;

		[NonSerialized]
		public int preloadStoryID;

		[NonSerialized]
		public FlowInput triggerInput;

		[NonSerialized]
		public FlowOutput triggerOutput;

		public Cutscene animCutscene;

		public GameObject stationTemplate;

		public Flow cachedFlow;

		public List<DialogueActorGroup> dGroup = new List<DialogueActorGroup>();

		public List<CharacterActorGroup> cGroup = new List<CharacterActorGroup>();

		public List<PrefabActorGroup> pGroup = new List<PrefabActorGroup>();

		[NonSerialized]
		public List<(GameObject actor, int stationTemplateID, int slotIndex)> stationLights = new List<(GameObject, int, int)>();

		public override bool blockOnPrepare => (byte)(1) != 0;

		static DisplayNode()
		{
			DisplayNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_958_default;
			__obf_state_958_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Cutscene.WrapMode>())
				{
					goto __obf_state_958_7;
				}
				goto IL_010b;
			__obf_state_958_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Cutscene.WrapMode>)(new UnmanagedFormatter<Cutscene.WrapMode>()));
				goto IL_010b;
			__obf_state_958_12:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayNode[]>())
				{
					goto __obf_state_958_3;
				}
				goto IL_00c8;
			__obf_state_958_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayNode[]>)(new ArrayFormatter<DisplayNode>()));
				goto IL_00c8;
			__obf_state_958_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayNode>())
				{
					goto __obf_state_958_9;
				}
				goto IL_0056;
			__obf_state_958_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_958_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_958_8;
				}
				goto IL_0100;
			__obf_state_958_10:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_958_11;
				}
				return;
			__obf_state_958_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0100;
			__obf_state_958_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EDisplayAnimState>())
				{
					goto __obf_state_958_6;
				}
				goto IL_0151;
			__obf_state_958_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EDisplayAnimState>)(new UnmanagedFormatter<EDisplayAnimState>()));
				goto IL_0151;
			__obf_state_958_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_958_0;
				}
				goto IL_005e;
			__obf_state_958_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayNode>)(new DisplayNodeFormatter()));
				goto IL_0056;
			__obf_state_958_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_958_1;
			IL_010b:
				goto __obf_state_958_10;
			IL_0151:
				goto __obf_state_958_4;
			IL_00c8:
				goto __obf_state_958_5;
			IL_0100:
				goto __obf_state_958_2;
			IL_0056:
				goto __obf_state_958_12;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 18 : 18);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteValue(in value.slotIndices);
			writer.WriteUnmanaged(in value.animState, in value.wrapMode, in value.trigger, in value.autoInactive, in value.enableMagicCloth, in value.touchable, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayNode? value)
		{
			int num = 79;
			int num2 = default;
			bool flag = default;
			byte b = default;
			int iD = default;
			List<string> showGoList = default;
			List<string> hideGoList = default;
			string grouptag = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> list = default;
			EDisplayAnimState eDisplayAnimState = default;
			Cutscene.WrapMode wrapMode = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag4 = default;
			int graphIndex = default;
			string uID = default;
			string text = default;
			string text2 = default;
			string text3 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 107:
					value.nodeIndex = num2;
					goto IL_10bd;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 11)
					{
						num = 5;
						break;
					}
					goto IL_143d;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_143d;
				case 105:
					if ((12) <= b)
					{
						num = 83;
						break;
					}
					goto IL_07c7;
				case 28:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 54;
						break;
					}
					goto IL_11b4;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 56;
						break;
					}
					goto IL_143d;
				case 38:
					if (value != null)
					{
						goto IL_0a91;
					}
					goto IL_0b51;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != 18)
					{
					}
					goto IL_143d;
				case 1:
					value._ID = iD;
					goto IL_129f;
				case 62:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_140a;
				case 37:
					if (13 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0d41;
				case 110:
					value.HideGoList = hideGoList;
					goto IL_0feb;
				case 91:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_129f;
				case 76:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.slotIndices;
					eDisplayAnimState = value.animState;
					wrapMode = value.wrapMode;
					flag = value.trigger;
					flag2 = value.autoInactive;
					flag3 = value.enableMagicCloth;
					flag4 = value.touchable;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0a91;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_143d;
				case 25:
					value.enableMagicCloth = flag3;
					goto IL_0d41;
				case 96:
					num = ((value == null) ? 116 : 76);
					break;
				case 33:
					value = null;
					return;
				case 80:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.slotIndices = list;
					value.animState = eDisplayAnimState;
					value.wrapMode = wrapMode;
					value.trigger = flag;
					value.autoInactive = flag2;
					value.enableMagicCloth = flag3;
					value.touchable = flag4;
					value.nodeIndex = num2;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 43:
					value.touchable = flag4;
					goto IL_1489;
				case 69:
					if (11 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0cf0;
				case 45:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					list = null;
					eDisplayAnimState = (EDisplayAnimState)ExprUtility.Multiply((-1691519837), (0));
					wrapMode = (Cutscene.WrapMode)ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					num2 = 0;
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_118c;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 57;
						break;
					}
					goto IL_143d;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 14)
					{
						num = 59;
						break;
					}
					goto IL_143d;
				case 74:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_143d;
				case 44:
					value.slotIndices = list;
					goto IL_12ea;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 10)
					{
						num = 90;
						break;
					}
					goto IL_143d;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 50;
						break;
					}
					goto IL_143d;
				case 10:
					value.trigger = flag;
					goto IL_0cf0;
				case 55:
					value._grouptag = grouptag;
					goto IL_0c4c;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_143d;
				case 58:
					if (9 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0ff7;
				case 83:
					value.autoInactive = flag2;
					goto IL_07c7;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)));
					if (b != 9)
					{
						num = 40;
						break;
					}
					goto IL_143d;
				case 48:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_143d;
				case 39:
					value._tag = text2;
					goto IL_10d6;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 33;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 18 : 18);
					num = 34;
					break;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_143d;
				case 35:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0c4c;
				case 66:
					if (13 <= b)
					{
						num = 94;
						break;
					}
					goto IL_1540;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 17)
					{
						num = 6;
						break;
					}
					goto IL_143d;
				case 119:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_120d;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 18;
					goto IL_143d;
				case 81:
					value.ShowGoList = showGoList;
					return;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 51;
						break;
					}
					goto IL_143d;
				case 94:
					value.enableMagicCloth = flag3;
					goto IL_1540;
				case 13:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0721;
				case 73:
					value._ID = iD;
					goto IL_0a44;
				case 120:
					value.animState = eDisplayAnimState;
					goto IL_0f7d;
				case 109:
					value.trigger = flag;
					goto IL_0c58;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 93;
						break;
					}
					goto IL_143d;
				case 9:
					value._name = text;
					goto IL_0c64;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (12))
					{
						num = 78;
						break;
					}
					goto IL_143d;
				case 29:
					value = new DisplayNode();
					num = (MemoryPackSerializer.release ? 82 : 26);
					break;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 108;
						break;
					}
					goto IL_143d;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_143d;
				case 102:
					value.ShowGoList = showGoList;
					return;
				case 106:
					value.res = text3;
					goto IL_0ac6;
				case 46:
					value.animState = eDisplayAnimState;
					goto IL_0ff7;
				case 71:
					if (18 <= b)
					{
						num = 81;
						break;
					}
					return;
				case 113:
					if (10 <= b)
					{
						num = 114;
						break;
					}
					goto IL_0d4d;
				case 54:
					value.nodeIndex = num2;
					goto IL_11b4;
				case 77:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0a44;
				case 49:
					value._name = text;
					goto IL_1495;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_140a;
				case 18:
					if (7 <= b)
					{
						num = 101;
						break;
					}
					goto IL_1224;
				case 99:
					value.wrapMode = wrapMode;
					goto IL_0f63;
				case 70:
					if (16 <= b)
					{
						num = 85;
						break;
					}
					goto IL_04cb;
				case 65:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 109;
						break;
					}
					goto IL_0c58;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_143d;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 75;
						break;
					}
					goto IL_143d;
				case 82:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_13df;
				case 112:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.slotIndices;
					eDisplayAnimState = value.animState;
					wrapMode = value.wrapMode;
					flag = value.trigger;
					flag2 = value.autoInactive;
					flag3 = value.enableMagicCloth;
					flag4 = value.touchable;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_118c;
				case 86:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_1495;
				case 117:
					if (4 <= b)
					{
						num = 92;
						break;
					}
					goto IL_061b;
				case 47:
					value.autoInactive = flag2;
					goto IL_120d;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_10d6;
				case 75:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_143d;
				case 61:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 107;
						break;
					}
					goto IL_10bd;
				case 36:
					value._UID = uID;
					goto IL_13df;
				case 3:
					if (9 <= b)
					{
						num = 120;
						break;
					}
					goto IL_0f7d;
				case 32:
					value.slotIndices = list;
					goto IL_0f89;
				case 87:
					if (18 <= b)
					{
						num = 102;
						break;
					}
					return;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 118;
						break;
					}
					goto IL_143d;
				case 22:
					value.GraphIndex = graphIndex;
					goto IL_1455;
				case 85:
					value.GraphIndex = graphIndex;
					goto IL_04cb;
				case 20:
					if (14 <= b)
					{
						num = 121;
						break;
					}
					goto IL_1302;
				case 67:
					if (14 <= b)
					{
						num = 43;
						break;
					}
					goto IL_1489;
				case 53:
					if (16 <= b)
					{
						num = 22;
						break;
					}
					goto IL_1455;
				case 89:
					if (17 <= b)
					{
						num = 98;
						break;
					}
					goto IL_1230;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 14)
					{
						num = 63;
						break;
					}
					goto IL_143d;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_075c;
				case 101:
					value.res = text3;
					goto IL_1224;
				case 84:
					if (17 <= b)
					{
						num = 110;
						break;
					}
					goto IL_0feb;
				case 95:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0f89;
				case 7:
					if (10 <= b)
					{
						num = 99;
						break;
					}
					goto IL_0f63;
				case 68:
					num = ((b > b2) ? 103 : 23);
					break;
				case 19:
					value._UID = uID;
					goto IL_075c;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)));
					if (b != 9)
					{
						num = 64;
						break;
					}
					goto IL_143d;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 17)
					{
						num = 27;
						break;
					}
					goto IL_143d;
				case 17:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0c64;
				case 23:
					num = ((value != null) ? 112 : 45);
					break;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_143d;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 13)
					{
						num = 8;
						break;
					}
					goto IL_143d;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 16)
					{
						num = 11;
						break;
					}
					goto IL_143d;
				case 103:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayNode)), ((b2)), ((b)));
					return;
				case 98:
					value.HideGoList = hideGoList;
					goto IL_1230;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 13)
					{
						num = 100;
						break;
					}
					goto IL_143d;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 16)
					{
						num = 97;
						break;
					}
					goto IL_143d;
				case 34:
					b2 = (byte)num3;
					num = ((b == b2) ? 96 : 68);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 11)
					{
						num = 88;
						break;
					}
					goto IL_143d;
				case 92:
					value._tag = text2;
					goto IL_061b;
				case 72:
					if (7 <= b)
					{
						num = 106;
						break;
					}
					goto IL_0ac6;
				case 52:
					value._grouptag = grouptag;
					goto IL_0825;
				case 15:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 104;
						break;
					}
					goto IL_143d;
				case 111:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0825;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0721;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_143d;
				case 121:
					value.touchable = flag4;
					goto IL_1302;
				case 114:
					value.wrapMode = wrapMode;
					goto IL_0d4d;
				case 116:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState, Cutscene.WrapMode, bool, bool, bool, bool, int, int>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)), out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag4)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0b51;
				case 115:
					{
						if (8 <= b)
						{
							num = 44;
							break;
						}
						goto IL_12ea;
					}
					IL_1540:
					num = 20;
					break;
					IL_0825:
					num = 12;
					break;
					IL_07c7:
					num = 66;
					break;
					IL_0feb:
					num = 71;
					break;
					IL_0d41:
					num = 67;
					break;
					IL_10d6:
					num = 77;
					break;
					IL_140a:
					num = 18;
					break;
					IL_0ff7:
					num = 7;
					break;
					IL_075c:
					num = 86;
					break;
					IL_0c4c:
					num = 117;
					break;
					IL_1230:
					num = 87;
					break;
					IL_129f:
					num = 13;
					break;
					IL_1302:
					num = 28;
					break;
					IL_1455:
					num = 89;
					break;
					IL_0f89:
					num = 58;
					break;
					IL_12ea:
					num = 3;
					break;
					IL_0a91:
					num = 80;
					break;
					IL_061b:
					num = 91;
					break;
					IL_0b51:
					num = 29;
					break;
					IL_13df:
					num = 17;
					break;
					IL_118c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 74);
						break;
					}
					goto IL_143d;
					IL_04cb:
					num = 84;
					break;
					IL_0f63:
					num = 69;
					break;
					IL_1224:
					num = 95;
					break;
					IL_1495:
					num = 111;
					break;
					IL_10bd:
					num = 53;
					break;
					IL_0d4d:
					num = 65;
					break;
					IL_0cf0:
					num = 119;
					break;
					IL_0ac6:
					num = 115;
					break;
					IL_1489:
					num = 61;
					break;
					IL_0c64:
					num = 35;
					break;
					IL_11b4:
					num = 70;
					break;
					IL_0c58:
					num = 105;
					break;
					IL_0f7d:
					num = 113;
					break;
					IL_0a44:
					num = 62;
					break;
					IL_0721:
					num = 72;
					break;
					IL_120d:
					num = 37;
					break;
					IL_143d:
					num = 38;
					break;
				}
			}
		}
	}
}
