namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("事件分发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("5B8DEF", "eed9a7")]
	public class GuideEventSwitchNode : GuideFlowNodeBase, IMemoryPackable<GuideEventSwitchNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideEventSwitchNodeFormatter : MemoryPackFormatter<GuideEventSwitchNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideEventSwitchNode value)
			{
				GuideEventSwitchNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideEventSwitchNode value)
			{
				GuideEventSwitchNode.Deserialize(ref reader, ref value);
			}
		}

		public const int MaxCaseCount = 8;

		[Game.Base.UniScript.CanvasCore.Design.Name("分支事件Key", 0)]
		[fsSerializeAs("CaseEventKeys")]
		[MemoryPackOrder(1)]
		public List<string> CaseEventKeys = new List<string>();

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public List<FlowOutput> caseOutputs = new List<FlowOutput>();

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public Flow cachedFlow;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public bool IsWaiting;

		static GuideEventSwitchNode()
		{
			GuideEventSwitchNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1221_default;
			__obf_state_1221_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_1221_6:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideEventSwitchNode[]>())
				{
					goto __obf_state_1221_1;
				}
				goto IL_00bf;
			__obf_state_1221_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideEventSwitchNode>)(new GuideEventSwitchNodeFormatter()));
				goto IL_00a6;
			__obf_state_1221_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0039;
			__obf_state_1221_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideEventSwitchNode[]>)(new ArrayFormatter<GuideEventSwitchNode>()));
				goto IL_00bf;
			__obf_state_1221_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_1221_3;
				}
				return;
			__obf_state_1221_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1221_4;
				}
				goto IL_0039;
			__obf_state_1221_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideEventSwitchNode>())
					{
						goto __obf_state_1221_5;
					}
					goto IL_00a6;
				}
			IL_00bf:
				goto __obf_state_1221_0;
			IL_0039:
				goto __obf_state_1221_2;
			IL_00a6:
				goto __obf_state_1221_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideEventSwitchNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.CaseEventKeys);
			writer.WriteUnmanaged(in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideEventSwitchNode? value)
		{
			int num = 28;
			bool isCheckpoint = default;
			byte b = default;
			int checkpointStepId = default;
			int num2 = default;
			List<string> caseEventKeys = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_0637;
				case 11:
					if (9 <= b)
					{
						num = 60;
						break;
					}
					goto IL_069d;
				case 69:
					value.CheckpointStepId = checkpointStepId;
					goto IL_05eb;
				case 27:
					value._grouptag = grouptag;
					goto IL_0333;
				case 16:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0585;
				case 4:
					if (10 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 70:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_08f3;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 74;
						break;
					}
					goto IL_0637;
				case 29:
					value._UID = uID;
					goto IL_0604;
				case 22:
					value.IsCheckpoint = isCheckpoint;
					goto IL_054b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 7);
					}
					else
					{
						num = 68;
					}
					break;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_0637;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
					}
					goto IL_0637;
				case 2:
					value._tag = text2;
					goto IL_0b01;
				case 13:
					if (8 <= b)
					{
						num = 69;
						break;
					}
					goto IL_05eb;
				case 40:
					value.CaseEventKeys = caseEventKeys;
					goto IL_0a3f;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideEventSwitchNode)), ((b2)), ((b)));
					return;
				case 52:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0210;
				case 14:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					caseEventKeys = null;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = 0;
					goto IL_05aa;
				case 24:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CaseEventKeys = caseEventKeys;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 50:
					value._grouptag = grouptag;
					goto IL_01ae;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 59;
						break;
					}
					goto IL_0637;
				case 20:
					if (9 <= b)
					{
						num = 22;
						break;
					}
					goto IL_054b;
				case 60:
					value.IsCheckpoint = isCheckpoint;
					goto IL_069d;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					caseEventKeys = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_02d8;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0637;
				case 54:
					value.nodeIndex = num2;
					return;
				case 51:
					num = ((b <= b2) ? 45 : 43);
					break;
				case 47:
					b2 = (byte)num4;
					num = ((b == b2) ? 31 : 51);
					break;
				case 33:
					value.nodeIndex = num2;
					return;
				case 23:
					value._name = text;
					goto IL_03ac;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_0637;
				case 68:
					value = null;
					return;
				case 10:
					value._UID = uID;
					goto IL_03c4;
				case 39:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_05db;
				case 53:
					value.CaseEventKeys = caseEventKeys;
					goto IL_02fe;
				case 49:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0604;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 64;
						break;
					}
					goto IL_0188;
				case 65:
					value._ID = iD;
					goto IL_08ff;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0210;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0637;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 73;
						break;
					}
					goto IL_0637;
				case 55:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a3f;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0637;
				case 61:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_01ae;
				case 64:
					value._tag = text2;
					goto IL_0188;
				case 45:
					num = ((value != null) ? 9 : 14);
					break;
				case 18:
					num3 = 10;
					goto IL_0cd5;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0637;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_0637;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&caseEventKeys)));
					if (b != 7)
					{
						num = 71;
						break;
					}
					goto IL_0637;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0b01;
				case 62:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_02fe;
				case 38:
					value._ID = iD;
					goto IL_08f3;
				case 7:
					num3 = 10;
					goto IL_0cd5;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_05db;
				case 66:
					value = new GuideEventSwitchNode();
					num = ((!MemoryPackSerializer.release) ? 49 : 30);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0637;
				case 56:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_08ff;
				case 72:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0585;
				case 67:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0637;
				case 35:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0333;
				case 31:
					num = ((value != null) ? 58 : 0);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&caseEventKeys)));
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_0637;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					caseEventKeys = value.CaseEventKeys;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_05aa;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_0637;
				case 30:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_03c4;
				case 34:
					value._name = text;
					goto IL_08e7;
				case 75:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_03ac;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0637;
				case 58:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					caseEventKeys = value.CaseEventKeys;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&caseEventKeys)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01ba;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_0637;
				case 8:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 54;
						break;
					}
					return;
				case 36:
					if (value != null)
					{
						goto IL_01ba;
					}
					goto IL_02d8;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0637;
				case 63:
					{
						if (2 <= b)
						{
							num = 34;
							break;
						}
						goto IL_08e7;
					}
					IL_02d8:
					num = 66;
					break;
					IL_01ba:
					num = 24;
					break;
					IL_08e7:
					num = 61;
					break;
					IL_069d:
					num = 8;
					break;
					IL_01ae:
					num = 21;
					break;
					IL_05aa:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 67 : 46);
						break;
					}
					goto IL_0637;
					IL_08f3:
					num = 39;
					break;
					IL_0210:
					num = 55;
					break;
					IL_0a3f:
					num = 13;
					break;
					IL_0585:
					num = 11;
					break;
					IL_0cd5:
					num4 = num3;
					num = 47;
					break;
					IL_0b01:
					num = 56;
					break;
					IL_0333:
					num = 48;
					break;
					IL_08ff:
					num = 52;
					break;
					IL_0188:
					num = 70;
					break;
					IL_05eb:
					num = 20;
					break;
					IL_02fe:
					num = 72;
					break;
					IL_05db:
					num = 62;
					break;
					IL_03c4:
					num = 63;
					break;
					IL_03ac:
					num = 35;
					break;
					IL_054b:
					num = 4;
					break;
					IL_0604:
					num = 75;
					break;
					IL_0637:
					num = 36;
					break;
				}
			}
		}
	}
}
