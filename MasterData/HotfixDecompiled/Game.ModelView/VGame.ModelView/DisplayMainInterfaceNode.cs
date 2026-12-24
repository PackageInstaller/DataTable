namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("主界面交互", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayMainInterfaceNode : TriggerNode, IMemoryPackable<DisplayMainInterfaceNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayMainInterfaceNodeFormatter : MemoryPackFormatter<DisplayMainInterfaceNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayMainInterfaceNode value)
			{
				DisplayMainInterfaceNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayMainInterfaceNode value)
			{
				DisplayMainInterfaceNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("slotIndex")]
		[MemoryPackOrder(0)]
		public int slotIndex;

		[NonSerialized]
		public FlowOutput triggerOutput;

		[NonSerialized]
		public FlowOutput output1;

		[NonSerialized]
		public FlowOutput output2;

		[NonSerialized]
		public FlowOutput avatarOutput;

		static DisplayMainInterfaceNode()
		{
			DisplayMainInterfaceNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_957_default;
			__obf_state_957_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayMainInterfaceNode[]>)(new ArrayFormatter<DisplayMainInterfaceNode>()));
				goto IL_009a;
			__obf_state_957_3:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayMainInterfaceNode[]>())
				{
					goto __obf_state_957_0;
				}
				goto IL_009a;
			__obf_state_957_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayMainInterfaceNode>())
				{
					goto __obf_state_957_2;
				}
				goto IL_006b;
			__obf_state_957_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayMainInterfaceNode>)(new DisplayMainInterfaceNodeFormatter()));
				goto IL_006b;
			__obf_state_957_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_957_5;
				}
				return;
			__obf_state_957_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_009a:
				goto __obf_state_957_1;
			IL_006b:
				goto __obf_state_957_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayMainInterfaceNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.slotIndex, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayMainInterfaceNode? value)
		{
			int num = 18;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					value.slotIndex = num2;
					goto IL_02eb;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0455;
				case 40:
					num = ((value == null) ? 45 : 8);
					break;
				case 47:
					value._ID = iD;
					goto IL_059d;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0455;
				case 55:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_069e;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.slotIndex;
					num3 = value.nodeIndex;
					goto IL_0430;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0455;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_0455;
				case 14:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_059d;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0455;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_080c;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_0455;
				case 38:
					value._grouptag = grouptag;
					goto IL_069e;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0455;
				case 0:
					value._name = text;
					goto IL_0155;
				case 44:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_048e;
				case 51:
					value._tag = text2;
					goto IL_01bf;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 48;
					}
					else
					{
						num = 43;
					}
					break;
				case 35:
					value._inputPortValues = inputPortValues;
					goto IL_048e;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_0455;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.slotIndex;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0941;
				case 31:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_02d3;
				case 29:
					value.slotIndex = num2;
					goto IL_01b3;
				case 52:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0362;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0430;
				case 50:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0721;
				case 25:
					value = new DisplayMainInterfaceNode();
					num = ((!MemoryPackSerializer.release) ? 7 : 53);
					break;
				case 6:
					value._ID = iD;
					goto IL_02d3;
				case 48:
					b2 = (byte)num4;
					num = ((b == b2) ? 40 : 28);
					break;
				case 61:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0155;
				case 23:
					value.nodeIndex = num3;
					return;
				case 26:
					value._name = text;
					goto IL_0963;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0455;
				case 58:
					num = ((value == null) ? 33 : 42);
					break;
				case 16:
					value._grouptag = grouptag;
					goto IL_0362;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0455;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 56;
						break;
					}
					goto IL_0455;
				case 30:
					value.nodeIndex = num3;
					return;
				case 43:
					value = null;
					return;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0455;
				case 53:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_01fb;
				case 13:
					value._tag = text2;
					goto IL_0721;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0455;
				case 59:
					value._inputPortValues = inputPortValues;
					goto IL_03ff;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_0455;
				case 57:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 46:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					goto IL_02eb;
				case 17:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_01bf;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_0455;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0883;
				case 19:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01b3;
				case 15:
					value._UID = uID;
					goto IL_01fb;
				case 54:
					value._UID = uID;
					goto IL_0883;
				case 34:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0963;
				case 20:
					if (value == null)
					{
						goto IL_080c;
					}
					goto IL_0941;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayMainInterfaceNode)), ((b2)), ((b)));
					return;
				case 28:
					num = ((b <= b2) ? 58 : 10);
					break;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0455;
				case 27:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_03ff;
				case 3:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 60:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.slotIndex = num2;
						value.nodeIndex = num3;
						return;
					}
					IL_0430:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 37);
						break;
					}
					goto IL_0455;
					IL_0455:
					num = 20;
					break;
					IL_01bf:
					num = 14;
					break;
					IL_0883:
					num = 34;
					break;
					IL_048e:
					num = 19;
					break;
					IL_03ff:
					num = 46;
					break;
					IL_0155:
					num = 55;
					break;
					IL_01fb:
					num = 61;
					break;
					IL_069e:
					num = 17;
					break;
					IL_0963:
					num = 52;
					break;
					IL_080c:
					num = 25;
					break;
					IL_02eb:
					num = 57;
					break;
					IL_0721:
					num = 31;
					break;
					IL_0362:
					num = 50;
					break;
					IL_01b3:
					num = 3;
					break;
					IL_02d3:
					num = 44;
					break;
					IL_0941:
					num = 60;
					break;
					IL_059d:
					num = 27;
					break;
				}
			}
		}
	}
}
