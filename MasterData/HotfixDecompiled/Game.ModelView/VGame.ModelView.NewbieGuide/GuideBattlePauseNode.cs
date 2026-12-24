namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("暂停战斗（图结束自动恢复）", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideBattlePauseNode : GuideFlowNodeBase, IMemoryPackable<GuideBattlePauseNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideBattlePauseNodeFormatter : MemoryPackFormatter<GuideBattlePauseNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideBattlePauseNode value)
			{
				GuideBattlePauseNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideBattlePauseNode value)
			{
				GuideBattlePauseNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public bool HasPausedBattle;

		static GuideBattlePauseNode()
		{
			GuideBattlePauseNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1208_default;
			__obf_state_1208_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1208_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideBattlePauseNode>)(new GuideBattlePauseNodeFormatter()));
				goto IL_0070;
			__obf_state_1208_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideBattlePauseNode[]>)(new ArrayFormatter<GuideBattlePauseNode>()));
				goto IL_004f;
			__obf_state_1208_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1208_1;
				}
				return;
			__obf_state_1208_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideBattlePauseNode>())
				{
					goto __obf_state_1208_2;
				}
				goto IL_0070;
			__obf_state_1208_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideBattlePauseNode[]>())
					{
						goto __obf_state_1208_5;
					}
					goto IL_004f;
				}
			IL_0070:
				goto __obf_state_1208_0;
			IL_004f:
				goto __obf_state_1208_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideBattlePauseNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideBattlePauseNode? value)
		{
			int num = 4;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					value._grouptag = grouptag;
					goto IL_0b01;
				case 5:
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
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0ae5;
				case 32:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0a66;
				case 65:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0412;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_0ae5;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_0ae5;
				case 56:
					value._tag = text2;
					goto IL_0b30;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 52;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 27;
					break;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0b30;
				case 28:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 8:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0b01;
				case 62:
					if (value != null)
					{
						goto IL_0123;
					}
					goto IL_0310;
				case 19:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0a66;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideBattlePauseNode)), ((b2)), ((b)));
					return;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0900;
				case 61:
					value = new GuideBattlePauseNode();
					num = (MemoryPackSerializer.release ? 11 : 63);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 34;
						break;
					}
					goto IL_0ae5;
				case 39:
					num = ((b <= b2) ? 29 : 48);
					break;
				case 46:
					value._ID = iD;
					goto IL_06f6;
				case 16:
					value._grouptag = grouptag;
					goto IL_0783;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0ae5;
				case 63:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_042b;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 47;
						break;
					}
					goto IL_0ae5;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0ae5;
				case 6:
					value._UID = uID;
					goto IL_042b;
				case 21:
					value._UID = uID;
					goto IL_021f;
				case 9:
					value._name = text;
					goto IL_0777;
				case 26:
					if (8 <= b)
					{
						num = 10;
						break;
					}
					goto IL_093c;
				case 2:
					if (9 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 24:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_054d;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0ae5;
				case 37:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_079b;
				case 11:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_021f;
				case 3:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0627;
				case 64:
					value.CheckpointStepId = checkpointStepId;
					goto IL_032c;
				case 36:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_02a5;
				case 66:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0627;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0310;
				case 57:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0783;
				case 42:
					value._ID = iD;
					goto IL_079b;
				case 10:
					value.IsCheckpoint = isCheckpoint;
					goto IL_093c;
				case 12:
					value.nodeIndex = num2;
					return;
				case 29:
					num = ((value == null) ? 54 : 40);
					break;
				case 25:
					value.nodeIndex = num2;
					return;
				case 43:
					num = ((value == null) ? 33 : 0);
					break;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_04f7;
				case 51:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0777;
				case 0:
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
					goto IL_0123;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0ae5;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 17;
						break;
					}
					goto IL_0ae5;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 67;
						break;
					}
					goto IL_0ae5;
				case 13:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_06f6;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_0412;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_054d;
				case 58:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0ae5;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0ae5;
				case 50:
					value._tag = text2;
					goto IL_0900;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04f7;
				case 52:
					value = null;
					return;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_0ae5;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0ae5;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_0ae5;
				case 27:
					b2 = (byte)num3;
					num = ((b != b2) ? 39 : 43);
					break;
				case 44:
					if (7 <= b)
					{
						num = 64;
						break;
					}
					goto IL_032c;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0ae5;
				case 23:
					value._name = text;
					goto IL_02a5;
				case 60:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 55;
							break;
						}
						goto IL_0ae5;
					}
					IL_0783:
					num = 59;
					break;
					IL_06f6:
					num = 24;
					break;
					IL_0b01:
					num = 31;
					break;
					IL_0a66:
					num = 26;
					break;
					IL_0b30:
					num = 13;
					break;
					IL_04f7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 30 : 20);
						break;
					}
					goto IL_0ae5;
					IL_0ae5:
					num = 62;
					break;
					IL_0900:
					num = 37;
					break;
					IL_0123:
					num = 5;
					break;
					IL_0310:
					num = 61;
					break;
					IL_02a5:
					num = 8;
					break;
					IL_032c:
					num = 66;
					break;
					IL_0627:
					num = 2;
					break;
					IL_079b:
					num = 65;
					break;
					IL_054d:
					num = 19;
					break;
					IL_093c:
					num = 28;
					break;
					IL_0777:
					num = 57;
					break;
					IL_021f:
					num = 51;
					break;
					IL_0412:
					num = 44;
					break;
					IL_042b:
					num = 36;
					break;
				}
			}
		}
	}
}
