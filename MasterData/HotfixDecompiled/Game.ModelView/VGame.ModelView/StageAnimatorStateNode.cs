namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("舞台Animator状态监听", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame/Stage")]
	[Color("2b5d34", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StageAnimatorStateNode : TriggerNode, IMemoryPackable<StageAnimatorStateNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StageAnimatorStateNodeFormatter : MemoryPackFormatter<StageAnimatorStateNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageAnimatorStateNode value)
			{
				StageAnimatorStateNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StageAnimatorStateNode value)
			{
				StageAnimatorStateNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("演员Key", 0)]
		[fsSerializeAs("actorKey")]
		[MemoryPackOrder(0)]
		public string actorKey = string.Empty;

		[Game.Base.UniScript.CanvasCore.Design.Name("状态名列表", 0)]
		[fsSerializeAs("states")]
		[MemoryPackOrder(1)]
		public List<string> states = new List<string>();

		[Game.Base.UniScript.CanvasCore.Design.Name("开始监听时若已在状态内则触发Enter", 0)]
		[fsSerializeAs("fireOnStart")]
		[MemoryPackOrder(2)]
		public bool fireOnStart = (byte)(1) != 0;

		[NonSerialized]
		public FlowOutput enterOutput;

		[NonSerialized]
		public FlowOutput exitOutput;

		static StageAnimatorStateNode()
		{
			StageAnimatorStateNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1006_default;
			__obf_state_1006_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0031;
			__obf_state_1006_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_1006_3;
				}
				return;
			__obf_state_1006_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageAnimatorStateNode[]>)(new ArrayFormatter<StageAnimatorStateNode>()));
				goto IL_00b6;
			__obf_state_1006_0:
				if (!MemoryPackFormatterProvider.IsRegistered<StageAnimatorStateNode[]>())
				{
					goto __obf_state_1006_4;
				}
				goto IL_00b6;
			__obf_state_1006_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageAnimatorStateNode>)(new StageAnimatorStateNodeFormatter()));
				goto IL_006b;
			__obf_state_1006_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StageAnimatorStateNode>())
				{
					goto __obf_state_1006_2;
				}
				goto IL_006b;
			__obf_state_1006_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_1006_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1006_5;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_1006_1;
			IL_006b:
				goto __obf_state_1006_0;
			IL_00b6:
				goto __obf_state_1006_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageAnimatorStateNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.actorKey);
			writer.WriteValue(in value.states);
			writer.WriteUnmanaged(in value.fireOnStart, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StageAnimatorStateNode? value)
		{
			int num = 14;
			bool flag = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
			List<string> list = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 39:
					value.fireOnStart = flag;
					goto IL_017c;
				case 71:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_01d5;
				case 48:
					value._tag = text2;
					goto IL_03ca;
				case 61:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_096a;
				case 74:
					value._tag = text2;
					goto IL_0c65;
				case 43:
					value._UID = uID;
					goto IL_03f8;
				case 49:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_085e;
				case 29:
					value.fireOnStart = flag;
					goto IL_0220;
				case 51:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0ccd;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_01d5;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0b15;
				case 45:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0ab3;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_01d5;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0ba6;
				case 13:
					if (10 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 44:
					if (9 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0220;
				case 64:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_01d5;
				case 27:
					b2 = (byte)num3;
					num = ((b == b2) ? 7 : 75);
					break;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_01d5;
				case 34:
					if (3 <= b)
					{
						num = 67;
						break;
					}
					goto IL_04e9;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 37;
						break;
					}
					goto IL_01d5;
				case 7:
					num = ((value != null) ? 58 : 55);
					break;
				case 59:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02ae;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 42;
						break;
					}
					goto IL_01d5;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_01d5;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 71;
						break;
					}
					goto IL_01d5;
				case 41:
					value.nodeIndex = num2;
					return;
				case 67:
					value._grouptag = grouptag;
					goto IL_04e9;
				case 47:
					num = ((value != null) ? 0 : 69);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 54 : 51);
					}
					else
					{
						num = 66;
					}
					break;
				case 26:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_03ca;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_02ae;
				case 73:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 70;
						break;
					}
					goto IL_01d5;
				case 38:
					value._UID = uID;
					goto IL_085e;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ExprUtility.Add((-201418147), (201418157));
					goto IL_01d5;
				case 8:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0bb2;
				case 66:
					value = null;
					return;
				case 31:
					value._name = text;
					goto IL_0bb2;
				case 54:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0ccd;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_01d5;
				case 52:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06d0;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 73;
						break;
					}
					goto IL_01d5;
				case 35:
					value._ID = iD;
					goto IL_096a;
				case 18:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_09e8;
				case 40:
					value._ID = iD;
					goto IL_06d0;
				case 58:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.actorKey;
					list = value.states;
					flag = value.fireOnStart;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0b09;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 15;
						break;
					}
					goto IL_01d5;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.actorKey = text3;
					value.states = list;
					value.fireOnStart = flag;
					value.nodeIndex = num2;
					return;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 50;
						break;
					}
					goto IL_01d5;
				case 75:
					num = ((b > b2) ? 11 : 47);
					break;
				case 62:
					value = new StageAnimatorStateNode();
					num = ((!MemoryPackSerializer.release) ? 49 : 19);
					break;
				case 36:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0b15;
				case 4:
					value.states = list;
					goto IL_0345;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_01d5;
				case 56:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 74;
						break;
					}
					goto IL_0c65;
				case 19:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_03f8;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StageAnimatorStateNode)), ((b2)), ((b)));
					return;
				case 69:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					list = null;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a2;
				case 25:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_09bd;
				case 68:
					if (value != null)
					{
						goto IL_0b09;
					}
					goto IL_0ba6;
				case 23:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0345;
				case 30:
					value.actorKey = text3;
					goto IL_0ab3;
				case 12:
					value.nodeIndex = num2;
					return;
				case 53:
					value._name = text;
					goto IL_09bd;
				case 9:
					value._grouptag = grouptag;
					goto IL_095e;
				case 57:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_01d5;
				case 3:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_095e;
				case 21:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0430;
				case 65:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 63;
						break;
					}
					goto IL_01d5;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 64;
						break;
					}
					goto IL_01d5;
				case 28:
					value.states = list;
					goto IL_0430;
				case 46:
					value.actorKey = text3;
					goto IL_09e8;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 72;
						break;
					}
					goto IL_01d5;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.actorKey;
					list = value.states;
					flag = value.fireOnStart;
					num2 = value.nodeIndex;
					goto IL_01a2;
				case 2:
					if (9 <= b)
					{
						num = 39;
						break;
					}
					goto IL_017c;
				case 22:
					{
						if (10 <= b)
						{
							num = 12;
							break;
						}
						return;
					}
					IL_01d5:
					num = 68;
					break;
					IL_02ae:
					num = 45;
					break;
					IL_0430:
					num = 44;
					break;
					IL_085e:
					num = 25;
					break;
					IL_095e:
					num = 26;
					break;
					IL_03f8:
					num = 8;
					break;
					IL_09bd:
					num = 34;
					break;
					IL_01a2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 60);
						break;
					}
					goto IL_01d5;
					IL_04e9:
					num = 56;
					break;
					IL_0c65:
					num = 52;
					break;
					IL_0345:
					num = 2;
					break;
					IL_096a:
					num = 36;
					break;
					IL_0b09:
					num = 6;
					break;
					IL_03ca:
					num = 61;
					break;
					IL_09e8:
					num = 23;
					break;
					IL_0ba6:
					num = 62;
					break;
					IL_06d0:
					num = 59;
					break;
					IL_0bb2:
					num = 3;
					break;
					IL_0ab3:
					num = 21;
					break;
					IL_0b15:
					num = 18;
					break;
					IL_017c:
					num = 22;
					break;
					IL_0ccd:
					num3 = num4;
					num = 27;
					break;
					IL_0220:
					num = 13;
					break;
				}
			}
		}
	}
}
