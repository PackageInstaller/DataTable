namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("芯盒-控制角色卡能否拖拽和长按", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideCharacterCardDragNode : GuideFlowNodeBase, IMemoryPackable<GuideCharacterCardDragNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCharacterCardDragNodeFormatter : MemoryPackFormatter<GuideCharacterCardDragNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCharacterCardDragNode value)
			{
				GuideCharacterCardDragNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCharacterCardDragNode value)
			{
				GuideCharacterCardDragNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("允许拖拽和长按", 0)]
		[fsSerializeAs("CanDrag")]
		[MemoryPackOrder(1)]
		public bool CanDrag;

		static GuideCharacterCardDragNode()
		{
			GuideCharacterCardDragNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1210_default;
			__obf_state_1210_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1210_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCharacterCardDragNode>())
				{
					goto __obf_state_1210_3;
				}
				goto IL_0026;
			__obf_state_1210_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCharacterCardDragNode[]>())
				{
					goto __obf_state_1210_2;
				}
				goto IL_004d;
			__obf_state_1210_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCharacterCardDragNode[]>)(new ArrayFormatter<GuideCharacterCardDragNode>()));
				goto IL_004d;
			__obf_state_1210_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1210_0;
				}
				return;
			__obf_state_1210_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCharacterCardDragNode>)(new GuideCharacterCardDragNodeFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1210_1;
			IL_004d:
				goto __obf_state_1210_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCharacterCardDragNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CanDrag, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCharacterCardDragNode? value)
		{
			int num = 44;
			byte b = default;
			int iD = default;
			bool isCheckpoint = default;
			Dictionary<string, object> inputPortValues = default;
			bool canDrag = default;
			int checkpointStepId = default;
			int num3 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 36:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03c1;
				case 33:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0bf2;
				case 26:
					if (value == null)
					{
						goto IL_01de;
					}
					goto IL_0222;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_015b;
				case 12:
					value.IsCheckpoint = isCheckpoint;
					goto IL_09da;
				case 6:
					value = null;
					return;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_015b;
				case 40:
					value._ID = iD;
					goto IL_07ef;
				case 23:
					value.CanDrag = canDrag;
					goto IL_0705;
				case 46:
					num2 = 10;
					goto IL_0cb3;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&canDrag)));
					if (b != 7)
					{
						num = 69;
						break;
					}
					goto IL_015b;
				case 34:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_072a;
				case 14:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0311;
				case 31:
					value.IsCheckpoint = isCheckpoint;
					goto IL_057a;
				case 68:
					value._tag = text2;
					goto IL_014f;
				case 49:
					value.CheckpointStepId = checkpointStepId;
					goto IL_04ae;
				case 67:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CanDrag = canDrag;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num3;
					return;
				case 32:
					if (4 <= b)
					{
						num = 68;
						break;
					}
					goto IL_014f;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_015b;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_015b;
				case 60:
					if (7 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0851;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 10)
					{
					}
					goto IL_015b;
				case 74:
					num = ((value != null) ? 19 : 0);
					break;
				case 59:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCharacterCardDragNode)), ((b2)), ((b)));
					return;
				case 11:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_09da;
				case 24:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 51;
						break;
					}
					return;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_024b;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_0a0c;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_015b;
				case 19:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					canDrag = value.CanDrag;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num3 = value.nodeIndex;
					goto IL_07ab;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 39;
						break;
					}
					goto IL_015b;
				case 55:
					num = ((value != null) ? 63 : 25);
					break;
				case 42:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01ea;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, int>(out *(bool*)((UIntPtr)(&canDrag)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num3)));
					goto IL_01de;
				case 64:
					value.nodeIndex = num3;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 10 : 46);
					}
					else
					{
						num = 6;
					}
					break;
				case 37:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07ef;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 71;
						break;
					}
					goto IL_015b;
				case 70:
					value._name = text;
					goto IL_0c8b;
				case 0:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					canDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num3 = 0;
					goto IL_07ab;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 43;
						break;
					}
					goto IL_015b;
				case 27:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0705;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&canDrag)));
					if (b != 7)
					{
						num = 5;
						break;
					}
					goto IL_015b;
				case 51:
					value.nodeIndex = num3;
					return;
				case 4:
					value._UID = uID;
					goto IL_024b;
				case 56:
					num = ((b <= b2) ? 74 : 59);
					break;
				case 30:
					value._ID = iD;
					goto IL_03c1;
				case 29:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0845;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 10;
					goto IL_015b;
				case 53:
					b2 = (byte)num4;
					num = ((b == b2) ? 55 : 56);
					break;
				case 58:
					value.CanDrag = canDrag;
					goto IL_0851;
				case 47:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0a0c;
				case 28:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0805;
				case 41:
					value._grouptag = grouptag;
					goto IL_072a;
				case 16:
					value._tag = text2;
					goto IL_01ea;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_015b;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0311;
				case 45:
					value = new GuideCharacterCardDragNode();
					num = (MemoryPackSerializer.release ? 15 : 28);
					break;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_015b;
				case 75:
					value._name = text;
					goto IL_02bf;
				case 22:
					if (2 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0c8b;
				case 13:
					value._UID = uID;
					goto IL_0805;
				case 72:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					goto IL_04ae;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 52;
						break;
					}
					goto IL_015b;
				case 9:
					value._grouptag = grouptag;
					goto IL_0845;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 73;
						break;
					}
					goto IL_015b;
				case 73:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_015b;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_015b;
				case 54:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0bf2;
				case 63:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					canDrag = value.CanDrag;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&canDrag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0222;
				case 66:
					if (9 <= b)
					{
						num = 31;
						break;
					}
					goto IL_057a;
				case 57:
					if (2 <= b)
					{
						num = 75;
						break;
					}
					goto IL_02bf;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 61;
						break;
					}
					goto IL_015b;
				case 65:
					if (10 <= b)
					{
						num = 64;
						break;
					}
					return;
				case 10:
					num2 = 10;
					goto IL_0cb3;
				case 7:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 38;
							break;
						}
						goto IL_015b;
					}
					IL_09da:
					num = 24;
					break;
					IL_0851:
					num = 33;
					break;
					IL_02bf:
					num = 34;
					break;
					IL_015b:
					num = 26;
					break;
					IL_0805:
					num = 57;
					break;
					IL_0222:
					num = 67;
					break;
					IL_04ae:
					num = 66;
					break;
					IL_0845:
					num = 32;
					break;
					IL_014f:
					num = 36;
					break;
					IL_057a:
					num = 65;
					break;
					IL_0c8b:
					num = 29;
					break;
					IL_01de:
					num = 45;
					break;
					IL_0311:
					num = 60;
					break;
					IL_072a:
					num = 42;
					break;
					IL_03c1:
					num = 47;
					break;
					IL_01ea:
					num = 37;
					break;
					IL_0cb3:
					num4 = num2;
					num = 53;
					break;
					IL_07ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 20);
						break;
					}
					goto IL_015b;
					IL_0705:
					num = 72;
					break;
					IL_07ef:
					num = 14;
					break;
					IL_0a0c:
					num = 27;
					break;
					IL_0bf2:
					num = 11;
					break;
					IL_024b:
					num = 22;
					break;
				}
			}
		}
	}
}
