namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧情树结束节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("StoryTree")]
	[NodeGroup("StoryTree")]
	[Color("FFB6C1", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StoryTreeEndNode : TriggerNode, IStoryTreeNode, IMemoryPackable<StoryTreeEndNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StoryTreeEndNodeFormatter : MemoryPackFormatter<StoryTreeEndNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryTreeEndNode value)
			{
				StoryTreeEndNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryTreeEndNode value)
			{
				StoryTreeEndNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> success;

		protected override void RegisterPorts()
		{
			TraceRt.ViewEnter((103145167));
			ValueInput<bool> valueInput = ((FlowNode)(this)).AddValueInput<bool>((string)("Success"), (string)(""));
			TraceRt.ViewExit();
			int num = 1;
			TraceRt.ViewEnter((307525814));
			ValueInput<bool> valueInput2 = ((ValueInput<bool>)(valueInput)).SetDefaultAndSerializedValue((((byte)num)) != 0);
			TraceRt.ViewExit();
			success = valueInput2;
			FlowHandler flowHandler = OnFlowIn;
			TraceRt.ViewEnter((ExprUtility.Add((-304528306), (751717911))));
			FlowInput flowInput = ((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			input = flowInput;
		}

		private void OnFlowIn(Flow flow)
		{
		}

		static StoryTreeEndNode()
		{
			StoryTreeEndNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1047_default;
			__obf_state_1047_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1047_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1047_5;
				}
				return;
			__obf_state_1047_3:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryTreeEndNode[]>())
				{
					goto __obf_state_1047_1;
				}
				goto IL_0037;
			__obf_state_1047_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryTreeEndNode[]>)(new ArrayFormatter<StoryTreeEndNode>()));
				goto IL_0037;
			__obf_state_1047_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryTreeEndNode>())
				{
					goto __obf_state_1047_0;
				}
				goto IL_006b;
			__obf_state_1047_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryTreeEndNode>)(new StoryTreeEndNodeFormatter()));
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_1047_3;
			IL_0037:
				goto __obf_state_1047_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryTreeEndNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryTreeEndNode? value)
		{
			int num = 16;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_03d8;
				case 5:
					value = new StoryTreeEndNode();
					num = ((!MemoryPackSerializer.release) ? 54 : 10);
					break;
				case 12:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06e4;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0165;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_0165;
				case 42:
					value._UID = uID;
					goto IL_0566;
				case 49:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_04a2;
				case 17:
					value._name = text;
					goto IL_08be;
				case 11:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0165;
				case 38:
					num = ((value == null) ? 1 : 50);
					break;
				case 10:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0566;
				case 0:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_03d8;
				case 54:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_08a6;
				case 52:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_04a2;
				case 45:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_02da;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_0165;
				case 30:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02e6;
				case 8:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_084e;
				case 20:
					value = null;
					return;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_0165;
				case 28:
					value._tag = text2;
					goto IL_06e4;
				case 22:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0496;
				case 4:
					value._grouptag = grouptag;
					goto IL_0758;
				case 6:
					value._grouptag = grouptag;
					goto IL_037d;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_03ef;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_0165;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_0165;
				case 40:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_037d;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StoryTreeEndNode)), ((b2)), ((b)));
					return;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_06fc;
				case 27:
					b2 = (byte)num2;
					num = ((b == b2) ? 38 : 13);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0165;
				case 39:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0758;
				case 29:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_08be;
				case 50:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_030a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0165;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0165;
				case 53:
					value.nodeIndex = num3;
					return;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_0165;
				case 7:
					value.nodeIndex = num3;
					return;
				case 15:
					if (value != null)
					{
						goto IL_030a;
					}
					goto IL_03ef;
				case 36:
					value._ID = iD;
					goto IL_084e;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0165;
				case 13:
					num = ((b > b2) ? 9 : 37);
					break;
				case 3:
					value._tag = text2;
					goto IL_0496;
				case 19:
					value._UID = uID;
					goto IL_08a6;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0165;
				case 35:
					value._name = text;
					goto IL_02e6;
				case 21:
					value._ID = iD;
					goto IL_02da;
				case 47:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06fc;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_0165;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 27;
					}
					else
					{
						num = 20;
					}
					break;
				case 37:
					{
						num = ((value == null) ? 2 : 18);
						break;
					}
					IL_0566:
					num = 30;
					break;
					IL_02da:
					num = 47;
					break;
					IL_03d8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 51 : 48);
						break;
					}
					goto IL_0165;
					IL_08a6:
					num = 29;
					break;
					IL_0165:
					num = 15;
					break;
					IL_030a:
					num = 44;
					break;
					IL_06e4:
					num = 45;
					break;
					IL_06fc:
					num = 0;
					break;
					IL_08be:
					num = 40;
					break;
					IL_03ef:
					num = 5;
					break;
					IL_037d:
					num = 12;
					break;
					IL_0758:
					num = 22;
					break;
					IL_0496:
					num = 8;
					break;
					IL_04a2:
					num = 49;
					break;
					IL_084e:
					num = 52;
					break;
					IL_02e6:
					num = 39;
					break;
				}
			}
		}
	}
}
