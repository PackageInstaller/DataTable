namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("天选时刻", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class LuckyMomentNode : TriggerNode, IMemoryPackable<LuckyMomentNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class LuckyMomentNodeFormatter : MemoryPackFormatter<LuckyMomentNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LuckyMomentNode value)
			{
				LuckyMomentNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LuckyMomentNode value)
			{
				LuckyMomentNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Flow cachedFlow;

		[fsSerializeAs("Stage")]
		[Game.Base.UniScript.CanvasCore.Design.Name("阶段", 0)]
		[MemoryPackOrder(1)]
		public ELuckyMomentStage Stage;

		[fsSerializeAs("Content")]
		[Game.Base.UniScript.CanvasCore.Design.Name("内容", 0)]
		[MemoryPackOrder(2)]
		[TextAreaField(3)]
		[PreViewTextIDField]
		public int Content;

		[fsSerializeAs("Option1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("选项一", 0)]
		[MemoryPackOrder(3)]
		[PreViewTextIDField]
		public int Option1;

		[fsSerializeAs("Option2")]
		[Game.Base.UniScript.CanvasCore.Design.Name("选项二", 0)]
		[MemoryPackOrder(4)]
		[PreViewTextIDField]
		public int Option2;

		[fsSerializeAs("Option3")]
		[Game.Base.UniScript.CanvasCore.Design.Name("选项三", 0)]
		[MemoryPackOrder(5)]
		[PreViewTextIDField]
		public int Option3;

		[fsSerializeAs("Data")]
		[MemoryPackOrder(6)]
		[Game.Base.UniScript.CanvasCore.Design.Name("Data", 0)]
		public LiveRoomData Data;

		[fsSerializeAs("LastNode")]
		[MemoryPackOrder(7)]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否最后一个节点", 0)]
		public bool LastNode;

		public bool ClickOptionFlag;

		private bool _initFlag;

		public override bool blockOnPrepare => (byte)(1) != 0;

		public void ApplyPreloadedAssets()
		{
			int num = 0;
			LiveRoomData liveRoomData3 = default;
			LiveRoomData liveRoomData = default;
			object videoClip = default;
			while (true)
			{
				LiveRoomData liveRoomData2;
				object obj;
				LiveRoomData liveRoomData4;
				switch (num)
				{
				case 4:
					liveRoomData2 = liveRoomData3;
					obj = null;
					goto IL_00ab;
				default:
					if (Data != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					liveRoomData4 = Data;
					if (Data.videoSource == VideoSource.VideoClip)
					{
						liveRoomData3 = liveRoomData4;
						num = 3;
						break;
					}
					goto IL_0093;
				case 3:
					liveRoomData4 = liveRoomData3;
					if (string.IsNullOrEmpty(Data.Video))
					{
						goto IL_0093;
					}
					liveRoomData3 = liveRoomData4;
					num = 5;
					break;
				case 5:
					liveRoomData2 = liveRoomData3;
					obj = DialogueUtil.GetPreloadedAsset<VideoClip>((string)(Data.Video));
					goto IL_00ab;
				case 2:
					{
						liveRoomData.videoClip = (VideoClip)videoClip;
						Data.lastVideoClip = Data.videoClip;
						Data.imageSprite = DialogueUtil.GetPreloadedSprite((string)(Data.Image));
						Data.lastImageSprite = Data.imageSprite;
						Data.imageSprite0 = DialogueUtil.GetPreloadedSprite((string)(Data.Image0));
						Data.lastImageSprite0 = Data.imageSprite0;
						Data.imageSprite1 = DialogueUtil.GetPreloadedSprite((string)(Data.Image1));
						Data.lastImageSprite1 = Data.imageSprite1;
						Data.imageSprite2 = DialogueUtil.GetPreloadedSprite((string)(Data.Image2));
						Data.lastImageSprite2 = Data.imageSprite2;
						Data.imageSprite3 = DialogueUtil.GetPreloadedSprite((string)(Data.Image3));
						Data.lastImageSprite3 = Data.imageSprite3;
						Data.blockerSprite = DialogueUtil.GetPreloadedSprite((string)(Data.ImageBlocker));
						Data.lastBlockerSprite = Data.blockerSprite;
						return;
					}
					IL_00ab:
					videoClip = obj;
					liveRoomData = liveRoomData2;
					num = 2;
					break;
					IL_0093:
					liveRoomData3 = liveRoomData4;
					num = 4;
					break;
				}
			}
		}

		static LuckyMomentNode()
		{
			LuckyMomentNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_971_default;
			__obf_state_971_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LuckyMomentNode>())
				{
					goto __obf_state_971_6;
				}
				goto IL_00a3;
			__obf_state_971_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LuckyMomentNode[]>)(new ArrayFormatter<LuckyMomentNode>()));
				goto IL_00c4;
			__obf_state_971_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00ae;
			__obf_state_971_0:
				if (!MemoryPackFormatterProvider.IsRegistered<LuckyMomentNode[]>())
				{
					goto __obf_state_971_5;
				}
				goto IL_00c4;
			__obf_state_971_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LuckyMomentNode>)(new LuckyMomentNodeFormatter()));
				goto IL_00a3;
			__obf_state_971_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_971_1;
				}
				goto IL_00ae;
			__obf_state_971_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ELuckyMomentStage>)(new UnmanagedFormatter<ELuckyMomentStage>()));
				return;
			__obf_state_971_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ELuckyMomentStage>())
					{
						goto __obf_state_971_2;
					}
					return;
				}
			IL_00c4:
				goto __obf_state_971_7;
			IL_00a3:
				goto __obf_state_971_0;
			IL_00ae:
				goto __obf_state_971_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LuckyMomentNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (14) : ExprUtility.Add((1343776737), (-1343776723)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.Stage, in value.Content, in value.Option1, in value.Option2, in value.Option3);
			writer.WritePackable(in value.Data);
			writer.WriteUnmanaged(in value.LastNode, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LuckyMomentNode? value)
		{
			int num = 96;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			ELuckyMomentStage stage = default;
			LiveRoomData data = default;
			int option2 = default;
			int content = default;
			byte b2 = default;
			int num4 = default;
			int option = default;
			int num3 = default;
			int option3 = default;
			bool lastNode = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0a9e;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0a9e;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELuckyMomentStage>(out *(ELuckyMomentStage*)((UIntPtr)(&stage)));
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_0a9e;
				case 20:
					value._ID = iD;
					goto IL_0425;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(LiveRoomData?*)((UIntPtr)(&data)));
					if (b != (12))
					{
						num = 26;
						break;
					}
					goto IL_0a9e;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option2)));
					if (b != 9)
					{
						num = 41;
						break;
					}
					goto IL_0a9e;
				case 3:
					if (5 <= b)
					{
						num = 98;
						break;
					}
					goto IL_09f5;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_0a9e;
				case 84:
					value.Content = content;
					goto IL_0e0d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 19 : 93);
					}
					else
					{
						num = 48;
					}
					break;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0a9e;
				case 51:
					value = new LuckyMomentNode();
					num = ((!MemoryPackSerializer.release) ? 85 : 5);
					break;
				case 15:
					b2 = (byte)num4;
					num = ((b == b2) ? 18 : 24);
					break;
				case 32:
					if (6 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0e85;
				case 14:
					value._UID = uID;
					goto IL_0c56;
				case 42:
					value.Option1 = option2;
					goto IL_032d;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 10;
						break;
					}
					goto IL_0a9e;
				case 48:
					value = null;
					return;
				case 93:
					num2 = 14;
					goto IL_115c;
				case 40:
					if (14 <= b)
					{
						num = 89;
						break;
					}
					return;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 14)
					{
					}
					goto IL_0a9e;
				case 71:
					value.Option2 = option3;
					goto IL_070c;
				case 2:
					value._UID = uID;
					goto IL_109a;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0a9e;
				case 65:
					value._name = text;
					goto IL_0dbc;
				case 21:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 72;
						break;
					}
					goto IL_0862;
				case 38:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					stage = (ELuckyMomentStage)(0);
					content = 0;
					option2 = 0;
					option3 = 0;
					option = 0;
					data = null;
					lastNode = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0c4b;
				case 7:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_070c;
				case 69:
					if (13 <= b)
					{
						num = 0;
						break;
					}
					goto IL_056d;
				case 91:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0a9e;
				case 82:
					if (8 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0e0d;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LuckyMomentNode)), ((b2)), ((b)));
					return;
				case 1:
					value.Option3 = option;
					goto IL_10a6;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELuckyMomentStage, int, int, int, int>(out *(ELuckyMomentStage*)((UIntPtr)(&stage)), out *(int*)((UIntPtr)(&content)), out *(int*)((UIntPtr)(&option2)), out *(int*)((UIntPtr)(&option3)), out *(int*)((UIntPtr)(&option)));
					data = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<LiveRoomData>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&lastNode)), out *(int*)((UIntPtr)(&num3)));
					goto IL_05da;
				case 29:
					if ((12) <= b)
					{
						num = 76;
						break;
					}
					goto IL_0c62;
				case 94:
					value._grouptag = grouptag;
					goto IL_1120;
				case 12:
					value.LastNode = lastNode;
					goto IL_0206;
				case 57:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_0a9e;
				case 99:
					value._inputPortValues = inputPortValues;
					goto IL_0cfa;
				case 85:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0c56;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option2)));
					if (b != 9)
					{
						num = 53;
						break;
					}
					goto IL_0a9e;
				case 36:
					value._tag = text2;
					goto IL_0be4;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&lastNode)));
					if (b != 13)
					{
						num = 83;
						break;
					}
					goto IL_0a9e;
				case 43:
					value._grouptag = grouptag;
					goto IL_0a01;
				case 80:
					value.Option2 = option3;
					goto IL_027c;
				case 63:
					if (10 <= b)
					{
						num = 80;
						break;
					}
					goto IL_027c;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&content)));
					if (b != 8)
					{
						num = 86;
						break;
					}
					goto IL_0a9e;
				case 30:
					value.Data = data;
					goto IL_089c;
				case 62:
					value.Stage = stage;
					goto IL_0c0d;
				case 31:
					if (6 <= b)
					{
						num = 99;
						break;
					}
					goto IL_0cfa;
				case 59:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0e25;
				case 24:
					num = ((b <= b2) ? 79 : 45);
					break;
				case 37:
					value.Option1 = option2;
					goto IL_0d7b;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 23;
						break;
					}
					goto IL_0a9e;
				case 61:
					value._inputPortValues = inputPortValues;
					goto IL_0e85;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Stage = stage;
					value.Content = content;
					value.Option1 = option2;
					value.Option2 = option3;
					value.Option3 = option;
					value.Data = data;
					value.LastNode = lastNode;
					value.nodeIndex = num3;
					return;
				case 60:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0a01;
				case 50:
					if (13 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0206;
				case 54:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0425;
				case 95:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0386;
				case 0:
					value.LastNode = lastNode;
					goto IL_056d;
				case 47:
					if (11 <= b)
					{
						num = 1;
						break;
					}
					goto IL_10a6;
				case 67:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0be4;
				case 70:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_0a9e;
				case 18:
					num = ((value == null) ? 33 : 78);
					break;
				case 72:
					value.Option3 = option;
					goto IL_0862;
				case 74:
					if (7 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0c0d;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0a9e;
				case 5:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_109a;
				case 39:
					value.nodeIndex = num3;
					return;
				case 87:
					if (3 <= b)
					{
						num = 94;
						break;
					}
					goto IL_1120;
				case 79:
					num = ((value == null) ? 38 : 75);
					break;
				case 76:
					value.Data = data;
					goto IL_0c62;
				case 35:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0d7b;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 70;
						break;
					}
					goto IL_0a9e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELuckyMomentStage>(out *(ELuckyMomentStage*)((UIntPtr)(&stage)));
					if (b != 7)
					{
						num = 77;
						break;
					}
					goto IL_0a9e;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&content)));
					if (b != 8)
					{
						num = 13;
						break;
					}
					goto IL_0a9e;
				case 22:
					value.Content = content;
					goto IL_0e25;
				case 75:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					stage = value.Stage;
					content = value.Content;
					option2 = value.Option1;
					option3 = value.Option2;
					option = value.Option3;
					data = value.Data;
					lastNode = value.LastNode;
					num3 = value.nodeIndex;
					goto IL_0c4b;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option3)));
					if (b != 10)
					{
						num = 16;
						break;
					}
					goto IL_0a9e;
				case 52:
					value._tag = text2;
					goto IL_0386;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 14;
					goto IL_0a9e;
				case 81:
					if (value != null)
					{
						goto IL_02f7;
					}
					goto IL_05da;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&lastNode)));
					if (b != 13)
					{
						num = 97;
						break;
					}
					goto IL_0a9e;
				case 34:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_089c;
				case 73:
					value.Stage = stage;
					goto IL_098f;
				case 4:
					if (2 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0c19;
				case 25:
					if (2 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0dbc;
				case 55:
					if (7 <= b)
					{
						num = 73;
						break;
					}
					goto IL_098f;
				case 89:
					value.nodeIndex = num3;
					return;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 91;
						break;
					}
					goto IL_0a9e;
				case 88:
					value._name = text;
					goto IL_0c19;
				case 68:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 39;
						break;
					}
					return;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 92;
						break;
					}
					goto IL_0a9e;
				case 78:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					stage = value.Stage;
					content = value.Content;
					option2 = value.Option1;
					option3 = value.Option2;
					option = value.Option3;
					data = value.Data;
					lastNode = value.LastNode;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELuckyMomentStage>(out *(ELuckyMomentStage*)((UIntPtr)(&stage)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&content)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(LiveRoomData?*)((UIntPtr)(&data)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&lastNode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_02f7;
				case 98:
					value._ID = iD;
					goto IL_09f5;
				case 90:
					if (9 <= b)
					{
						num = 42;
						break;
					}
					goto IL_032d;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&option)));
					if (b != 11)
					{
						num = 58;
						break;
					}
					goto IL_0a9e;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(LiveRoomData?*)((UIntPtr)(&data)));
					if (b != (12))
					{
						num = 64;
						break;
					}
					goto IL_0a9e;
				case 19:
					{
						num2 = 14;
						goto IL_115c;
					}
					IL_056d:
					num = 40;
					break;
					IL_0c4b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 56);
						break;
					}
					goto IL_0a9e;
					IL_0c19:
					num = 87;
					break;
					IL_098f:
					num = 59;
					break;
					IL_0a9e:
					num = 81;
					break;
					IL_02f7:
					num = 6;
					break;
					IL_0425:
					num = 31;
					break;
					IL_0862:
					num = 29;
					break;
					IL_0dbc:
					num = 60;
					break;
					IL_109a:
					num = 4;
					break;
					IL_070c:
					num = 47;
					break;
					IL_0e0d:
					num = 35;
					break;
					IL_115c:
					num4 = num2;
					num = 15;
					break;
					IL_0386:
					num = 3;
					break;
					IL_0d7b:
					num = 7;
					break;
					IL_032d:
					num = 63;
					break;
					IL_0c56:
					num = 25;
					break;
					IL_0e25:
					num = 90;
					break;
					IL_0c0d:
					num = 82;
					break;
					IL_089c:
					num = 69;
					break;
					IL_0e85:
					num = 74;
					break;
					IL_027c:
					num = 21;
					break;
					IL_0a01:
					num = 67;
					break;
					IL_0be4:
					num = 54;
					break;
					IL_0cfa:
					num = 55;
					break;
					IL_0206:
					num = 68;
					break;
					IL_1120:
					num = 95;
					break;
					IL_09f5:
					num = 32;
					break;
					IL_0c62:
					num = 50;
					break;
					IL_05da:
					num = 51;
					break;
					IL_10a6:
					num = 34;
					break;
				}
			}
		}
	}
}
