namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播剧情", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("8AB4F8", "eed9a7")]
	public class GuideStoryPlayNode : GuideFlowNodeBase, IMemoryPackable<GuideStoryPlayNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideStoryPlayNodeFormatter : MemoryPackFormatter<GuideStoryPlayNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideStoryPlayNode value)
			{
				GuideStoryPlayNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideStoryPlayNode value)
			{
				GuideStoryPlayNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("剧情组LogicID", 0)]
		[fsSerializeAs("LogicID")]
		[MemoryPackOrder(1)]
		public int LogicID;

		[Game.Base.UniScript.CanvasCore.Design.Name("等待播完再推进", 0)]
		[fsSerializeAs("WaitStoryFinish")]
		[MemoryPackOrder(2)]
		public bool WaitStoryFinish = (byte)(1) != 0;

		[NonSerialized]
		public Flow cachedFlow;

		static GuideStoryPlayNode()
		{
			GuideStoryPlayNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1233_default;
			__obf_state_1233_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideStoryPlayNode[]>())
				{
					goto __obf_state_1233_3;
				}
				goto IL_0081;
			__obf_state_1233_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1233_0;
				}
				return;
			__obf_state_1233_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideStoryPlayNode>)(new GuideStoryPlayNodeFormatter()));
				goto IL_006b;
			__obf_state_1233_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideStoryPlayNode>())
				{
					goto __obf_state_1233_2;
				}
				goto IL_006b;
			__obf_state_1233_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1233_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideStoryPlayNode[]>)(new ArrayFormatter<GuideStoryPlayNode>()));
					goto IL_0081;
				}
			IL_006b:
				goto __obf_state_1233_4;
			IL_0081:
				goto __obf_state_1233_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideStoryPlayNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.LogicID, in value.WaitStoryFinish, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideStoryPlayNode? value)
		{
			int num = 57;
			byte b = default;
			int num2 = default;
			int logicID = default;
			bool isCheckpoint = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool waitStoryFinish = default;
			int checkpointStepId = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 14:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0824;
				case 36:
					if (6 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0509;
				case 23:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0bd8;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_049b;
				case 41:
					if (11 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 49:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0bcc;
				case 35:
					if (10 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0c73;
				case 62:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0acd;
				case 60:
					value._grouptag = grouptag;
					goto IL_091d;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 11;
					goto IL_049b;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&logicID)));
					if (b != 7)
					{
						num = 47;
						break;
					}
					goto IL_049b;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 28;
						break;
					}
					goto IL_049b;
				case 42:
					num = ((value != null) ? 17 : 2);
					break;
				case 67:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 72;
						break;
					}
					goto IL_049b;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 81;
						break;
					}
					goto IL_01ff;
				case 56:
					if (8 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0b23;
				case 72:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_049b;
				case 12:
					num3 = 11;
					goto IL_0dea;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 10)
					{
						num = 32;
						break;
					}
					goto IL_049b;
				case 61:
					if (10 <= b)
					{
						num = 53;
						break;
					}
					goto IL_03ad;
				case 52:
					value._name = text;
					goto IL_0c5b;
				case 77:
					value._tag = text2;
					goto IL_0197;
				case 76:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.LogicID = logicID;
					value.WaitStoryFinish = waitStoryFinish;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 63:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideStoryPlayNode)), ((b2)), ((b)));
					return;
				case 54:
					value.CheckpointStepId = checkpointStepId;
					goto IL_08a7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 75 : 12);
					}
					else
					{
						num = 4;
					}
					break;
				case 64:
					value._name = text;
					goto IL_0dc8;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					logicID = value.LogicID;
					waitStoryFinish = value.WaitStoryFinish;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_08b3;
				case 78:
					if (9 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0420;
				case 58:
					value._tag = text2;
					goto IL_0d3f;
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					logicID = 0;
					waitStoryFinish = (byte)(0) != 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = 0;
					goto IL_08b3;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_049b;
				case 31:
					value.LogicID = logicID;
					goto IL_0bd8;
				case 65:
					value.LogicID = logicID;
					goto IL_0732;
				case 75:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0dea;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, int>(out *(int*)((UIntPtr)(&logicID)), out *(bool*)((UIntPtr)(&waitStoryFinish)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0290;
				case 73:
					value.WaitStoryFinish = waitStoryFinish;
					goto IL_0b23;
				case 59:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0d6d;
				case 50:
					if (11 <= b)
					{
						num = 74;
						break;
					}
					return;
				case 4:
					value = null;
					return;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_049b;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 66;
						break;
					}
					goto IL_049b;
				case 15:
					num = ((b <= b2) ? 42 : 63);
					break;
				case 34:
					value._ID = iD;
					goto IL_0bcc;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&logicID)));
					if (b != 7)
					{
						num = 13;
						break;
					}
					goto IL_049b;
				case 39:
					value.WaitStoryFinish = waitStoryFinish;
					goto IL_0824;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
					}
					goto IL_049b;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_049b;
				case 79:
					value._inputPortValues = inputPortValues;
					goto IL_0509;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&waitStoryFinish)));
					if (b != 8)
					{
						num = 29;
						break;
					}
					goto IL_049b;
				case 22:
					b2 = (byte)num4;
					num = ((b == b2) ? 11 : 15);
					break;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_049b;
				case 53:
					value.IsCheckpoint = isCheckpoint;
					goto IL_03ad;
				case 18:
					if (2 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0dc8;
				case 45:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0d27;
				case 81:
					value._UID = uID;
					goto IL_01ff;
				case 30:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0c73;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 80;
						break;
					}
					goto IL_049b;
				case 27:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0420;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 69;
						break;
					}
					goto IL_049b;
				case 70:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					logicID = value.LogicID;
					waitStoryFinish = value.WaitStoryFinish;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&logicID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&waitStoryFinish)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05b0;
				case 24:
					if (3 <= b)
					{
						num = 60;
						break;
					}
					goto IL_091d;
				case 46:
					if (4 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0197;
				case 7:
					value._UID = uID;
					goto IL_0cf3;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0d6d;
				case 68:
					value._ID = iD;
					goto IL_0d27;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_049b;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 43;
						break;
					}
					goto IL_049b;
				case 0:
					if (7 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0732;
				case 10:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0c5b;
				case 1:
					value._grouptag = grouptag;
					goto IL_0acd;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0cf3;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 71;
						break;
					}
					goto IL_049b;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&waitStoryFinish)));
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_049b;
				case 16:
					if (value == null)
					{
						goto IL_0290;
					}
					goto IL_05b0;
				case 33:
					if (9 <= b)
					{
						num = 54;
						break;
					}
					goto IL_08a7;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 67;
						break;
					}
					goto IL_049b;
				case 51:
					value.nodeIndex = num2;
					return;
				case 74:
					value.nodeIndex = num2;
					return;
				case 21:
					value = new GuideStoryPlayNode();
					num = ((!MemoryPackSerializer.release) ? 5 : 26);
					break;
				case 11:
					num = ((value == null) ? 9 : 70);
					break;
				case 8:
					{
						if (4 <= b)
						{
							num = 58;
							break;
						}
						goto IL_0d3f;
					}
					IL_0bd8:
					num = 14;
					break;
					IL_08a7:
					num = 35;
					break;
					IL_0197:
					num = 45;
					break;
					IL_0c5b:
					num = 62;
					break;
					IL_0c73:
					num = 41;
					break;
					IL_03ad:
					num = 50;
					break;
					IL_0cf3:
					num = 18;
					break;
					IL_0dea:
					num4 = num3;
					num = 22;
					break;
					IL_05b0:
					num = 76;
					break;
					IL_0d27:
					num = 59;
					break;
					IL_0bcc:
					num = 36;
					break;
					IL_0b23:
					num = 78;
					break;
					IL_01ff:
					num = 10;
					break;
					IL_0824:
					num = 33;
					break;
					IL_0509:
					num = 0;
					break;
					IL_049b:
					num = 16;
					break;
					IL_0d6d:
					num = 23;
					break;
					IL_0290:
					num = 21;
					break;
					IL_0732:
					num = 56;
					break;
					IL_0d3f:
					num = 49;
					break;
					IL_0420:
					num = 61;
					break;
					IL_08b3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 40 : 48);
						break;
					}
					goto IL_049b;
					IL_091d:
					num = 8;
					break;
					IL_0dc8:
					num = 24;
					break;
					IL_0acd:
					num = 46;
					break;
				}
			}
		}
	}
}
