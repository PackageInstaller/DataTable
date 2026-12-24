namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display虚拟相机", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("b40000", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayVirtualCameraNode : CutsceneNodeBase, IMemoryPackable<DisplayVirtualCameraNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayVirtualCameraNodeFormatter : MemoryPackFormatter<DisplayVirtualCameraNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayVirtualCameraNode value)
			{
				DisplayVirtualCameraNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayVirtualCameraNode value)
			{
				DisplayVirtualCameraNode.Deserialize(ref reader, ref value);
			}
		}

		public const string CutscenePrefabPath = "Display/DisplayCinemachineVirtualCamera.prefab";

		[Game.Base.UniScript.CanvasCore.Design.Name("对应角色槽位", 0)]
		[fsSerializeAs("slotIndices")]
		[MemoryPackOrder(1)]
		public List<int> slotIndices = new List<int>();

		[Game.Base.UniScript.CanvasCore.Design.Name("虚拟相机槽位", 0)]
		[fsSerializeAs("cameraSlotIndex")]
		[MemoryPackOrder(2)]
		public int cameraSlotIndex;

		[Game.Base.UniScript.CanvasCore.Design.Name("镜头时间", 0)]
		[fsSerializeAs("waitTime")]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("syncSlotCutsceneLength", 0)]
		[MemoryPackOrder(3)]
		public float waitTime = -649406715;

		[Game.Base.UniScript.CanvasCore.Design.Name("播放模式", 0)]
		[fsSerializeAs("wrapMode")]
		[MemoryPackOrder(4)]
		public Cutscene.WrapMode wrapMode;

		[Game.Base.UniScript.CanvasCore.Design.Name("可触发", 0)]
		[fsSerializeAs("trigger")]
		[MemoryPackOrder(5)]
		public bool trigger;

		[Game.Base.UniScript.CanvasCore.Design.Name("启用相机动画", 0)]
		[fsSerializeAs("enableCamAnim")]
		[MemoryPackOrder(6)]
		public bool enableCamAnim;

		[Game.Base.UniScript.CanvasCore.Design.Name("跳过进场动画", 0)]
		[fsSerializeAs("skipInAnim")]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("enableCamAnim", 1)]
		[MemoryPackOrder(7)]
		public bool skipInAnim;

		[Game.Base.UniScript.CanvasCore.Design.Name("跳过出场动画", 0)]
		[fsSerializeAs("skipOutAnim")]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("enableCamAnim", 1)]
		[MemoryPackOrder(8)]
		public bool skipOutAnim;

		[Game.Base.UniScript.CanvasCore.Design.Name("和指定Cutscene同步时长", 0)]
		[fsSerializeAs("syncSlotCutsceneLength")]
		[MemoryPackOrder(9)]
		public bool syncSlotCutsceneLength;

		[Game.Base.UniScript.CanvasCore.Design.Name("指定Cutscene的动画状态", 0)]
		[fsSerializeAs("syncState")]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("syncSlotCutsceneLength", 1)]
		[MemoryPackOrder(10)]
		public EDisplayAnimState syncState = (EDisplayAnimState)(100);

		[Game.Base.UniScript.CanvasCore.Design.Name("允许镜头跳转", 0)]
		[fsSerializeAs("allowJump")]
		[MemoryPackOrder(11)]
		public bool allowJump;

		[NonSerialized]
		public FlowInput triggerInput;

		[NonSerialized]
		public FlowOutput triggerOutput;

		[NonSerialized]
		public FlowOutput jumpOutput;

		public Flow cachedFlow;

		public GameObject stationTemplate;

		public CinemachineVirtualCamera virtualCamera;

		public DisplayVirtualCameraAnimParams CameraAnimParams;

		public bool needResetVCam;

		[NonSerialized]
		public bool guideHolding;

		[NonSerialized]
		public bool showHolding;

		[NonSerialized]
		public float holdPausePoint = 943836882;

		[NonSerialized]
		public int holdLoops;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static DisplayVirtualCameraNode()
		{
			DisplayVirtualCameraNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_960_default;
			__obf_state_960_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_960_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayVirtualCameraNode>())
				{
					goto __obf_state_960_9;
				}
				goto IL_0125;
			__obf_state_960_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0062;
			__obf_state_960_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Cutscene.WrapMode>)(new UnmanagedFormatter<Cutscene.WrapMode>()));
				goto IL_0104;
			__obf_state_960_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_960_1;
				}
				goto IL_0062;
			__obf_state_960_13:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayVirtualCameraNode[]>())
				{
					goto __obf_state_960_3;
				}
				goto IL_00f9;
			__obf_state_960_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EDisplayAnimState>())
				{
					goto __obf_state_960_7;
				}
				goto IL_016e;
			__obf_state_960_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_960_10;
				}
				goto IL_009d;
			__obf_state_960_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayVirtualCameraNode>)(new DisplayVirtualCameraNodeFormatter()));
				goto IL_0125;
			__obf_state_960_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EDisplayAnimState>)(new UnmanagedFormatter<EDisplayAnimState>()));
				goto IL_016e;
			__obf_state_960_11:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_960_4;
				}
				return;
			__obf_state_960_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Cutscene.WrapMode>())
				{
					goto __obf_state_960_8;
				}
				goto IL_0104;
			__obf_state_960_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_009d;
			__obf_state_960_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayVirtualCameraNode[]>)(new ArrayFormatter<DisplayVirtualCameraNode>()));
					goto IL_00f9;
				}
			IL_0104:
				goto __obf_state_960_0;
			IL_0062:
				goto __obf_state_960_2;
			IL_009d:
				goto __obf_state_960_6;
			IL_016e:
				goto __obf_state_960_11;
			IL_00f9:
				goto __obf_state_960_5;
			IL_0125:
				goto __obf_state_960_13;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayVirtualCameraNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (22) : (22));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteValue(in value.slotIndices);
			writer.WriteUnmanaged(in value.cameraSlotIndex, in value.waitTime, in value.wrapMode, in value.trigger, in value.enableCamAnim, in value.skipInAnim, in value.skipOutAnim, in value.syncSlotCutsceneLength, in value.syncState, in value.allowJump, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayVirtualCameraNode? value)
		{
			int num = 48;
			List<string> hideGoList = default;
			byte b = default;
			List<string> showGoList = default;
			bool flag5 = default;
			Cutscene.WrapMode wrapMode = default;
			bool flag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> list = default;
			int num2 = default;
			float num4 = default;
			bool flag2 = default;
			bool flag4 = default;
			bool flag6 = default;
			EDisplayAnimState eDisplayAnimState = default;
			bool flag3 = default;
			int num3 = default;
			int graphIndex = default;
			byte b2 = default;
			int num6 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 21)
					{
						num = 32;
						break;
					}
					goto IL_07c3;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != 22)
					{
					}
					goto IL_07c3;
				case 131:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 80;
						break;
					}
					goto IL_07c3;
				case 19:
					if (20 <= b)
					{
						num = 114;
						break;
					}
					goto IL_05aa;
				case 115:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0ab8;
				case 79:
					if (11 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0bf4;
				case 73:
					value.wrapMode = wrapMode;
					goto IL_0bf4;
				case 135:
					if (8 <= b)
					{
						num = 95;
						break;
					}
					goto IL_112d;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 64;
						break;
					}
					goto IL_07c3;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_07c3;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, float, Cutscene.WrapMode, bool, bool, bool, bool, bool, EDisplayAnimState, bool, int, int>(out *(int*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num4)), out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag5)), out *(bool*)((UIntPtr)(&flag6)), out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)), out *(bool*)((UIntPtr)(&flag3)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0a9c;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 10)
					{
						num = 132;
						break;
					}
					goto IL_07c3;
				case 95:
					value.slotIndices = list;
					goto IL_112d;
				case 129:
					value._name = text;
					goto IL_17fa;
				case 20:
					value.slotIndices = list;
					goto IL_0e26;
				case 55:
					value.res = text3;
					goto IL_0a43;
				case 14:
					value.ShowGoList = showGoList;
					return;
				case 72:
					value.HideGoList = hideGoList;
					goto IL_0962;
				case 132:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 11)
					{
						num = 11;
						break;
					}
					goto IL_07c3;
				case 9:
					value.nodeIndex = num3;
					goto IL_12b8;
				case 85:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_064b;
				case 133:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 138;
						break;
					}
					goto IL_07c3;
				case 67:
					value.enableCamAnim = flag;
					goto IL_176d;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 102;
						break;
					}
					goto IL_07c3;
				case 29:
					value.waitTime = num4;
					goto IL_0feb;
				case 66:
					value.trigger = flag2;
					goto IL_0ecb;
				case 31:
					if (17 <= b)
					{
						num = 59;
						break;
					}
					goto IL_051f;
				case 97:
					value._name = text;
					goto IL_11ed;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					ExprUtility.Multiply((-1705688535), (-2088206810));
					goto IL_07c3;
				case 128:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.slotIndices = list;
					value.cameraSlotIndex = num2;
					value.waitTime = num4;
					value.wrapMode = wrapMode;
					value.trigger = flag2;
					value.enableCamAnim = flag;
					value.skipInAnim = flag4;
					value.skipOutAnim = flag5;
					value.syncSlotCutsceneLength = flag6;
					value.syncState = eDisplayAnimState;
					value.allowJump = flag3;
					value.nodeIndex = num3;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 23:
					if (4 <= b)
					{
						num = 124;
						break;
					}
					goto IL_1793;
				case 35:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text3 = null;
					list = null;
					num2 = 0;
					num4 = 1913848805;
					wrapMode = (Cutscene.WrapMode)ExprUtility.Multiply((-1691519837), (0));
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag6 = (byte)(0) != 0;
					eDisplayAnimState = (EDisplayAnimState)(0);
					flag3 = (byte)(0) != 0;
					num3 = 0;
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_1762;
				case 125:
					value.syncState = eDisplayAnimState;
					goto IL_1311;
				case 109:
					if (13 <= b)
					{
						num = 67;
						break;
					}
					goto IL_176d;
				case 8:
					if ((12) <= b)
					{
						num = 7;
						break;
					}
					goto IL_10a0;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 14)
					{
						num = 131;
						break;
					}
					goto IL_07c3;
				case 122:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_07c3;
				case 89:
					if (10 <= b)
					{
						num = 112;
						break;
					}
					goto IL_04e1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 58;
						break;
					}
					goto IL_07c3;
				case 69:
					if (20 <= b)
					{
						num = 100;
						break;
					}
					goto IL_0cb2;
				case 52:
					value.allowJump = flag3;
					goto IL_11e1;
				case 38:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 70;
						break;
					}
					goto IL_12d0;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 113;
						break;
					}
					goto IL_07c3;
				case 108:
					value.allowJump = flag3;
					goto IL_03f0;
				case 43:
					if (14 <= b)
					{
						num = 81;
						break;
					}
					goto IL_07b7;
				case 120:
					value.enableCamAnim = flag;
					goto IL_0eb5;
				case 18:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0e26;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 42;
						break;
					}
					goto IL_07c3;
				case 90:
					if ((12) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0ecb;
				case 57:
					if (ExprUtility.Add((-603827156), (603827175)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_09a1;
				case 68:
					value.HideGoList = hideGoList;
					goto IL_131d;
				case 78:
					value._UID = uID;
					goto IL_0352;
				case 47:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_059e;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 96;
						break;
					}
					goto IL_07c3;
				case 22:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0b61;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 49;
						break;
					}
					goto IL_07c3;
				case 119:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)));
					if (b != 17)
					{
						num = 4;
						break;
					}
					goto IL_07c3;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_02a9;
				case 140:
					if (22 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 81:
					value.skipInAnim = flag4;
					goto IL_07b7;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 77;
						break;
					}
					goto IL_07c3;
				case 103:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 75;
						break;
					}
					goto IL_07c3;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 16)
					{
						num = 1;
						break;
					}
					goto IL_07c3;
				case 5:
					value.nodeIndex = num3;
					goto IL_09a1;
				case 138:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 82;
						break;
					}
					goto IL_07c3;
				case 104:
					if (18 <= b)
					{
						num = 108;
						break;
					}
					goto IL_03f0;
				case 15:
					num = ((value == null) ? 34 : 91);
					break;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 18)
					{
						num = 65;
						break;
					}
					goto IL_07c3;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 20)
					{
						num = 116;
						break;
					}
					goto IL_07c3;
				case 25:
					value.skipOutAnim = flag5;
					goto IL_0ab8;
				case 107:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 121;
						break;
					}
					goto IL_039e;
				case 6:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0b79;
				case 12:
					if (2 <= b)
					{
						num = 97;
						break;
					}
					goto IL_11ed;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 21)
					{
						num = 39;
						break;
					}
					goto IL_07c3;
				case 126:
					value = new DisplayVirtualCameraNode();
					num = ((!MemoryPackSerializer.release) ? 6 : 50);
					break;
				case 17:
					num = ((b > b2) ? 94 : 93);
					break;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 145;
						break;
					}
					goto IL_07c3;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 11)
					{
						num = 3;
						break;
					}
					goto IL_07c3;
				case 127:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 122;
						break;
					}
					goto IL_07c3;
				case 16:
					if (19 <= b)
					{
						num = 9;
						break;
					}
					goto IL_12b8;
				case 147:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0a43;
				case 101:
					value._grouptag = grouptag;
					goto IL_1011;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)));
					if (b != 17)
					{
						num = 137;
						break;
					}
					goto IL_07c3;
				case 121:
					value.skipOutAnim = flag5;
					goto IL_039e;
				case 123:
					if (2 <= b)
					{
						num = 129;
						break;
					}
					goto IL_17fa;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 16)
					{
						num = 119;
						break;
					}
					goto IL_07c3;
				case 44:
					if (value == null)
					{
						goto IL_0a9c;
					}
					goto IL_0cbe;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_0689;
				case 46:
					value._grouptag = grouptag;
					goto IL_03c7;
				case 117:
					if (9 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06b2;
				case 106:
					num5 = ExprUtility.Multiply((-1705688535), (-2088206810));
					goto IL_1aa6;
				case 27:
					value._ID = iD;
					goto IL_064b;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (12))
					{
						num = 54;
						break;
					}
					goto IL_07c3;
				case 141:
					value._ID = iD;
					goto IL_106e;
				case 86:
					value.cameraSlotIndex = num2;
					goto IL_1388;
				case 112:
					value.waitTime = num4;
					goto IL_04e1;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 19)
					{
						num = 110;
						break;
					}
					goto IL_07c3;
				case 93:
					num = ((value != null) ? 26 : 35);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 83;
						break;
					}
					goto IL_07c3;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 103;
						break;
					}
					goto IL_07c3;
				case 144:
					if (16 <= b)
					{
						num = 99;
						break;
					}
					goto IL_154b;
				case 139:
					if (21 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0962;
				case 130:
					if (9 <= b)
					{
						num = 86;
						break;
					}
					goto IL_1388;
				case 143:
					if (16 <= b)
					{
						num = 142;
						break;
					}
					goto IL_06e7;
				case 70:
					value.skipInAnim = flag4;
					goto IL_12d0;
				case 94:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayVirtualCameraNode)), ((b2)), ((b)));
					return;
				case 62:
					b2 = (byte)num6;
					num = ((b == b2) ? 15 : 17);
					break;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 84;
						break;
					}
					goto IL_07c3;
				case 40:
					value.cameraSlotIndex = num2;
					goto IL_06b2;
				case 134:
					if (3 <= b)
					{
						num = 101;
						break;
					}
					goto IL_1011;
				case 146:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02a9;
				case 124:
					value._tag = text2;
					goto IL_1793;
				case 105:
					if (21 <= b)
					{
						num = 68;
						break;
					}
					goto IL_131d;
				case 136:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_0cca;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 18)
					{
						num = 87;
						break;
					}
					goto IL_07c3;
				case 51:
					if (18 <= b)
					{
						num = 52;
						break;
					}
					goto IL_11e1;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 118;
						break;
					}
					goto IL_07c3;
				case 71:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_03c7;
				case 13:
					if (22 <= b)
					{
						num = 76;
						break;
					}
					return;
				case 59:
					value.syncState = eDisplayAnimState;
					goto IL_051f;
				case 63:
					if (5 <= b)
					{
						num = 141;
						break;
					}
					goto IL_106e;
				case 142:
					value.syncSlotCutsceneLength = flag6;
					goto IL_06e7;
				case 100:
					value.GraphIndex = graphIndex;
					goto IL_0cb2;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 74;
						break;
					}
					goto IL_07c3;
				case 50:
					if ((1) <= b)
					{
						num = 78;
						break;
					}
					goto IL_0352;
				case 91:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.slotIndices;
					num2 = value.cameraSlotIndex;
					num4 = value.waitTime;
					wrapMode = value.wrapMode;
					flag2 = value.trigger;
					flag = value.enableCamAnim;
					flag4 = value.skipInAnim;
					flag5 = value.skipOutAnim;
					flag6 = value.syncSlotCutsceneLength;
					eDisplayAnimState = value.syncState;
					flag3 = value.allowJump;
					num3 = value.nodeIndex;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDisplayAnimState>(out *(EDisplayAnimState*)((UIntPtr)(&eDisplayAnimState)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0cbe;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_07c3;
				case 99:
					value.syncSlotCutsceneLength = flag6;
					goto IL_154b;
				case 92:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0689;
				case 76:
					value.ShowGoList = showGoList;
					return;
				case 21:
					value._UID = uID;
					goto IL_0b79;
				case 60:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0feb;
				case 145:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_07c3;
				case 33:
					value.res = text3;
					goto IL_059e;
				case 45:
					value._tag = text2;
					goto IL_0b61;
				case 114:
					value.GraphIndex = graphIndex;
					goto IL_05aa;
				case 88:
					if (13 <= b)
					{
						num = 120;
						break;
					}
					goto IL_0eb5;
				case 56:
					num5 = 22;
					goto IL_1aa6;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.slotIndices;
					num2 = value.cameraSlotIndex;
					num4 = value.waitTime;
					wrapMode = value.wrapMode;
					flag2 = value.trigger;
					flag = value.enableCamAnim;
					flag4 = value.skipInAnim;
					flag5 = value.skipOutAnim;
					flag6 = value.syncSlotCutsceneLength;
					eDisplayAnimState = value.syncState;
					flag3 = value.allowJump;
					num3 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_1762;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 41;
						break;
					}
					goto IL_07c3;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 24;
						break;
					}
					goto IL_07c3;
				case 98:
					value = null;
					return;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_07c3;
				case 7:
					value.trigger = flag2;
					goto IL_10a0;
				case 61:
					value.wrapMode = wrapMode;
					goto IL_0cca;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 106 : 56);
					}
					else
					{
						num = 98;
					}
					break;
				case 111:
					if (17 <= b)
					{
						num = 125;
						break;
					}
					goto IL_1311;
				case 77:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 133;
							break;
						}
						goto IL_07c3;
					}
					IL_17fa:
					num = 134;
					break;
					IL_0eb5:
					num = 38;
					break;
					IL_07b7:
					num = 115;
					break;
					IL_03f0:
					num = 57;
					break;
					IL_12d0:
					num = 107;
					break;
					IL_11e1:
					num = 16;
					break;
					IL_0cb2:
					num = 105;
					break;
					IL_0a9c:
					num = 126;
					break;
					IL_04e1:
					num = 136;
					break;
					IL_0cca:
					num = 90;
					break;
					IL_05aa:
					num = 139;
					break;
					IL_10a0:
					num = 88;
					break;
					IL_06e7:
					num = 31;
					break;
					IL_154b:
					num = 111;
					break;
					IL_1311:
					num = 51;
					break;
					IL_1762:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 127 : 53);
						break;
					}
					goto IL_07c3;
					IL_112d:
					num = 130;
					break;
					IL_1388:
					num = 60;
					break;
					IL_106e:
					num = 146;
					break;
					IL_1aa6:
					num6 = num5;
					num = 62;
					break;
					IL_06b2:
					num = 89;
					break;
					IL_03c7:
					num = 22;
					break;
					IL_0689:
					num = 147;
					break;
					IL_0cbe:
					num = 128;
					break;
					IL_1793:
					num = 63;
					break;
					IL_1011:
					num = 23;
					break;
					IL_11ed:
					num = 71;
					break;
					IL_07c3:
					num = 44;
					break;
					IL_051f:
					num = 104;
					break;
					IL_0ecb:
					num = 109;
					break;
					IL_0feb:
					num = 79;
					break;
					IL_0bf4:
					num = 8;
					break;
					IL_0b79:
					num = 123;
					break;
					IL_039e:
					num = 143;
					break;
					IL_176d:
					num = 43;
					break;
					IL_064b:
					num = 92;
					break;
					IL_12b8:
					num = 19;
					break;
					IL_0ab8:
					num = 144;
					break;
					IL_02a9:
					num = 47;
					break;
					IL_0962:
					num = 140;
					break;
					IL_0b61:
					num = 85;
					break;
					IL_0a43:
					num = 135;
					break;
					IL_059e:
					num = 18;
					break;
					IL_0352:
					num = 12;
					break;
					IL_131d:
					num = 13;
					break;
					IL_09a1:
					num = 69;
					break;
					IL_0e26:
					num = 117;
					break;
				}
			}
		}
	}
}
