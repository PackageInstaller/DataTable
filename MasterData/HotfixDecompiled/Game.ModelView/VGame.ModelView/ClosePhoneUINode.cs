namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("关闭手机UI节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ClosePhoneUINode : OpenUINode, IMemoryPackable<ClosePhoneUINode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ClosePhoneUINodeFormatter : MemoryPackFormatter<ClosePhoneUINode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClosePhoneUINode value)
			{
				ClosePhoneUINode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ClosePhoneUINode value)
			{
				ClosePhoneUINode.Deserialize(ref reader, ref value);
			}
		}

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static ClosePhoneUINode()
		{
			ClosePhoneUINode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_901_default;
			__obf_state_901_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_901_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClosePhoneUINode>)(new ClosePhoneUINodeFormatter()));
				goto IL_008e;
			__obf_state_901_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_901_4;
				}
				return;
			__obf_state_901_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClosePhoneUINode[]>)(new ArrayFormatter<ClosePhoneUINode>()));
				goto IL_00d6;
			__obf_state_901_3:
				if (!MemoryPackFormatterProvider.IsRegistered<ClosePhoneUINode[]>())
				{
					goto __obf_state_901_5;
				}
				goto IL_00d6;
			__obf_state_901_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ClosePhoneUINode>())
				{
					goto __obf_state_901_0;
				}
				goto IL_008e;
			__obf_state_901_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_901_1;
				}
				goto IL_0083;
			__obf_state_901_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_901_7;
			IL_008e:
				goto __obf_state_901_3;
			IL_00d6:
				goto __obf_state_901_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClosePhoneUINode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.panelName);
			writer.WriteUnmanaged(in value.reOpend, in value.waitOpen);
			writer.WriteValue(in value.panelParam);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ClosePhoneUINode? value)
		{
			int num = 26;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			bool flag2 = default;
			List<string> list = default;
			int num3 = default;
			string uID = default;
			string text3 = default;
			string grouptag = default;
			string text2 = default;
			string text = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0864;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 28;
						break;
					}
					goto IL_0864;
				case 73:
					value._ID = iD;
					goto IL_06d3;
				case 15:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.panelName;
					flag = value.reOpend;
					flag2 = value.waitOpen;
					list = value.panelParam;
					num3 = value.nodeIndex;
					goto IL_07af;
				case 0:
					value._tag = text2;
					goto IL_0588;
				case 6:
					if (5 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0826;
				case 34:
					value.nodeIndex = num3;
					return;
				case 29:
					num4 = 11;
					goto IL_0de2;
				case 20:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.panelName;
					flag = value.reOpend;
					flag2 = value.waitOpen;
					list = value.panelParam;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_080e;
				case 43:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 69;
						break;
					}
					goto IL_0864;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0230;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
					}
					goto IL_0864;
				case 77:
					value._ID = iD;
					goto IL_0826;
				case 23:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_062a;
				case 8:
					value.waitOpen = flag2;
					goto IL_0717;
				case 7:
					value.panelName = text;
					goto IL_062a;
				case 74:
					if (10 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0474;
				case 49:
					if (3 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0da2;
				case 52:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0a75;
				case 78:
					value._grouptag = grouptag;
					goto IL_078a;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 68;
						break;
					}
					goto IL_0864;
				case 10:
					value.panelParam = list;
					goto IL_0474;
				case 27:
					if (3 <= b)
					{
						num = 78;
						break;
					}
					goto IL_078a;
				case 44:
					value.reOpend = flag;
					goto IL_07da;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ClosePhoneUINode)), ((b2)), ((b)));
					return;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0636;
				case 57:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0636;
				case 1:
					value.panelName = text;
					goto IL_0a75;
				case 60:
					if (9 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0717;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 80;
						break;
					}
					goto IL_0864;
				case 38:
					value._name = text3;
					goto IL_08f1;
				case 72:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0bc2;
				case 41:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0c77;
				case 30:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 81;
						break;
					}
					return;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0864;
				case 62:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_06d3;
				case 45:
					if (11 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 18:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0a1f;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_0864;
				case 42:
					num4 = 11;
					goto IL_0de2;
				case 67:
					value._grouptag = grouptag;
					goto IL_0da2;
				case 80:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0864;
				case 53:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_08f1;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0bc2;
				case 65:
					value = null;
					return;
				case 54:
					num = ((b <= b2) ? 46 : 48);
					break;
				case 13:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0864;
				case 16:
					if (8 <= b)
					{
						num = 70;
						break;
					}
					goto IL_03bf;
				case 4:
					if (value == null)
					{
						goto IL_0230;
					}
					goto IL_080e;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 10)
					{
						num = 9;
						break;
					}
					goto IL_0864;
				case 55:
					value.panelParam = list;
					goto IL_03b3;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 76;
						break;
					}
					goto IL_0864;
				case 33:
					value._name = text3;
					goto IL_0c77;
				case 35:
					value._tag = text2;
					goto IL_04c2;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_0864;
				case 71:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_03b3;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_0864;
				case 69:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_0864;
				case 81:
					value.nodeIndex = num3;
					return;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 2;
						break;
					}
					goto IL_0864;
				case 19:
					value.waitOpen = flag2;
					goto IL_08fd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 42);
					}
					else
					{
						num = 65;
					}
					break;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 39;
						break;
					}
					goto IL_0864;
				case 14:
					uID = null;
					text3 = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					list = null;
					num3 = 0;
					goto IL_07af;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 10)
					{
						num = 64;
						break;
					}
					goto IL_0864;
				case 63:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_0864;
				case 56:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07da;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_0864;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 79;
						break;
					}
					goto IL_0864;
				case 24:
					num = ((value == null) ? 37 : 20);
					break;
				case 70:
					value.reOpend = flag;
					goto IL_03bf;
				case 47:
					value._UID = uID;
					goto IL_094c;
				case 17:
					value = new ClosePhoneUINode();
					num = (MemoryPackSerializer.release ? 21 : 18);
					break;
				case 11:
					value._UID = uID;
					value._name = text3;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.panelName = text;
					value.reOpend = flag;
					value.waitOpen = flag2;
					value.panelParam = list;
					value.nodeIndex = num3;
					return;
				case 75:
					if (9 <= b)
					{
						num = 19;
						break;
					}
					goto IL_08fd;
				case 46:
					num = ((value != null) ? 15 : 14);
					break;
				case 21:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_094c;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 54 : 24);
					break;
				case 58:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04c2;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0864;
				case 59:
					value._UID = uID;
					goto IL_0a1f;
				case 32:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 0;
							break;
						}
						goto IL_0588;
					}
					IL_0826:
					num = 72;
					break;
					IL_0636:
					num = 23;
					break;
					IL_07da:
					num = 75;
					break;
					IL_0588:
					num = 62;
					break;
					IL_094c:
					num = 53;
					break;
					IL_078a:
					num = 32;
					break;
					IL_07af:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 63 : 36);
						break;
					}
					goto IL_0864;
					IL_0a75:
					num = 16;
					break;
					IL_0da2:
					num = 58;
					break;
					IL_08fd:
					num = 71;
					break;
					IL_0864:
					num = 4;
					break;
					IL_0474:
					num = 45;
					break;
					IL_0717:
					num = 74;
					break;
					IL_04c2:
					num = 6;
					break;
					IL_03b3:
					num = 30;
					break;
					IL_062a:
					num = 56;
					break;
					IL_03bf:
					num = 60;
					break;
					IL_0230:
					num = 17;
					break;
					IL_0a1f:
					num = 41;
					break;
					IL_080e:
					num = 11;
					break;
					IL_0de2:
					num2 = num4;
					num = 31;
					break;
					IL_0c77:
					num = 27;
					break;
					IL_0bc2:
					num = 52;
					break;
					IL_08f1:
					num = 49;
					break;
					IL_06d3:
					num = 57;
					break;
				}
			}
		}
	}
}
