namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("流程图结束", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("FF5C5C", "eed9a7")]
	public class GuideFlowEndNode : GuideFlowNodeBase, IMemoryPackable<GuideFlowEndNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideFlowEndNodeFormatter : MemoryPackFormatter<GuideFlowEndNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFlowEndNode value)
			{
				GuideFlowEndNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideFlowEndNode value)
			{
				GuideFlowEndNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideFlowEndNode()
		{
			GuideFlowEndNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1224_default;
			__obf_state_1224_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFlowEndNode[]>())
				{
					goto __obf_state_1224_1;
				}
				goto IL_0026;
			__obf_state_1224_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1224_0;
				}
				return;
			__obf_state_1224_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1224_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFlowEndNode>)(new GuideFlowEndNodeFormatter()));
				goto IL_0052;
			__obf_state_1224_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFlowEndNode[]>)(new ArrayFormatter<GuideFlowEndNode>()));
				goto IL_0026;
			__obf_state_1224_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideFlowEndNode>())
					{
						goto __obf_state_1224_3;
					}
					goto IL_0052;
				}
			IL_0052:
				goto __obf_state_1224_2;
			IL_0026:
				goto __obf_state_1224_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFlowEndNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideFlowEndNode? value)
		{
			int num = 31;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 64;
						break;
					}
					goto IL_06ff;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0373;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_02db;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0488;
				case 44:
					if (value != null)
					{
						goto IL_0250;
					}
					goto IL_0488;
				case 24:
					value.CheckpointStepId = checkpointStepId;
					goto IL_017b;
				case 1:
					value._ID = iD;
					goto IL_0b32;
				case 57:
					value.nodeIndex = num2;
					return;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_06ff;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_06ff;
				case 23:
					value._name = text;
					goto IL_09e8;
				case 13:
					if (9 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 65:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 27:
					value._grouptag = grouptag;
					goto IL_0410;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = 0;
					goto IL_066a;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_06ff;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_06ff;
				case 39:
					value._tag = text2;
					goto IL_02db;
				case 64:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_06ff;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 33;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 8;
					break;
				case 38:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0b16;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_06ff;
				case 51:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0373;
				case 50:
					num = ((value != null) ? 35 : 10);
					break;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0250;
				case 15:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_02f4;
				case 40:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0161;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 67;
						break;
					}
					goto IL_06ff;
				case 11:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_017b;
				case 54:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0161;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_06ff;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_06ff;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_06ff;
				case 61:
					if (3 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0336;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 59:
					value._grouptag = grouptag;
					goto IL_0336;
				case 17:
					num = ((b > b2) ? 4 : 50);
					break;
				case 47:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0213;
				case 12:
					value._ID = iD;
					goto IL_04b6;
				case 7:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0b32;
				case 22:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0985;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_06ff;
				case 58:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_06ff;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_06ff;
				case 16:
					value.nodeIndex = num2;
					return;
				case 34:
					value.IsCheckpoint = isCheckpoint;
					goto IL_014b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_06ff;
				case 46:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_014b;
				case 25:
					value._tag = text2;
					goto IL_0985;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 30;
						break;
					}
					goto IL_06ff;
				case 42:
					value._UID = uID;
					goto IL_0213;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideFlowEndNode)), ((b2)), ((b)));
					return;
				case 9:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_09e8;
				case 66:
					value = new GuideFlowEndNode();
					num = (MemoryPackSerializer.release ? 38 : 47);
					break;
				case 60:
					if (8 <= b)
					{
						num = 43;
						break;
					}
					goto IL_09aa;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_02f4;
				case 63:
					value._name = text;
					goto IL_05ed;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 5);
					break;
				case 5:
					num = ((value != null) ? 37 : 55);
					break;
				case 56:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_04b6;
				case 21:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0410;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 58;
						break;
					}
					goto IL_06ff;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 52;
						break;
					}
					goto IL_06ff;
				case 36:
					if (2 <= b)
					{
						num = 63;
						break;
					}
					goto IL_05ed;
				case 43:
					value.IsCheckpoint = isCheckpoint;
					goto IL_09aa;
				case 29:
					value._UID = uID;
					goto IL_0b16;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_066a;
				case 33:
					{
						value = null;
						return;
					}
					IL_0b16:
					num = 9;
					break;
					IL_05ed:
					num = 21;
					break;
					IL_017b:
					num = 60;
					break;
					IL_09aa:
					num = 13;
					break;
					IL_0b32:
					num = 15;
					break;
					IL_0250:
					num = 14;
					break;
					IL_014b:
					num = 65;
					break;
					IL_0985:
					num = 56;
					break;
					IL_066a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 26);
						break;
					}
					goto IL_06ff;
					IL_04b6:
					num = 51;
					break;
					IL_0488:
					num = 66;
					break;
					IL_0213:
					num = 36;
					break;
					IL_06ff:
					num = 44;
					break;
					IL_0336:
					num = 0;
					break;
					IL_0410:
					num = 22;
					break;
					IL_02db:
					num = 7;
					break;
					IL_0161:
					num = 46;
					break;
					IL_09e8:
					num = 61;
					break;
					IL_02f4:
					num = 40;
					break;
					IL_0373:
					num = 11;
					break;
				}
			}
		}
	}
}
