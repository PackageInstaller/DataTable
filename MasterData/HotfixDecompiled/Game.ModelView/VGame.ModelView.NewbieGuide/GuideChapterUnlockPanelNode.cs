namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("章节解锁面板", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideChapterUnlockPanelNode : GuideFlowNodeBase, IMemoryPackable<GuideChapterUnlockPanelNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideChapterUnlockPanelNodeFormatter : MemoryPackFormatter<GuideChapterUnlockPanelNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideChapterUnlockPanelNode value)
			{
				GuideChapterUnlockPanelNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideChapterUnlockPanelNode value)
			{
				GuideChapterUnlockPanelNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("剧本ID", 0)]
		[fsSerializeAs("ScriptId")]
		[MemoryPackOrder(1)]
		public int ScriptId;

		[Game.Base.UniScript.CanvasCore.Design.Name("跳转ID(0=不显示跳转)", 0)]
		[fsSerializeAs("JumpId")]
		[MemoryPackOrder(2)]
		public int JumpId;

		[NonSerialized]
		public Flow cachedFlow;

		static GuideChapterUnlockPanelNode()
		{
			GuideChapterUnlockPanelNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideChapterUnlockPanelNode>)(new GuideChapterUnlockPanelNodeFormatter()));
					goto IL_0058;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideChapterUnlockPanelNode[]>)(new ArrayFormatter<GuideChapterUnlockPanelNode>()));
					break;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideChapterUnlockPanelNode[]>())
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GuideChapterUnlockPanelNode>())
						{
							num = 1;
							continue;
						}
						goto IL_0058;
					}
					IL_0058:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideChapterUnlockPanelNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.ScriptId, in value.JumpId, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideChapterUnlockPanelNode? value)
		{
			int num = 26;
			int jumpId = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			int scriptId = default;
			int num4 = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					value._UID = uID;
					goto IL_0206;
				case 30:
					value.JumpId = jumpId;
					goto IL_02fb;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 63;
						break;
					}
					goto IL_07fd;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 58;
						break;
					}
					goto IL_07fd;
				case 17:
					value.ScriptId = scriptId;
					goto IL_0c94;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 11;
					goto IL_07fd;
				case 32:
					if (11 <= b2)
					{
						num = 8;
						break;
					}
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&jumpId)));
					if (b2 != 8)
					{
						num = 19;
						break;
					}
					goto IL_07fd;
				case 56:
					value.CheckpointStepId = checkpointStepId;
					goto IL_05d1;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 48;
						break;
					}
					goto IL_07fd;
				case 20:
					value.CheckpointStepId = checkpointStepId;
					goto IL_026e;
				case 80:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					scriptId = ExprUtility.Multiply((-1691519837), (0));
					jumpId = 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = 0;
					goto IL_0556;
				case 71:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, bool, int>(out *(int*)((UIntPtr)(&scriptId)), out *(int*)((UIntPtr)(&jumpId)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num4)));
					goto IL_07e5;
				case 11:
					value._tag = text2;
					goto IL_08bb;
				case 16:
					value._name = text;
					goto IL_0343;
				case 77:
					value.IsCheckpoint = isCheckpoint;
					goto IL_01fa;
				case 78:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					jumpId = value.JumpId;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&jumpId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0bf4;
				case 75:
					num = ((b2 <= b) ? 29 : 66);
					break;
				case 64:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 69;
						break;
					}
					goto IL_07fd;
				case 18:
					num3 = 11;
					goto IL_0de1;
				case 29:
					num = ((value == null) ? 80 : 12);
					break;
				case 45:
					value._grouptag = grouptag;
					goto IL_078d;
				case 23:
					if (9 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_026e;
				case 60:
					value._inputPortValues = inputPortValues;
					goto IL_0be8;
				case 31:
					value = new GuideChapterUnlockPanelNode();
					num = ((!MemoryPackSerializer.release) ? 55 : 47);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b2 != 10)
					{
						num = 5;
						break;
					}
					goto IL_07fd;
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 43;
						break;
					}
					goto IL_07d9;
				case 72:
					value.JumpId = jumpId;
					goto IL_0579;
				case 24:
					if (10 <= b2)
					{
						num = 76;
						break;
					}
					goto IL_0781;
				case 67:
					if (10 <= b2)
					{
						num = 77;
						break;
					}
					goto IL_01fa;
				case 36:
					if (8 <= b2)
					{
						num = 72;
						break;
					}
					goto IL_0579;
				case 81:
					value._grouptag = grouptag;
					goto IL_0601;
				case 3:
					num = ((value == null) ? 71 : 78);
					break;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 9;
						break;
					}
					goto IL_07fd;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b2 != 7)
					{
						num = 57;
						break;
					}
					goto IL_07fd;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b2 != 9)
					{
						num = 34;
						break;
					}
					goto IL_07fd;
				case 50:
					if (2 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_0343;
				case 0:
					if (11 <= b2)
					{
						num = 73;
						break;
					}
					return;
				case 76:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0781;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 33;
						break;
					}
					goto IL_07fd;
				case 70:
					value._ID = iD;
					goto IL_060d;
				case 39:
					value.ScriptId = scriptId;
					goto IL_01ab;
				case 10:
					if (4 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_08bb;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 79;
						break;
					}
					goto IL_07fd;
				case 42:
					value = null;
					return;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&jumpId)));
					if (b2 != 8)
					{
						num = 44;
						break;
					}
					goto IL_07fd;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 14;
						break;
					}
					goto IL_07fd;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					jumpId = value.JumpId;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num4 = value.nodeIndex;
					goto IL_0556;
				case 8:
					value.nodeIndex = num4;
					return;
				case 61:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ScriptId = scriptId;
					value.JumpId = jumpId;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num4;
					return;
				case 43:
					value._UID = uID;
					goto IL_07d9;
				case 28:
					if (5 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_02ef;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b2 != 7)
					{
						num = 51;
						break;
					}
					goto IL_07fd;
				case 74:
					if (4 <= b2)
					{
						num = 65;
						break;
					}
					goto IL_0631;
				case 79:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 21;
						break;
					}
					goto IL_07fd;
				case 52:
					if (8 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_02fb;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 46;
						break;
					}
					goto IL_07fd;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 37;
						break;
					}
					goto IL_07fd;
				case 62:
					if (5 <= b2)
					{
						num = 70;
						break;
					}
					goto IL_060d;
				case 22:
					if (6 <= b2)
					{
						num = 60;
						break;
					}
					goto IL_0be8;
				case 65:
					value._tag = text2;
					goto IL_0631;
				case 66:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideChapterUnlockPanelNode)), ((b)), ((b2)));
					return;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0c58;
				case 35:
					if (value == null)
					{
						goto IL_07e5;
					}
					goto IL_0bf4;
				case 27:
					value._ID = iD;
					goto IL_02ef;
				case 55:
					if ((1) <= b2)
					{
						num = 2;
						break;
					}
					goto IL_0206;
				case 59:
					value._name = text;
					goto IL_073a;
				case 68:
					if (7 <= b2)
					{
						num = 39;
						break;
					}
					goto IL_01ab;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b2 != 11)
					{
					}
					goto IL_07fd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 18);
					}
					else
					{
						num = 42;
					}
					break;
				case 6:
					if (6 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_0c58;
				case 49:
					if (7 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_0c94;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b2 != 9)
					{
						num = 40;
						break;
					}
					goto IL_07fd;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b2 != 10)
					{
						num = 7;
						break;
					}
					goto IL_07fd;
				case 54:
					if (2 <= b2)
					{
						num = 59;
						break;
					}
					goto IL_073a;
				case 41:
					if (3 <= b2)
					{
						num = 81;
						break;
					}
					goto IL_0601;
				case 73:
					value.nodeIndex = num4;
					return;
				case 25:
					if (9 <= b2)
					{
						num = 56;
						break;
					}
					goto IL_05d1;
				case 38:
					if (3 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_078d;
				case 15:
					num3 = 11;
					goto IL_0de1;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 64;
						break;
					}
					goto IL_07fd;
				case 13:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 75 : 3);
						break;
					}
					IL_07d9:
					num = 50;
					break;
					IL_05d1:
					num = 24;
					break;
					IL_0be8:
					num = 49;
					break;
					IL_078d:
					num = 74;
					break;
					IL_02fb:
					num = 25;
					break;
					IL_073a:
					num = 38;
					break;
					IL_0de1:
					num2 = num3;
					num = 13;
					break;
					IL_0c58:
					num = 68;
					break;
					IL_0c94:
					num = 52;
					break;
					IL_0bf4:
					num = 61;
					break;
					IL_0631:
					num = 62;
					break;
					IL_01fa:
					num = 32;
					break;
					IL_02ef:
					num = 6;
					break;
					IL_0343:
					num = 41;
					break;
					IL_08bb:
					num = 28;
					break;
					IL_01ab:
					num = 36;
					break;
					IL_060d:
					num = 22;
					break;
					IL_07e5:
					num = 31;
					break;
					IL_0556:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 1);
						break;
					}
					goto IL_07fd;
					IL_0206:
					num = 54;
					break;
					IL_0601:
					num = 10;
					break;
					IL_026e:
					num = 67;
					break;
					IL_07fd:
					num = 35;
					break;
					IL_0781:
					num = 0;
					break;
					IL_0579:
					num = 23;
					break;
				}
			}
		}
	}
}
