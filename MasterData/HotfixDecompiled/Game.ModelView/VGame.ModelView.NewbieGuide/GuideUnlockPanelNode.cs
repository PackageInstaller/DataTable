namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("功能解锁面板", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideUnlockPanelNode : GuideFlowNodeBase, IMemoryPackable<GuideUnlockPanelNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideUnlockPanelNodeFormatter : MemoryPackFormatter<GuideUnlockPanelNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideUnlockPanelNode value)
			{
				GuideUnlockPanelNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideUnlockPanelNode value)
			{
				GuideUnlockPanelNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("图标(TbIcon名)", 0)]
		[fsSerializeAs("Icon")]
		[MemoryPackOrder(1)]
		public string Icon;

		[Game.Base.UniScript.CanvasCore.Design.Name("解锁文字ID", 0)]
		[fsSerializeAs("UnlockTextID")]
		[MemoryPackOrder(2)]
		public int UnlockTextID;

		[Game.Base.UniScript.CanvasCore.Design.Name("标题文字ID", 0)]
		[fsSerializeAs("TitleTextID")]
		[MemoryPackOrder(3)]
		public int TitleTextID;

		[Game.Base.UniScript.CanvasCore.Design.Name("正文文字ID", 0)]
		[fsSerializeAs("ContentTextID")]
		[MemoryPackOrder(4)]
		public int ContentTextID;

		[NonSerialized]
		public Flow cachedFlow;

		static GuideUnlockPanelNode()
		{
			GuideUnlockPanelNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1235_default;
			__obf_state_1235_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideUnlockPanelNode[]>())
				{
					goto __obf_state_1235_0;
				}
				goto IL_007c;
			__obf_state_1235_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideUnlockPanelNode[]>)(new ArrayFormatter<GuideUnlockPanelNode>()));
				goto IL_007c;
			__obf_state_1235_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideUnlockPanelNode>)(new GuideUnlockPanelNodeFormatter()));
				goto IL_0074;
			__obf_state_1235_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideUnlockPanelNode>())
				{
					goto __obf_state_1235_5;
				}
				goto IL_0074;
			__obf_state_1235_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1235_2;
				}
				return;
			__obf_state_1235_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_007c:
				goto __obf_state_1235_1;
			IL_0074:
				goto __obf_state_1235_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideUnlockPanelNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.Icon);
			writer.WriteUnmanaged(in value.UnlockTextID, in value.TitleTextID, in value.ContentTextID, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideUnlockPanelNode? value)
		{
			int num = 82;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int unlockTextID = default;
			int titleTextID = default;
			int contentTextID = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string icon = default;
			while (true)
			{
				switch (num)
				{
				case 67:
					b2 = (byte)num3;
					num = ((b != b2) ? 42 : 7);
					break;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Icon = icon;
					value.UnlockTextID = unlockTextID;
					value.TitleTextID = titleTextID;
					value.ContentTextID = contentTextID;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 73;
						break;
					}
					goto IL_0f95;
				case 22:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0ac1;
				case 89:
					value.Icon = icon;
					goto IL_0275;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&unlockTextID)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_0f95;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_0f95;
				case 58:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0acd;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_0f95;
				case 78:
					value.nodeIndex = num2;
					return;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&titleTextID)));
					if (b != 9)
					{
						num = 19;
						break;
					}
					goto IL_0f95;
				case 0:
					value.UnlockTextID = unlockTextID;
					goto IL_0500;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					icon = value.Icon;
					unlockTextID = value.UnlockTextID;
					titleTextID = value.TitleTextID;
					contentTextID = value.ContentTextID;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					icon = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&unlockTextID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&titleTextID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&contentTextID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0cb5;
				case 49:
					value._grouptag = grouptag;
					goto IL_0ac1;
				case 45:
					value._ID = iD;
					goto IL_0547;
				case 7:
					num = ((value != null) ? 37 : 59);
					break;
				case 16:
					if (6 <= b)
					{
						num = 79;
						break;
					}
					goto IL_088e;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_0523;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 13 : 13);
						num = 67;
					}
					else
					{
						num = 85;
					}
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0f95;
				case 76:
					if ((12) <= b)
					{
						num = 61;
						break;
					}
					goto IL_0f3f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&titleTextID)));
					if (b != 9)
					{
						num = 84;
						break;
					}
					goto IL_0f95;
				case 23:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0cd1;
				case 91:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0547;
				case 85:
					value = null;
					return;
				case 35:
					value.CheckpointStepId = checkpointStepId;
					goto IL_02dd;
				case 41:
					value.UnlockTextID = unlockTextID;
					goto IL_0a99;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&unlockTextID)));
					if (b != 8)
					{
						num = 5;
						break;
					}
					goto IL_0f95;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0f95;
				case 30:
					value._name = text;
					goto IL_09b3;
				case 17:
					value._UID = uID;
					goto IL_0c2b;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0c2b;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					icon = value.Icon;
					unlockTextID = value.UnlockTextID;
					titleTextID = value.TitleTextID;
					contentTextID = value.ContentTextID;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_0388;
				case 55:
					icon = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_0f95;
				case 73:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0f95;
				case 61:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0f3f;
				case 77:
					if (11 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0ced;
				case 47:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0553;
				case 51:
					value._UID = uID;
					goto IL_084c;
				case 6:
					if (13 <= b)
					{
						num = 74;
						break;
					}
					return;
				case 74:
					value.nodeIndex = num2;
					return;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&contentTextID)));
					if (b != 10)
					{
						num = 80;
						break;
					}
					goto IL_0f95;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					icon = null;
					unlockTextID = 0;
					titleTextID = 0;
					contentTextID = 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0388;
				case 12:
					value.TitleTextID = titleTextID;
					goto IL_0553;
				case 79:
					value._inputPortValues = inputPortValues;
					goto IL_088e;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 13)
					{
					}
					goto IL_0f95;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0f95;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0f95;
				case 28:
					value.ContentTextID = contentTextID;
					goto IL_0c5c;
				case 18:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_09b3;
				case 8:
					value.TitleTextID = titleTextID;
					goto IL_0a69;
				case 10:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0500;
				case 32:
					if (7 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0275;
				case 14:
					icon = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_0f95;
				case 9:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0523;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0f95;
				case 68:
					if (2 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0eb4;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 11)
					{
						num = 44;
						break;
					}
					goto IL_0f95;
				case 52:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 81;
						break;
					}
					goto IL_0f95;
				case 69:
					if (11 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02dd;
				case 42:
					num = ((b <= b2) ? 3 : 63);
					break;
				case 46:
					value._ID = iD;
					goto IL_0acd;
				case 13:
					if (value == null)
					{
						goto IL_093e;
					}
					goto IL_0cb5;
				case 29:
					if (10 <= b)
					{
						num = 26;
						break;
					}
					goto IL_066d;
				case 38:
					value._tag = text2;
					goto IL_0cd1;
				case 75:
					value._name = text;
					goto IL_0eb4;
				case 88:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0a8d;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 13;
					goto IL_0f95;
				case 11:
					value._grouptag = grouptag;
					goto IL_0ed0;
				case 70:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0a99;
				case 83:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0ed0;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_0f95;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a0d;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&contentTextID)));
					if (b != 10)
					{
						num = 39;
						break;
					}
					goto IL_0f95;
				case 57:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_01ad;
				case 15:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0c5c;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					icon = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int, bool, int>(out *(int*)((UIntPtr)(&unlockTextID)), out *(int*)((UIntPtr)(&titleTextID)), out *(int*)((UIntPtr)(&contentTextID)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_093e;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != (12))
					{
						num = 65;
						break;
					}
					goto IL_0f95;
				case 71:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0ced;
				case 64:
					if (9 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0a69;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != (12))
					{
						num = 2;
						break;
					}
					goto IL_0f95;
				case 26:
					value.ContentTextID = contentTextID;
					goto IL_066d;
				case 72:
					if (13 <= b)
					{
						num = 78;
						break;
					}
					return;
				case 62:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_084c;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 11)
					{
						num = 87;
						break;
					}
					goto IL_0f95;
				case 3:
					num = ((value != null) ? 4 : 53);
					break;
				case 40:
					value._tag = text2;
					goto IL_0a0d;
				case 63:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideUnlockPanelNode)), ((b2)), ((b)));
					return;
				case 90:
					if ((12) <= b)
					{
						num = 88;
						break;
					}
					goto IL_0a8d;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0f95;
				case 43:
					value.Icon = icon;
					goto IL_01ad;
				case 86:
					{
						value = new GuideUnlockPanelNode();
						num = (MemoryPackSerializer.release ? 62 : 50);
						break;
					}
					IL_09b3:
					num = 22;
					break;
					IL_0a99:
					num = 64;
					break;
					IL_02dd:
					num = 90;
					break;
					IL_01ad:
					num = 70;
					break;
					IL_0cd1:
					num = 58;
					break;
					IL_0a0d:
					num = 91;
					break;
					IL_0ac1:
					num = 24;
					break;
					IL_0ed0:
					num = 23;
					break;
					IL_0a8d:
					num = 6;
					break;
					IL_066d:
					num = 69;
					break;
					IL_093e:
					num = 86;
					break;
					IL_0f3f:
					num = 72;
					break;
					IL_0acd:
					num = 9;
					break;
					IL_0eb4:
					num = 83;
					break;
					IL_0f95:
					num = 13;
					break;
					IL_0523:
					num = 57;
					break;
					IL_0a69:
					num = 29;
					break;
					IL_0c5c:
					num = 77;
					break;
					IL_088e:
					num = 32;
					break;
					IL_0275:
					num = 10;
					break;
					IL_084c:
					num = 68;
					break;
					IL_0553:
					num = 15;
					break;
					IL_0ced:
					num = 76;
					break;
					IL_0547:
					num = 16;
					break;
					IL_0388:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 31 : 33);
						break;
					}
					goto IL_0f95;
					IL_0cb5:
					num = 21;
					break;
					IL_0500:
					num = 47;
					break;
					IL_0c2b:
					num = 18;
					break;
				}
			}
		}
	}
}
