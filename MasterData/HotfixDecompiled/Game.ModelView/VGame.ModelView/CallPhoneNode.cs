namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/打电话", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CallPhoneNode : TriggerNode, IMemoryPackable<CallPhoneNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CallPhoneNodeFormatter : MemoryPackFormatter<CallPhoneNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CallPhoneNode value)
			{
				CallPhoneNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CallPhoneNode value)
			{
				CallPhoneNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("sender")]
		[Game.Base.UniScript.CanvasCore.Design.Name("通话对象", 0)]
		[MemoryPackOrder(0)]
		public int senderID;

		[NonSerialized]
		public FlowOutput output2;

		[NonSerialized]
		public FlowOutput output3;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static CallPhoneNode()
		{
			CallPhoneNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_890_default;
			__obf_state_890_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CallPhoneNode>())
				{
					goto __obf_state_890_0;
				}
				goto IL_006d;
			__obf_state_890_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CallPhoneNode[]>)(new ArrayFormatter<CallPhoneNode>()));
				goto IL_0044;
			__obf_state_890_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CallPhoneNode>)(new CallPhoneNodeFormatter()));
				goto IL_006d;
			__obf_state_890_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_890_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CallPhoneNode[]>())
				{
					goto __obf_state_890_5;
				}
				goto IL_0044;
			__obf_state_890_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_890_1;
					}
					return;
				}
			IL_006d:
				goto __obf_state_890_2;
			IL_0044:
				goto __obf_state_890_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CallPhoneNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.senderID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CallPhoneNode? value)
		{
			int num = 33;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num4 = default;
			int iD = default;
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
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 45;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 44;
					break;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_06fa;
				case 52:
					num = ((value != null) ? 15 : 29);
					break;
				case 38:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_04d5;
				case 11:
					value.senderID = num4;
					goto IL_06c2;
				case 61:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_076b;
				case 24:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03cf;
				case 43:
					value.senderID = num4;
					goto IL_03cf;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_076b;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num4 = value.senderID;
					num3 = value.nodeIndex;
					goto IL_052d;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_076b;
				case 45:
					value = null;
					return;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_076b;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_076b;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_015b;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_076b;
				case 50:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_01a9;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_076b;
				case 26:
					value._name = text;
					goto IL_0303;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_076b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_076b;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num3)));
					goto IL_04f9;
				case 60:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.senderID = num4;
					value.nodeIndex = num3;
					return;
				case 44:
					b2 = (byte)num2;
					num = ((b != b2) ? 17 : 52);
					break;
				case 56:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06c2;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num4 = value.senderID;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_072d;
				case 46:
					value.nodeIndex = num3;
					return;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_0777;
				case 49:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0842;
				case 31:
					value._grouptag = grouptag;
					goto IL_0842;
				case 47:
					value._UID = uID;
					goto IL_0650;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num4 = 0;
					num3 = 0;
					goto IL_052d;
				case 58:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_01ff;
				case 3:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0777;
				case 9:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_06fa;
				case 1:
					value._ID = iD;
					goto IL_04d5;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_076b;
				case 34:
					if (value == null)
					{
						goto IL_04f9;
					}
					goto IL_072d;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0365;
				case 18:
					value.nodeIndex = num3;
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 54;
						break;
					}
					goto IL_076b;
				case 21:
					value._grouptag = grouptag;
					goto IL_0783;
				case 32:
					value._tag = text2;
					goto IL_01ff;
				case 59:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_038d;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CallPhoneNode)), ((b2)), ((b)));
					return;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_076b;
				case 6:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 17:
					num = ((b > b2) ? 48 : 5);
					break;
				case 22:
					value._ID = iD;
					goto IL_038d;
				case 28:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0303;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_076b;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_076b;
				case 10:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0783;
				case 39:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0650;
				case 57:
					value._name = text;
					goto IL_01a9;
				case 7:
					value._UID = uID;
					goto IL_015b;
				case 2:
					value._tag = text2;
					goto IL_0365;
				case 5:
					num = ((value == null) ? 19 : 13);
					break;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_076b;
				case 16:
					value = new CallPhoneNode();
					num = (MemoryPackSerializer.release ? 39 : 8);
					break;
				case 37:
					if (8 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 14:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 41;
							break;
						}
						goto IL_076b;
					}
					IL_03cf:
					num = 6;
					break;
					IL_0303:
					num = 10;
					break;
					IL_01a9:
					num = 49;
					break;
					IL_076b:
					num = 34;
					break;
					IL_015b:
					num = 50;
					break;
					IL_038d:
					num = 9;
					break;
					IL_0783:
					num = 58;
					break;
					IL_06c2:
					num = 37;
					break;
					IL_0365:
					num = 59;
					break;
					IL_052d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 61);
						break;
					}
					goto IL_076b;
					IL_04d5:
					num = 3;
					break;
					IL_01ff:
					num = 38;
					break;
					IL_0650:
					num = 28;
					break;
					IL_0842:
					num = 4;
					break;
					IL_0777:
					num = 24;
					break;
					IL_072d:
					num = 60;
					break;
					IL_04f9:
					num = 16;
					break;
					IL_06fa:
					num = 56;
					break;
				}
			}
		}
	}
}
