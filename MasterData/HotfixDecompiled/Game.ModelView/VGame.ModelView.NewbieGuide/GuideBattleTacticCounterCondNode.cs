namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("我方策略是否克制对方", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("战术调整期间，判断下一回合实际排上场的我方策略是否克制对方。没有有效战斗或策略数据时走 false。", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideBattleTacticCounterCondNode : GuideFlowNodeBase, IMemoryPackable<GuideBattleTacticCounterCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideBattleTacticCounterCondNodeFormatter : MemoryPackFormatter<GuideBattleTacticCounterCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideBattleTacticCounterCondNode value)
			{
				GuideBattleTacticCounterCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideBattleTacticCounterCondNode value)
			{
				GuideBattleTacticCounterCondNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideBattleTacticCounterCondNode()
		{
			GuideBattleTacticCounterCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1209_default;
			__obf_state_1209_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideBattleTacticCounterCondNode[]>())
				{
					goto __obf_state_1209_4;
				}
				goto IL_0044;
			__obf_state_1209_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1209_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideBattleTacticCounterCondNode>())
				{
					goto __obf_state_1209_2;
				}
				goto IL_0054;
			__obf_state_1209_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideBattleTacticCounterCondNode[]>)(new ArrayFormatter<GuideBattleTacticCounterCondNode>()));
				goto IL_0044;
			__obf_state_1209_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1209_5;
				}
				return;
			__obf_state_1209_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideBattleTacticCounterCondNode>)(new GuideBattleTacticCounterCondNodeFormatter()));
					goto IL_0054;
				}
			IL_0044:
				goto __obf_state_1209_0;
			IL_0054:
				goto __obf_state_1209_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideBattleTacticCounterCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideBattleTacticCounterCondNode? value)
		{
			int num = 20;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int iD = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					num = ((value != null) ? 26 : 4);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 56;
						break;
					}
					goto IL_0490;
				case 52:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_070f;
				case 25:
					value._grouptag = grouptag;
					goto IL_06da;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 60;
						break;
					}
					goto IL_0490;
				case 27:
					value.nodeIndex = num2;
					return;
				case 5:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					checkpointStepId = ExprUtility.Multiply((-1691519837), (0));
					isCheckpoint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0b6f;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0490;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0490;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09ab;
				case 44:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01ff;
				case 67:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0993;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideBattleTacticCounterCondNode)), ((b2)), ((b)));
					return;
				case 21:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_017e;
				case 57:
					value._tag = text2;
					goto IL_0357;
				case 41:
					value._ID = iD;
					goto IL_017e;
				case 42:
					value = new GuideBattleTacticCounterCondNode();
					num = (MemoryPackSerializer.release ? 6 : 54);
					break;
				case 65:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_0490;
				case 49:
					value = null;
					return;
				case 53:
					value._UID = uID;
					goto IL_01b5;
				case 0:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_06ce;
				case 58:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_0490;
				case 19:
					if (value != null)
					{
						goto IL_01e7;
					}
					goto IL_09ab;
				case 7:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_029d;
				case 26:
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
					goto IL_01e7;
				case 9:
					num = ((value == null) ? 5 : 64);
					break;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0490;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0490;
				case 33:
					value._tag = text2;
					goto IL_01ff;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 51;
						break;
					}
					goto IL_0490;
				case 55:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_077d;
				case 59:
					value._name = text;
					goto IL_029d;
				case 60:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 58;
						break;
					}
					goto IL_0490;
				case 29:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_099f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_0490;
				case 36:
					value._name = text;
					goto IL_0993;
				case 63:
					value._inputPortValues = inputPortValues;
					goto IL_070f;
				case 37:
					value.nodeIndex = num2;
					return;
				case 18:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_08f2;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_0490;
				case 1:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 14);
					break;
				case 3:
					value._ID = iD;
					goto IL_03fd;
				case 10:
					value._grouptag = grouptag;
					goto IL_06ce;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_0490;
				case 61:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					goto IL_01c1;
				case 62:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0740;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_077d;
				case 54:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_01b5;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_0490;
				case 8:
					value.IsCheckpoint = isCheckpoint;
					goto IL_08f2;
				case 28:
					if (9 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0490;
				case 50:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03fd;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_0357;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_0490;
				case 23:
					value.CheckpointStepId = checkpointStepId;
					goto IL_01c1;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 65;
						break;
					}
					goto IL_0490;
				case 14:
					num = ((b <= b2) ? 9 : 11);
					break;
				case 43:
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
				case 24:
					value._UID = uID;
					goto IL_068a;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_068a;
				case 35:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_06da;
				case 15:
					value.CheckpointStepId = checkpointStepId;
					goto IL_099f;
				case 45:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0740;
				case 34:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 49;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 1;
					break;
				case 64:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_0b6f;
				case 56:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
						if (b != 7)
						{
							num = 13;
							break;
						}
						goto IL_0490;
					}
					IL_029d:
					num = 35;
					break;
					IL_01e7:
					num = 43;
					break;
					IL_070f:
					num = 61;
					break;
					IL_06ce:
					num = 46;
					break;
					IL_068a:
					num = 7;
					break;
					IL_01b5:
					num = 67;
					break;
					IL_0357:
					num = 21;
					break;
					IL_0740:
					num = 34;
					break;
					IL_01c1:
					num = 18;
					break;
					IL_017e:
					num = 55;
					break;
					IL_03fd:
					num = 52;
					break;
					IL_06da:
					num = 44;
					break;
					IL_0993:
					num = 0;
					break;
					IL_08f2:
					num = 28;
					break;
					IL_099f:
					num = 62;
					break;
					IL_01ff:
					num = 50;
					break;
					IL_077d:
					num = 29;
					break;
					IL_09ab:
					num = 42;
					break;
					IL_0b6f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 39);
						break;
					}
					goto IL_0490;
					IL_0490:
					num = 19;
					break;
				}
			}
		}
	}
}
