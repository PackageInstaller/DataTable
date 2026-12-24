namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示气泡对话", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ShowSmartMessage : AGlobalScriptBase, IMemoryPackable<GS_ShowSmartMessage>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_ShowSmartMessageFormatter : MemoryPackFormatter<GS_ShowSmartMessage>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowSmartMessage value)
			{
				GS_ShowSmartMessage.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ShowSmartMessage value)
			{
				GS_ShowSmartMessage.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<string> content;

		[NonSerialized]
		public FlowOutput output;

		static GS_ShowSmartMessage()
		{
			GS_ShowSmartMessage.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_707_default;
			__obf_state_707_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_707_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowSmartMessage[]>)(new ArrayFormatter<GS_ShowSmartMessage>()));
				goto IL_00ae;
			__obf_state_707_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowSmartMessage[]>())
				{
					goto __obf_state_707_3;
				}
				goto IL_00ae;
			__obf_state_707_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowSmartMessage>())
				{
					goto __obf_state_707_4;
				}
				goto IL_0026;
			__obf_state_707_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowSmartMessage>)(new GS_ShowSmartMessageFormatter()));
				goto IL_0026;
			__obf_state_707_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_707_0;
					}
					return;
				}
			IL_00ae:
				goto __obf_state_707_2;
			IL_0026:
				goto __obf_state_707_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowSmartMessage? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ShowSmartMessage? value)
		{
			int num = 6;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					b2 = (byte)num3;
					num = ((b != b2) ? 39 : 16);
					break;
				case 33:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_033f;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0333;
				case 48:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_019a;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_01ae;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 29;
					}
					else
					{
						num = 55;
					}
					break;
				case 50:
					value._grouptag = grouptag;
					goto IL_04e2;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_01ae;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_01ae;
				case 54:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02af;
				case 41:
					value = new GS_ShowSmartMessage();
					num = (MemoryPackSerializer.release ? 19 : 11);
					break;
				case 27:
					value._ID = iD;
					goto IL_02af;
				case 5:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_036f;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_01ae;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_01ae;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_037b;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_036f;
				case 22:
					value._tag = text2;
					goto IL_033f;
				case 37:
					value._name = text;
					goto IL_0535;
				case 47:
					value._ID = iD;
					goto IL_019a;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_01ae;
				case 53:
					value._name = text;
					goto IL_048a;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_01ae;
				case 4:
					if (value == null)
					{
						goto IL_0333;
					}
					goto IL_0650;
				case 55:
					value = null;
					return;
				case 19:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_082d;
				case 39:
					num = ((b > b2) ? 42 : 40);
					break;
				case 14:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_072c;
				case 15:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_01a6;
				case 20:
					value.nodeIndex = num2;
					return;
				case 12:
					value._grouptag = grouptag;
					goto IL_0882;
				case 51:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_04e2;
				case 18:
					value._UID = uID;
					goto IL_082d;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_01ae;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_01ae;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_01ae;
				case 52:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_088e;
				case 25:
					value.nodeIndex = num2;
					return;
				case 16:
					num = ((value == null) ? 0 : 10);
					break;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_072c;
				case 9:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_048a;
				case 49:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0882;
				case 36:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0535;
				case 40:
					num = ((value == null) ? 15 : 17);
					break;
				case 10:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0650;
				case 35:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 34:
					value._tag = text2;
					goto IL_088e;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ShowSmartMessage)), ((b2)), ((b)));
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_01ae;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_01ae;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_01ae;
				case 38:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 3:
					value._UID = uID;
					goto IL_037b;
				case 30:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_01ae;
				case 17:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_01a6;
					}
					IL_019a:
					num = 14;
					break;
					IL_037b:
					num = 9;
					break;
					IL_036f:
					num = 38;
					break;
					IL_088e:
					num = 48;
					break;
					IL_0333:
					num = 41;
					break;
					IL_0882:
					num = 52;
					break;
					IL_01a6:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 24);
						break;
					}
					goto IL_01ae;
					IL_01ae:
					num = 4;
					break;
					IL_02af:
					num = 5;
					break;
					IL_072c:
					num = 35;
					break;
					IL_033f:
					num = 54;
					break;
					IL_082d:
					num = 36;
					break;
					IL_0650:
					num = 30;
					break;
					IL_04e2:
					num = 33;
					break;
					IL_048a:
					num = 51;
					break;
					IL_0535:
					num = 49;
					break;
				}
			}
		}
	}
}
