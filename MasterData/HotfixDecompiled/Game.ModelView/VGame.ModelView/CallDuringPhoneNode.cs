namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/通话中", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CallDuringPhoneNode : TriggerNode, IMemoryPackable<CallDuringPhoneNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CallDuringPhoneNodeFormatter : MemoryPackFormatter<CallDuringPhoneNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CallDuringPhoneNode value)
			{
				CallDuringPhoneNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CallDuringPhoneNode value)
			{
				CallDuringPhoneNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("sender")]
		[Game.Base.UniScript.CanvasCore.Design.Name("通话对象", 0)]
		[MemoryPackOrder(0)]
		public int senderID;

		[fsSerializeAs("phoneTextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("对话ID", 0)]
		[MemoryPackOrder(1)]
		public List<int> phoneTextID;

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static CallDuringPhoneNode()
		{
			CallDuringPhoneNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_889_default;
			__obf_state_889_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CallDuringPhoneNode[]>)(new ArrayFormatter<CallDuringPhoneNode>()));
				goto IL_00a1;
			__obf_state_889_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00fd;
			__obf_state_889_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_889_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CallDuringPhoneNode>)(new CallDuringPhoneNodeFormatter()));
				goto IL_008b;
			__obf_state_889_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_889_7;
				}
				return;
			__obf_state_889_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_889_4;
				}
				goto IL_00fd;
			__obf_state_889_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CallDuringPhoneNode>())
				{
					goto __obf_state_889_6;
				}
				goto IL_008b;
			__obf_state_889_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CallDuringPhoneNode[]>())
					{
						goto __obf_state_889_3;
					}
					goto IL_00a1;
				}
			IL_00fd:
				goto __obf_state_889_1;
			IL_00a1:
				goto __obf_state_889_5;
			IL_008b:
				goto __obf_state_889_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CallDuringPhoneNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.senderID);
			writer.WriteValue(in value.phoneTextID);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CallDuringPhoneNode? value)
		{
			int num = 67;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			List<int> list = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					value.nodeIndex = num3;
					return;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_037c;
				case 11:
					value.phoneTextID = list;
					goto IL_020f;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_04ef;
				case 12:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.senderID;
					list = value.phoneTextID;
					num3 = value.nodeIndex;
					goto IL_0967;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 5;
						break;
					}
					goto IL_04ef;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_04ef;
				case 63:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					goto IL_020f;
				case 19:
					value._name = text2;
					goto IL_0900;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_04ef;
				case 64:
					value._grouptag = grouptag;
					goto IL_077e;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_06f5;
				case 13:
					b2 = (byte)num4;
					num = ((b == b2) ? 8 : 54);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 30;
						break;
					}
					goto IL_04ef;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_0539;
				case 52:
					value.senderID = num2;
					goto IL_0a3d;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_04ef;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_04ef;
				case 39:
					value = null;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 39;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 13;
					break;
				case 1:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_09b9;
				case 3:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_06b5;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_04ef;
				case 55:
					num = ((value != null) ? 12 : 65);
					break;
				case 4:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_05c7;
				case 2:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a8e;
				case 44:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01f8;
				case 43:
					value.nodeIndex = num3;
					return;
				case 58:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_04ef;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 7;
						break;
					}
					goto IL_04ef;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 9;
					goto IL_04ef;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CallDuringPhoneNode)), ((b2)), ((b)));
					return;
				case 29:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.senderID = num2;
					value.phoneTextID = list;
					value.nodeIndex = num3;
					return;
				case 16:
					if (9 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 45:
					if (3 <= b)
					{
						num = 64;
						break;
					}
					goto IL_077e;
				case 66:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_01c8;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
					}
					goto IL_04ef;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_04ef;
				case 27:
					value._ID = iD;
					goto IL_01c8;
				case 40:
					value._UID = uID;
					goto IL_0a8e;
				case 6:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0933;
				case 32:
					value._UID = uID;
					goto IL_06f5;
				case 37:
					if (9 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 60:
					value._tag = text;
					goto IL_0b08;
				case 22:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0900;
				case 57:
					value._grouptag = grouptag;
					goto IL_06b5;
				case 33:
					value = new CallDuringPhoneNode();
					num = ((!MemoryPackSerializer.release) ? 2 : 35);
					break;
				case 41:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.senderID;
					list = value.phoneTextID;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_01d4;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_04ef;
				case 17:
					value._ID = iD;
					goto IL_01f8;
				case 25:
					value._tag = text;
					goto IL_06c1;
				case 0:
					value._name = text2;
					goto IL_03eb;
				case 18:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0539;
				case 8:
					num = ((value == null) ? 34 : 41);
					break;
				case 26:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0a3d;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_04ef;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_04ef;
				case 48:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_06c1;
				case 59:
					value._inputPortValues = inputPortValues;
					goto IL_09b9;
				case 54:
					num = ((b > b2) ? 53 : 55);
					break;
				case 31:
					value.phoneTextID = list;
					goto IL_0933;
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 60;
						break;
					}
					goto IL_0b08;
				case 15:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03eb;
				case 65:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					list = null;
					num3 = 0;
					goto IL_0967;
				case 56:
					if (value != null)
					{
						goto IL_01d4;
					}
					goto IL_037c;
				case 50:
					value.senderID = num2;
					goto IL_05c7;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_04ef;
				case 42:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 28;
							break;
						}
						goto IL_04ef;
					}
					IL_06b5:
					num = 51;
					break;
					IL_0900:
					num = 45;
					break;
					IL_09b9:
					num = 4;
					break;
					IL_04ef:
					num = 56;
					break;
					IL_03eb:
					num = 3;
					break;
					IL_06c1:
					num = 44;
					break;
					IL_01d4:
					num = 29;
					break;
					IL_0a3d:
					num = 63;
					break;
					IL_0b08:
					num = 66;
					break;
					IL_0539:
					num = 26;
					break;
					IL_0933:
					num = 37;
					break;
					IL_0967:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 47 : 10);
						break;
					}
					goto IL_04ef;
					IL_01c8:
					num = 1;
					break;
					IL_020f:
					num = 16;
					break;
					IL_037c:
					num = 33;
					break;
					IL_01f8:
					num = 18;
					break;
					IL_06f5:
					num = 22;
					break;
					IL_0a8e:
					num = 15;
					break;
					IL_05c7:
					num = 6;
					break;
					IL_077e:
					num = 48;
					break;
				}
			}
		}
	}
}
