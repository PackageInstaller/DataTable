namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧情梗概节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DialogueSummaryNode : TriggerNode, IMemoryPackable<DialogueSummaryNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DialogueSummaryNodeFormatter : MemoryPackFormatter<DialogueSummaryNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DialogueSummaryNode value)
			{
				DialogueSummaryNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DialogueSummaryNode value)
			{
				DialogueSummaryNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("textID")]
		[MemoryPackOrder(0)]
		[HideInInspector]
		public int textID;

		public Action callback;

		static DialogueSummaryNode()
		{
			DialogueSummaryNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_942_default;
			__obf_state_942_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DialogueSummaryNode>())
				{
					goto __obf_state_942_2;
				}
				goto IL_0036;
			__obf_state_942_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DialogueSummaryNode[]>)(new ArrayFormatter<DialogueSummaryNode>()));
				goto IL_002e;
			__obf_state_942_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_942_4;
				}
				return;
			__obf_state_942_3:
				if (!MemoryPackFormatterProvider.IsRegistered<DialogueSummaryNode[]>())
				{
					goto __obf_state_942_5;
				}
				goto IL_002e;
			__obf_state_942_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DialogueSummaryNode>)(new DialogueSummaryNodeFormatter()));
				goto IL_0036;
			__obf_state_942_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0036:
				goto __obf_state_942_3;
			IL_002e:
				goto __obf_state_942_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DialogueSummaryNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.textID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DialogueSummaryNode? value)
		{
			int num = 3;
			byte b = default;
			string uID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_08fe;
				case 23:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_027c;
				case 58:
					num = ((value == null) ? 26 : 44);
					break;
				case 44:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.textID;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0662;
				case 33:
					b2 = (byte)num4;
					num = ((b != b2) ? 38 : 58);
					break;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_08fe;
				case 45:
					value._tag = text2;
					goto IL_03f9;
				case 21:
					value._ID = iD;
					goto IL_043d;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_08fe;
				case 35:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0977;
				case 7:
					value.textID = num2;
					goto IL_09b4;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 37;
						break;
					}
					goto IL_08fe;
				case 16:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_043d;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_08fe;
				case 53:
					value = new DialogueSummaryNode();
					num = (MemoryPackSerializer.release ? 13 : 56);
					break;
				case 19:
					value._grouptag = grouptag;
					goto IL_090a;
				case 42:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 12:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_03f9;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_027c;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_08fe;
				case 25:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02a9;
				case 6:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0692;
				case 8:
					value._ID = iD;
					goto IL_0364;
				case 61:
					value._UID = uID;
					goto IL_010b;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_08fe;
				case 46:
					num = ((value != null) ? 4 : 15);
					break;
				case 51:
					value._name = text;
					goto IL_0692;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_08fe;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DialogueSummaryNode)), ((b2)), ((b)));
					return;
				case 36:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0139;
				case 17:
					if (value == null)
					{
						goto IL_05db;
					}
					goto IL_0662;
				case 41:
					value._grouptag = grouptag;
					goto IL_02a9;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 8 : 8);
						num = 33;
					}
					else
					{
						num = 22;
					}
					break;
				case 34:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0364;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_08fe;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.textID;
					num3 = value.nodeIndex;
					goto IL_067b;
				case 29:
					value._name = text;
					goto IL_08af;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_05db;
				case 15:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_067b;
				case 0:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_08af;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_08fe;
				case 40:
					value._UID = uID;
					goto IL_099e;
				case 52:
					value.nodeIndex = num3;
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_08fe;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_08fe;
				case 10:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_090a;
				case 56:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_010b;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_08fe;
				case 50:
					value.textID = num2;
					goto IL_0526;
				case 22:
					value = null;
					return;
				case 49:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 38:
					num = ((b <= b2) ? 46 : 20);
					break;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_08fe;
				case 13:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_099e;
				case 60:
					value._inputPortValues = inputPortValues;
					goto IL_0139;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_08fe;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_08fe;
				case 30:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0526;
				case 1:
					value._tag = text2;
					goto IL_0977;
				case 55:
					value.nodeIndex = num3;
					return;
				case 43:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_09b4;
				case 54:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.textID = num2;
						value.nodeIndex = num3;
						return;
					}
					IL_02a9:
					num = 12;
					break;
					IL_03f9:
					num = 16;
					break;
					IL_0526:
					num = 42;
					break;
					IL_090a:
					num = 35;
					break;
					IL_099e:
					num = 6;
					break;
					IL_08af:
					num = 25;
					break;
					IL_067b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 57 : 47);
						break;
					}
					goto IL_08fe;
					IL_08fe:
					num = 17;
					break;
					IL_0662:
					num = 54;
					break;
					IL_09b4:
					num = 49;
					break;
					IL_05db:
					num = 53;
					break;
					IL_0139:
					num = 43;
					break;
					IL_0977:
					num = 34;
					break;
					IL_027c:
					num = 30;
					break;
					IL_010b:
					num = 0;
					break;
					IL_0364:
					num = 23;
					break;
					IL_043d:
					num = 36;
					break;
					IL_0692:
					num = 10;
					break;
				}
			}
		}
	}
}
