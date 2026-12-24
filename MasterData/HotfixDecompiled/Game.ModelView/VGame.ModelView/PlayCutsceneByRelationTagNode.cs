namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("根据好感度角色映射Tag播放cutscene节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(0)]
	[Color("0E5A8A", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PlayCutsceneByRelationTagNode : CutsceneNodeBase, ISkipableNode, IMemoryPackable<PlayCutsceneByRelationTagNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PlayCutsceneByRelationTagNodeFormatter : MemoryPackFormatter<PlayCutsceneByRelationTagNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayCutsceneByRelationTagNode value)
			{
				PlayCutsceneByRelationTagNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PlayCutsceneByRelationTagNode value)
			{
				PlayCutsceneByRelationTagNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("AbstractTags")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("抽象Tag列表", 0)]
		[HideInInspector]
		public List<string> AbstractTags = new List<string>();

		[fsSerializeAs("canSkip")]
		[MemoryPackOrder(2)]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情可跳过", 0)]
		public bool canSkip;

		[NonSerialized]
		public FlowOutput skipOutput;

		[NonSerialized]
		public Flow cachedFlow;

		[NonSerialized]
		public List<ValueInput<int>> characterInputs = new List<ValueInput<int>>();

		private int selectedDialogueIndex = -1;

		private readonly List<string> cutsceneList = new List<string>();

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public bool cameraBlendOverridden;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public CinemachineBlendDefinition.Style originalCameraBlendStyle;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public float originalCameraBlendTime;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public CinemachineBrain overriddenCameraBrain;

		[NonSerialized]
		public string waitPanelCloseName;

		[NonSerialized]
		public ETTask waitPanelCloseTcs;

		public override bool blockOnPrepare => (byte)(1) != 0;

		bool ISkipableNode.canSkip => canSkip;

		FlowOutput ISkipableNode.skipOutput => skipOutput;

		Flow ISkipableNode.cachedFlow => cachedFlow;

		string ISkipableNode.waitPanelCloseName
		{
			get
			{
				return waitPanelCloseName;
			}
			set
			{
				waitPanelCloseName = value;
			}
		}

		ETTask ISkipableNode.waitPanelCloseTcs
		{
			get
			{
				return waitPanelCloseTcs;
			}
			set
			{
				waitPanelCloseTcs = value;
			}
		}

		public void EnsureSlotData()
		{
						goto __obf_state_992_default;
			__obf_state_992_1:
				AbstractTags.Add(string.Empty);
				return;
			__obf_state_992_3:
				if (AbstractTags.Count == 0)
				{
					goto __obf_state_992_1;
				}
				return;
			__obf_state_992_0:
				AbstractTags = new List<string>();
				goto IL_001e;
			__obf_state_992_default:
				{
					if (AbstractTags == null)
					{
						goto __obf_state_992_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_992_3;


		}

		static PlayCutsceneByRelationTagNode()
		{
			PlayCutsceneByRelationTagNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_993_default;
			__obf_state_993_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayCutsceneByRelationTagNode[]>)(new ArrayFormatter<PlayCutsceneByRelationTagNode>()));
				goto IL_005b;
			__obf_state_993_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_993_4;
				}
				return;
			__obf_state_993_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayCutsceneByRelationTagNode>())
				{
					goto __obf_state_993_3;
				}
				goto IL_0063;
			__obf_state_993_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_993_5:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayCutsceneByRelationTagNode[]>())
				{
					goto __obf_state_993_1;
				}
				goto IL_005b;
			__obf_state_993_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayCutsceneByRelationTagNode>)(new PlayCutsceneByRelationTagNodeFormatter()));
				goto IL_0063;
			__obf_state_993_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0053;
			__obf_state_993_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_993_7;
					}
					goto IL_0053;
				}
			IL_0053:
				goto __obf_state_993_2;
			IL_005b:
				goto __obf_state_993_6;
			IL_0063:
				goto __obf_state_993_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayCutsceneByRelationTagNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.res);
			writer.WriteValue(in value.AbstractTags);
			writer.WriteUnmanaged(in value.canSkip, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PlayCutsceneByRelationTagNode? value)
		{
			int num = 33;
			int iD = default;
			int num3 = default;
			byte b = default;
			List<string> hideGoList = default;
			List<string> abstractTags = default;
			List<string> showGoList = default;
			int graphIndex = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string text3 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					value._ID = iD;
					goto IL_0a03;
				case 22:
					value.nodeIndex = num3;
					goto IL_02e4;
				case 69:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0a03;
				case 82:
					if (2 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0bab;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 19;
						break;
					}
					goto IL_0c87;
				case 62:
					value._name = text2;
					goto IL_0bab;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 45;
						break;
					}
					goto IL_0c87;
				case 43:
					if (11 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0780;
				case 66:
					value.res = text3;
					goto IL_0a83;
				case 41:
					if (value != null)
					{
						goto IL_0400;
					}
					goto IL_04bb;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&abstractTags)));
					if (b != 8)
					{
						num = 72;
						break;
					}
					goto IL_0c87;
				case 61:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					goto IL_01a9;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != 13)
					{
					}
					goto IL_0c87;
				case 52:
					value.res = text3;
					goto IL_0f9e;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 11)
					{
						num = 68;
						break;
					}
					goto IL_0c87;
				case 28:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.AbstractTags = abstractTags;
					value.canSkip = flag;
					value.nodeIndex = num3;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 90:
					if (5 <= b)
					{
						num = 85;
						break;
					}
					goto IL_07f4;
				case 63:
					value.HideGoList = hideGoList;
					goto IL_0b86;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					abstractTags = null;
					flag = (byte)(0) != 0;
					num3 = 0;
					graphIndex = ExprUtility.Multiply((-1691519837), (0));
					hideGoList = null;
					showGoList = null;
					goto IL_060f;
				case 53:
					if (10 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0cae;
				case 71:
					value._grouptag = grouptag;
					goto IL_0860;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_0c87;
				case 67:
					if (13 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 75:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0c87;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					abstractTags = value.AbstractTags;
					flag = value.canSkip;
					num3 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_060f;
				case 0:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0c1d;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_0c87;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&abstractTags)));
					if (b != 8)
					{
						num = 36;
						break;
					}
					goto IL_0c87;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 59 : 20);
					break;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0c87;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PlayCutsceneByRelationTagNode)), ((b2)), ((b)));
					return;
				case 30:
					value.ShowGoList = showGoList;
					return;
				case 56:
					if (11 <= b)
					{
						num = 18;
						break;
					}
					goto IL_09f7;
				case 32:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0cd3;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_041a;
				case 25:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_0b86;
				case 11:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_041a;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 35;
						break;
					}
					goto IL_0c87;
				case 20:
					num = ((value == null) ? 64 : 47);
					break;
				case 18:
					value.GraphIndex = graphIndex;
					goto IL_09f7;
				case 3:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0293;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 79;
						break;
					}
					goto IL_0c87;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 89;
						break;
					}
					goto IL_0c87;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_0c87;
				case 1:
					if (6 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0bd5;
				case 64:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					abstractTags = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_04bb;
				case 5:
					value._UID = uID;
					goto IL_09df;
				case 91:
					if (3 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0860;
				case 26:
					if (9 <= b)
					{
						num = 65;
						break;
					}
					goto IL_08a1;
				case 44:
					value.canSkip = flag;
					goto IL_0f3f;
				case 79:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0c87;
				case 76:
					value._tag = text;
					goto IL_0426;
				case 39:
					value.AbstractTags = abstractTags;
					goto IL_01a9;
				case 84:
					value._grouptag = grouptag;
					goto IL_0b92;
				case 37:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0f9e;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 13;
					goto IL_0c87;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 13 : 13);
						num = 2;
					}
					else
					{
						num = 80;
					}
					break;
				case 74:
					value.GraphIndex = graphIndex;
					goto IL_0780;
				case 27:
					if (9 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0f3f;
				case 86:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0f87;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 58;
						break;
					}
					goto IL_0c87;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 10)
					{
						num = 77;
						break;
					}
					goto IL_0c87;
				case 49:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_0c87;
				case 87:
					value._UID = uID;
					goto IL_0183;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0c87;
				case 50:
					if (3 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0b92;
				case 51:
					if (13 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 65:
					value.canSkip = flag;
					goto IL_08a1;
				case 83:
					num = ((value != null) ? 6 : 9);
					break;
				case 46:
					value.ShowGoList = showGoList;
					return;
				case 42:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 76;
						break;
					}
					goto IL_0426;
				case 31:
					value.nodeIndex = num3;
					goto IL_0cae;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 70;
						break;
					}
					goto IL_0c87;
				case 78:
					value._inputPortValues = inputPortValues;
					goto IL_0bd5;
				case 59:
					num = ((b > b2) ? 13 : 83);
					break;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 88;
						break;
					}
					goto IL_0c87;
				case 10:
					value.HideGoList = hideGoList;
					goto IL_0cd3;
				case 60:
					if (7 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0a83;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != (12))
					{
						num = 81;
						break;
					}
					goto IL_0c87;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 87;
						break;
					}
					goto IL_0183;
				case 57:
					if (10 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02e4;
				case 7:
					value = new PlayCutsceneByRelationTagNode();
					num = ((!MemoryPackSerializer.release) ? 12 : 16);
					break;
				case 47:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					abstractTags = value.AbstractTags;
					flag = value.canSkip;
					num3 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&abstractTags)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0400;
				case 85:
					value._ID = iD;
					goto IL_07f4;
				case 48:
					value.AbstractTags = abstractTags;
					goto IL_0c1d;
				case 29:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_0c87;
				case 8:
					value._name = text2;
					goto IL_0293;
				case 88:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 73;
						break;
					}
					goto IL_0c87;
				case 14:
					value._tag = text;
					goto IL_0f87;
				case 80:
					value = null;
					return;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_0c87;
				case 16:
					{
						if ((1) <= b)
						{
							num = 5;
							break;
						}
						goto IL_09df;
					}
					IL_0400:
					num = 28;
					break;
					IL_04bb:
					num = 7;
					break;
					IL_0a83:
					num = 0;
					break;
					IL_0a03:
					num = 11;
					break;
					IL_0c1d:
					num = 26;
					break;
					IL_0780:
					num = 25;
					break;
					IL_0183:
					num = 3;
					break;
					IL_0860:
					num = 86;
					break;
					IL_0cae:
					num = 43;
					break;
					IL_0f87:
					num = 69;
					break;
					IL_060f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 75 : 38);
						break;
					}
					goto IL_0c87;
					IL_0c87:
					num = 41;
					break;
					IL_02e4:
					num = 56;
					break;
					IL_0b86:
					num = 51;
					break;
					IL_0b92:
					num = 42;
					break;
					IL_0426:
					num = 90;
					break;
					IL_0f3f:
					num = 53;
					break;
					IL_08a1:
					num = 57;
					break;
					IL_07f4:
					num = 1;
					break;
					IL_09df:
					num = 82;
					break;
					IL_0bd5:
					num = 60;
					break;
					IL_0f9e:
					num = 61;
					break;
					IL_0293:
					num = 50;
					break;
					IL_0bab:
					num = 91;
					break;
					IL_01a9:
					num = 27;
					break;
					IL_041a:
					num = 37;
					break;
					IL_0cd3:
					num = 67;
					break;
					IL_09f7:
					num = 32;
					break;
				}
			}
		}
	}
}
