namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("养成交互动画", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationDisplayNode : CutsceneNodeBase, IMemoryPackable<CultivationDisplayNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationDisplayNodeFormatter : MemoryPackFormatter<CultivationDisplayNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayNode value)
			{
				CultivationDisplayNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayNode value)
			{
				CultivationDisplayNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("characterPosition")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色站位", 0)]
		public int characterPosition;

		[fsSerializeAs("animState")]
		[MemoryPackOrder(2)]
		[Game.Base.UniScript.CanvasCore.Design.Name("动画状态", 0)]
		public ECultivationAnimState animState;

		[fsSerializeAs("isMainCutscene")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否是主Cutscene", 0)]
		public bool isMainCutscene;

		[fsSerializeAs("showCutsceneEndOutput")]
		[MemoryPackOrder(4)]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示Cutscene结束引脚", 0)]
		public bool showCutsceneEndOutput = (byte)(1) != 0;

		[fsSerializeAs("showInteractOutput")]
		[MemoryPackOrder(5)]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示交互引脚", 0)]
		public bool showInteractOutput = (byte)(1) != 0;

		[fsSerializeAs("showScheduleOutput")]
		[MemoryPackOrder(6)]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示日程安排引脚", 0)]
		public bool showScheduleOutput;

		[fsSerializeAs("showMainIdleOutput")]
		[MemoryPackOrder(7)]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示单人镜头主待机引脚", 0)]
		public bool showMainIdleOutput;

		[NonSerialized]
		public Flow cachedFlow;

		[NonSerialized]
		public FlowOutput cutsceneEndOutput;

		[NonSerialized]
		public FlowOutput interactOutput;

		[NonSerialized]
		public FlowOutput scheduleOutput;

		[NonSerialized]
		public FlowOutput mainIdleOutput;

		[NonSerialized]
		public CultivationResolvedActionGroup actionGroup;

		[NonSerialized]
		public ECultivationAnimVariant pickedVariant;

		[NonSerialized]
		public string pendingBlendCutscenePath;

		[NonSerialized]
		public bool isPlayingBlendCutscene;

		[NonSerialized]
		public readonly List<string> cutscenePreloadPaths = new List<string>();

		[NonSerialized]
		public readonly Dictionary<string, CutsceneResourceManifest> cutsceneResourceManifests = new Dictionary<string, CutsceneResourceManifest>();

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override CutsceneResourceManifest GetBoundResourceManifest(string path)
		{
						goto __obf_state_912_default;
			__obf_state_912_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_912_1;
				}
				goto IL_003e;
			__obf_state_912_1:
				{
					if (cutsceneResourceManifests.TryGetValue(path, out var value))
					{
						return value;
					}
					goto IL_003e;
				}
			__obf_state_912_2:
				{
					return cutsceneResourceManifest;
				}
			IL_003e:
				goto __obf_state_912_2;


		}

		public override void OnGraphPaused()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			Story story2 = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				int num4;
				object obj2;
				switch (num)
				{
				case 0:
					num4 = -1;
					goto IL_00e8;
				case 7:
					num2 = num3;
					if (num2 >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0086;
				case 5:
					obj2 = ((Entity)(story2)).GetParent<StoryComponent>();
					goto IL_00c2;
				case 1:
					if (num2 != characterPosition)
					{
						return;
					}
					goto IL_0086;
				case 2:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 0;
					}
					else
					{
						obj = obj3;
						num = 3;
					}
					break;
				}
				case 6:
					obj2 = null;
					goto IL_00c2;
				case 3:
					num4 = ((StoryComponent)obj).TakenOverCharacterPosition;
					goto IL_00e8;
				default:
				{
					Story story = ((Node)(this)).GraphAgent<Story>();
					if (story == null)
					{
						story2 = story;
						num = 6;
					}
					else
					{
						story2 = story;
						num = 5;
					}
					break;
				}
				case 8:
					{
						((CutsceneNodeBase)(this)).OnGraphPaused();
						return;
					}
					IL_00e8:
					num3 = num4;
					num = 7;
					break;
					IL_0086:
					num = 8;
					break;
					IL_00c2:
					obj4 = obj2;
					num = 2;
					break;
				}
			}
		}

		static CultivationDisplayNode()
		{
			CultivationDisplayNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_913_default;
			__obf_state_913_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_913_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_913_8;
				}
				return;
			__obf_state_913_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayNode[]>())
				{
					goto __obf_state_913_4;
				}
				goto IL_00d4;
			__obf_state_913_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayNode[]>)(new ArrayFormatter<CultivationDisplayNode>()));
				goto IL_00d4;
			__obf_state_913_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00df;
			__obf_state_913_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_913_3;
				}
				goto IL_00df;
			__obf_state_913_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ECultivationAnimState>())
				{
					goto __obf_state_913_2;
				}
				goto IL_00be;
			__obf_state_913_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayNode>())
				{
					goto __obf_state_913_6;
				}
				goto IL_0094;
			__obf_state_913_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECultivationAnimState>)(new UnmanagedFormatter<ECultivationAnimState>()));
				goto IL_00be;
			__obf_state_913_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayNode>)(new CultivationDisplayNodeFormatter()));
					goto IL_0094;
				}
			IL_0094:
				goto __obf_state_913_0;
			IL_00d4:
				goto __obf_state_913_7;
			IL_00be:
				goto __obf_state_913_9;
			IL_00df:
				goto __obf_state_913_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.characterPosition, in value.animState, in value.isMainCutscene, in value.showCutsceneEndOutput, in value.showInteractOutput, in value.showScheduleOutput, in value.showMainIdleOutput, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayNode? value)
		{
			int num = 9;
			int num2 = default;
			byte b = default;
			bool flag5 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			ECultivationAnimState eCultivationAnimState = default;
			bool flag3 = default;
			bool flag4 = default;
			bool flag = default;
			bool flag2 = default;
			int graphIndex = default;
			List<string> hideGoList = default;
			List<string> showGoList = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text3 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 11;
						break;
					}
					goto IL_08ec;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 13)
					{
						num = 51;
						break;
					}
					goto IL_08ec;
				case 38:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text;
					value.characterPosition = num3;
					value.animState = eCultivationAnimState;
					value.isMainCutscene = flag3;
					value.showCutsceneEndOutput = flag4;
					value.showInteractOutput = flag;
					value.showScheduleOutput = flag5;
					value.showMainIdleOutput = flag2;
					value.nodeIndex = num2;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 72:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0481;
				case 74:
					if (11 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0f82;
				case 34:
					if (13 <= b)
					{
						num = 17;
						break;
					}
					goto IL_08e0;
				case 61:
					value._ID = iD;
					goto IL_0f29;
				case 18:
					if (16 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0f35;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 16)
					{
						num = 46;
						break;
					}
					goto IL_08ec;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_08ec;
				case 24:
					value.GraphIndex = graphIndex;
					goto IL_145d;
				case 85:
					value.GraphIndex = graphIndex;
					goto IL_0f35;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 100;
						break;
					}
					goto IL_08ec;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_06cb;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 75;
						break;
					}
					goto IL_08ec;
				case 5:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_112e;
				case 108:
					if (8 <= b)
					{
						num = 106;
						break;
					}
					goto IL_1107;
				case 15:
					value.HideGoList = hideGoList;
					goto IL_113a;
				case 40:
					value.showCutsceneEndOutput = flag4;
					goto IL_0f82;
				case 101:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationDisplayNode)), ((b2)), ((b)));
					return;
				case 92:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_08ec;
				case 71:
					value.animState = eCultivationAnimState;
					goto IL_0ff9;
				case 41:
					value._tag = text3;
					goto IL_0bda;
				case 111:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 86;
						break;
					}
					goto IL_08ec;
				case 33:
					num = ((value != null) ? 1 : 82);
					break;
				case 21:
					b2 = (byte)num4;
					num = ((b != b2) ? 65 : 33);
					break;
				case 67:
					uID = null;
					text2 = null;
					grouptag = null;
					text3 = null;
					iD = 0;
					inputPortValues = null;
					text = null;
					num3 = 0;
					eCultivationAnimState = (ECultivationAnimState)(0);
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag5 = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num2 = 0;
					graphIndex = ExprUtility.Multiply((-1691519837), (0));
					hideGoList = null;
					showGoList = null;
					goto IL_1113;
				case 3:
					value.animState = eCultivationAnimState;
					goto IL_0c0a;
				case 47:
					if (14 <= b)
					{
						num = 30;
						break;
					}
					goto IL_09bf;
				case 81:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 93;
						break;
					}
					goto IL_0e6c;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)));
					if (b != 9)
					{
						num = 31;
						break;
					}
					goto IL_08ec;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0787;
				case 121:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 117;
						break;
					}
					goto IL_08ec;
				case 39:
					if ((12) <= b)
					{
						num = 99;
						break;
					}
					goto IL_0d7d;
				case 79:
					value._ID = iD;
					goto IL_0b6c;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 11)
					{
						num = 27;
						break;
					}
					goto IL_08ec;
				case 87:
					if (14 <= b)
					{
						num = 60;
						break;
					}
					goto IL_04fb;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 90;
						break;
					}
					goto IL_08ec;
				case 57:
					value.showCutsceneEndOutput = flag4;
					goto IL_0bce;
				case 80:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0787;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 115;
						break;
					}
					goto IL_08ec;
				case 53:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_0543;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 13)
					{
						num = 35;
						break;
					}
					goto IL_08ec;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 17)
					{
						num = 49;
						break;
					}
					goto IL_08ec;
				case 50:
					if (11 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0bce;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 63;
						break;
					}
					goto IL_08ec;
				case 25:
					if (17 <= b)
					{
						num = 15;
						break;
					}
					goto IL_113a;
				case 97:
					value.ShowGoList = showGoList;
					return;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 17)
					{
						num = 110;
						break;
					}
					goto IL_08ec;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 56;
						break;
					}
					goto IL_08ec;
				case 10:
					value._name = text2;
					goto IL_0d23;
				case 107:
					value.res = text;
					goto IL_0a06;
				case 36:
					value = null;
					return;
				case 78:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0d23;
				case 104:
					value.showScheduleOutput = flag5;
					goto IL_09a8;
				case 113:
					value.nodeIndex = num2;
					goto IL_073e;
				case 68:
					value.isMainCutscene = flag3;
					goto IL_0543;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 18;
					goto IL_08ec;
				case 90:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 111;
						break;
					}
					goto IL_08ec;
				case 29:
					if (value == null)
					{
						goto IL_0be6;
					}
					goto IL_14a7;
				case 43:
					value._UID = uID;
					goto IL_0481;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 14)
					{
						num = 7;
						break;
					}
					goto IL_08ec;
				case 62:
					if (10 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0d89;
				case 96:
					value = new CultivationDisplayNode();
					num = ((!MemoryPackSerializer.release) ? 72 : 45);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)));
					if (b != 9)
					{
						num = 64;
						break;
					}
					goto IL_08ec;
				case 117:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 112;
						break;
					}
					goto IL_08ec;
				case 55:
					if (7 <= b)
					{
						num = 103;
						break;
					}
					goto IL_151a;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 36;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 18 : 18);
					num = 21;
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 20;
						break;
					}
					goto IL_08ec;
				case 66:
					if (16 <= b)
					{
						num = 24;
						break;
					}
					goto IL_145d;
				case 28:
					if (4 <= b)
					{
						num = 109;
						break;
					}
					goto IL_101f;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 121;
						break;
					}
					goto IL_08ec;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 14)
					{
						num = 19;
						break;
					}
					goto IL_08ec;
				case 94:
					if (7 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0a06;
				case 109:
					value._tag = text3;
					goto IL_101f;
				case 116:
					if (5 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0b6c;
				case 17:
					value.showScheduleOutput = flag5;
					goto IL_08e0;
				case 52:
					if (9 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0ff9;
				case 114:
					value.ShowGoList = showGoList;
					return;
				case 65:
					num = ((b > b2) ? 101 : 23);
					break;
				case 77:
					if (2 <= b)
					{
						num = 69;
						break;
					}
					goto IL_10ef;
				case 83:
					value.showInteractOutput = flag;
					goto IL_0d56;
				case 26:
					if (9 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0c0a;
				case 4:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 113;
						break;
					}
					goto IL_073e;
				case 8:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.res;
					num3 = value.characterPosition;
					eCultivationAnimState = value.animState;
					flag3 = value.isMainCutscene;
					flag4 = value.showCutsceneEndOutput;
					flag = value.showInteractOutput;
					flag5 = value.showScheduleOutput;
					flag2 = value.showMainIdleOutput;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_1113;
				case 69:
					value._name = text2;
					goto IL_10ef;
				case 95:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0bda;
				case 105:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_07c5;
				case 2:
					if (6 <= b)
					{
						num = 58;
						break;
					}
					goto IL_10bf;
				case 60:
					value.showMainIdleOutput = flag2;
					goto IL_04fb;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_08ec;
				case 118:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0266;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != 18)
					{
					}
					goto IL_08ec;
				case 42:
					value._grouptag = grouptag;
					goto IL_0266;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 16)
					{
						num = 70;
						break;
					}
					goto IL_08ec;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 16;
						break;
					}
					goto IL_08ec;
				case 88:
					if (13 <= b)
					{
						num = 104;
						break;
					}
					goto IL_09a8;
				case 58:
					value._inputPortValues = inputPortValues;
					goto IL_10bf;
				case 106:
					value.characterPosition = num3;
					goto IL_1107;
				case 82:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, ECultivationAnimState, bool, bool, bool, bool, bool, int, int>(out *(int*)((UIntPtr)(&num3)), out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag5)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0be6;
				case 84:
					value.HideGoList = hideGoList;
					goto IL_0fed;
				case 73:
					if ((12) <= b)
					{
						num = 83;
						break;
					}
					goto IL_0d56;
				case 59:
					if (18 <= b)
					{
						num = 97;
						break;
					}
					return;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 120;
						break;
					}
					goto IL_08ec;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 89;
						break;
					}
					goto IL_08ec;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.res;
					num3 = value.characterPosition;
					eCultivationAnimState = value.animState;
					flag3 = value.isMainCutscene;
					flag4 = value.showCutsceneEndOutput;
					flag = value.showInteractOutput;
					flag5 = value.showScheduleOutput;
					flag2 = value.showMainIdleOutput;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_14a7;
				case 13:
					value.isMainCutscene = flag3;
					goto IL_0d89;
				case 23:
					num = ((value != null) ? 8 : 67);
					break;
				case 54:
					value.characterPosition = num3;
					goto IL_07c5;
				case 44:
					value._grouptag = grouptag;
					goto IL_112e;
				case 120:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 102;
						break;
					}
					goto IL_08ec;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 11)
					{
						num = 119;
						break;
					}
					goto IL_08ec;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 22;
						break;
					}
					goto IL_08ec;
				case 76:
					if (17 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0fed;
				case 91:
					if (5 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0f29;
				case 98:
					if (18 <= b)
					{
						num = 114;
						break;
					}
					return;
				case 30:
					value.showMainIdleOutput = flag2;
					goto IL_09bf;
				case 93:
					value.nodeIndex = num2;
					goto IL_0e6c;
				case 32:
					value._UID = uID;
					goto IL_06cb;
				case 99:
					value.showInteractOutput = flag;
					goto IL_0d7d;
				case 103:
					value.res = text;
					goto IL_151a;
				case 119:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							num = 6;
							break;
						}
						goto IL_08ec;
					}
					IL_06cb:
					num = 77;
					break;
					IL_04fb:
					num = 81;
					break;
					IL_0b6c:
					num = 2;
					break;
					IL_0d7d:
					num = 34;
					break;
					IL_0fed:
					num = 98;
					break;
					IL_0787:
					num = 55;
					break;
					IL_145d:
					num = 25;
					break;
					IL_0266:
					num = 95;
					break;
					IL_10bf:
					num = 94;
					break;
					IL_0e6c:
					num = 18;
					break;
					IL_07c5:
					num = 26;
					break;
					IL_09bf:
					num = 4;
					break;
					IL_0d56:
					num = 88;
					break;
					IL_10ef:
					num = 5;
					break;
					IL_0c0a:
					num = 62;
					break;
					IL_1113:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 92);
						break;
					}
					goto IL_08ec;
					IL_0481:
					num = 78;
					break;
					IL_101f:
					num = 116;
					break;
					IL_0f35:
					num = 76;
					break;
					IL_0f29:
					num = 80;
					break;
					IL_0bda:
					num = 91;
					break;
					IL_151a:
					num = 105;
					break;
					IL_0ff9:
					num = 53;
					break;
					IL_0d89:
					num = 74;
					break;
					IL_14a7:
					num = 38;
					break;
					IL_0be6:
					num = 96;
					break;
					IL_073e:
					num = 66;
					break;
					IL_09a8:
					num = 47;
					break;
					IL_113a:
					num = 59;
					break;
					IL_0a06:
					num = 108;
					break;
					IL_0d23:
					num = 118;
					break;
					IL_08e0:
					num = 87;
					break;
					IL_1107:
					num = 52;
					break;
					IL_112e:
					num = 28;
					break;
					IL_08ec:
					num = 29;
					break;
					IL_0543:
					num = 50;
					break;
					IL_0f82:
					num = 39;
					break;
					IL_0bce:
					num = 73;
					break;
				}
			}
		}
	}
}
