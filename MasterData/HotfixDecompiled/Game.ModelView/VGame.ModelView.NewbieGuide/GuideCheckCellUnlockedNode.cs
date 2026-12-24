namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("芯盒-单多格子是否完成解锁", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideCheckCellUnlockedNode : GuideFlowNodeBase, IMemoryPackable<GuideCheckCellUnlockedNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCheckCellUnlockedNodeFormatter : MemoryPackFormatter<GuideCheckCellUnlockedNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCheckCellUnlockedNode value)
			{
				GuideCheckCellUnlockedNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCheckCellUnlockedNode value)
			{
				GuideCheckCellUnlockedNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("格子坐标", 0)]
		[fsSerializeAs("Cells")]
		[MemoryPackOrder(1)]
		public string Cells;

		[Game.Base.UniScript.CanvasCore.Design.Name("事件名称", 0)]
		[fsSerializeAs("WaitEvent")]
		[MemoryPackOrder(2)]
		public string WaitEvent;

		static GuideCheckCellUnlockedNode()
		{
			GuideCheckCellUnlockedNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1211_default;
			__obf_state_1211_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1211_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCheckCellUnlockedNode>)(new GuideCheckCellUnlockedNodeFormatter()));
				goto IL_006e;
			__obf_state_1211_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCheckCellUnlockedNode[]>())
				{
					goto __obf_state_1211_1;
				}
				goto IL_002e;
			__obf_state_1211_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCheckCellUnlockedNode[]>)(new ArrayFormatter<GuideCheckCellUnlockedNode>()));
				goto IL_002e;
			__obf_state_1211_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1211_2;
				}
				return;
			__obf_state_1211_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideCheckCellUnlockedNode>())
					{
						goto __obf_state_1211_4;
					}
					goto IL_006e;
				}
			IL_006e:
				goto __obf_state_1211_0;
			IL_002e:
				goto __obf_state_1211_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCheckCellUnlockedNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.Cells);
			writer.WriteString(value.WaitEvent);
			writer.WriteUnmanaged(in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCheckCellUnlockedNode? value)
		{
			int num = 35;
			byte b = default;
			bool isCheckpoint = default;
			int iD = default;
			byte b2 = default;
			int checkpointStepId = default;
			int num4 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string cells = default;
			string waitEvent = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 78:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_08ec;
				case 9:
					value._grouptag = grouptag;
					goto IL_0d76;
				case 3:
					if (9 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0cea;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0c9f;
				case 17:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0d82;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 10)
					{
						num = 42;
						break;
					}
					goto IL_0c9f;
				case 69:
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 75;
						break;
					}
					goto IL_0c9f;
				case 19:
					value.Cells = cells;
					goto IL_0582;
				case 72:
					value._tag = text2;
					goto IL_0b49;
				case 21:
					if (6 <= b)
					{
						num = 64;
						break;
					}
					goto IL_07b9;
				case 5:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0193;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0c9f;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCheckCellUnlockedNode)), ((b2)), ((b)));
					return;
				case 44:
					value._ID = iD;
					goto IL_0627;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0c9f;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 53;
						break;
					}
					goto IL_0c9f;
				case 45:
					value._tag = text2;
					goto IL_08ec;
				case 58:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_061b;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 68;
						break;
					}
					goto IL_0c9f;
				case 51:
					b2 = (byte)num4;
					num = ((b == b2) ? 32 : 60);
					break;
				case 61:
					num3 = 11;
					goto IL_0df8;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 69;
						break;
					}
					goto IL_0c9f;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_0c9f;
				case 26:
					if (11 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 11:
					value._ID = iD;
					goto IL_0a2e;
				case 68:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 63;
						break;
					}
					goto IL_0c9f;
				case 76:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cells = value.Cells;
					waitEvent = value.WaitEvent;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_0633;
				case 12:
					value._name = text;
					goto IL_023a;
				case 2:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0193;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 61 : 46);
					}
					else
					{
						num = 22;
					}
					break;
				case 81:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0d76;
				case 8:
					num = ((value == null) ? 18 : 76);
					break;
				case 64:
					value._inputPortValues = inputPortValues;
					goto IL_07b9;
				case 16:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0627;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0c9f;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_0c9f;
				case 59:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_04ae;
				case 79:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 66;
						break;
					}
					goto IL_0c9f;
				case 28:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0a2e;
				case 34:
					value._grouptag = grouptag;
					goto IL_0b61;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
					}
					goto IL_0c9f;
				case 1:
					value.Cells = cells;
					goto IL_04ae;
				case 24:
					if (4 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0b49;
				case 77:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Cells = cells;
					value.WaitEvent = waitEvent;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 48:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0ada;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 11;
					goto IL_0c9f;
				case 30:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_04ba;
				case 39:
					value._UID = uID;
					goto IL_04ba;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0c9f;
				case 80:
					if (8 <= b)
					{
						num = 56;
						break;
					}
					goto IL_019f;
				case 20:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_03a6;
				case 75:
					waitEvent = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_0c9f;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 10)
					{
						num = 6;
						break;
					}
					goto IL_0c9f;
				case 63:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 70;
						break;
					}
					goto IL_0c9f;
				case 57:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0b61;
				case 62:
					waitEvent = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 38;
						break;
					}
					goto IL_0c9f;
				case 52:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0cea;
				case 32:
					num = ((value == null) ? 0 : 43);
					break;
				case 56:
					value.WaitEvent = waitEvent;
					goto IL_019f;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cells = value.Cells;
					waitEvent = value.WaitEvent;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					waitEvent = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02a7;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 74;
						break;
					}
					goto IL_0c9f;
				case 36:
					if (11 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 47:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0582;
				case 13:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_023a;
				case 29:
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 62;
						break;
					}
					goto IL_0c9f;
				case 46:
					num3 = 11;
					goto IL_0df8;
				case 40:
					value._UID = uID;
					goto IL_061b;
				case 27:
					value.nodeIndex = num2;
					return;
				case 41:
					value.WaitEvent = waitEvent;
					goto IL_03a6;
				case 22:
					value = null;
					return;
				case 67:
					if (9 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0ada;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					waitEvent = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0775;
				case 15:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07f4;
				case 60:
					num = ((b <= b2) ? 8 : 37);
					break;
				case 54:
					value.nodeIndex = num2;
					return;
				case 4:
					value._name = text;
					goto IL_07f4;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_0d82;
				case 18:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cells = null;
					waitEvent = null;
					checkpointStepId = ExprUtility.Multiply((-1691519837), (0));
					isCheckpoint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0633;
				case 25:
					value = new GuideCheckCellUnlockedNode();
					num = (MemoryPackSerializer.release ? 30 : 58);
					break;
				case 31:
					if (10 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0c43;
				case 73:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0c43;
				case 49:
					{
						if (value != null)
						{
							goto IL_02a7;
						}
						goto IL_0775;
					}
					IL_0c43:
					num = 26;
					break;
					IL_0582:
					num = 20;
					break;
					IL_0a2e:
					num = 17;
					break;
					IL_07f4:
					num = 57;
					break;
					IL_0775:
					num = 25;
					break;
					IL_0cea:
					num = 5;
					break;
					IL_02a7:
					num = 77;
					break;
					IL_0df8:
					num4 = num3;
					num = 51;
					break;
					IL_0d76:
					num = 24;
					break;
					IL_0d82:
					num = 47;
					break;
					IL_03a6:
					num = 67;
					break;
					IL_061b:
					num = 13;
					break;
					IL_019f:
					num = 3;
					break;
					IL_04ba:
					num = 15;
					break;
					IL_0ada:
					num = 31;
					break;
					IL_0b61:
					num = 78;
					break;
					IL_04ae:
					num = 80;
					break;
					IL_0627:
					num = 21;
					break;
					IL_0c9f:
					num = 49;
					break;
					IL_0193:
					num = 36;
					break;
					IL_08ec:
					num = 28;
					break;
					IL_07b9:
					num = 59;
					break;
					IL_023a:
					num = 81;
					break;
					IL_0633:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 79 : 55);
						break;
					}
					goto IL_0c9f;
					IL_0b49:
					num = 16;
					break;
				}
			}
		}
	}
}
