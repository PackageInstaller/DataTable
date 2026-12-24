namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("交互触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class TG_Interact : EventNode, IMemoryPackable<TG_Interact>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class TG_InteractFormatter : MemoryPackFormatter<TG_Interact>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_Interact value)
			{
				TG_Interact.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_Interact value)
			{
				TG_Interact.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("characterNum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("可交互角色数量", 0)]
		[GatherPortsCallback]
		[MemoryPackOrder(1)]
		public int characterNum;

		[fsHideInInspector]
		public List<string> choiceIds = new List<string>();

		[fsHideInInspector]
		public List<FlowOutput> outSelectionFlows = new List<FlowOutput>();

		static TG_Interact()
		{
			TG_Interact.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1027_default;
			__obf_state_1027_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_Interact>())
				{
					goto __obf_state_1027_5;
				}
				goto IL_006d;
			__obf_state_1027_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_Interact[]>)(new ArrayFormatter<TG_Interact>()));
				goto IL_0055;
			__obf_state_1027_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1027_4;
				}
				return;
			__obf_state_1027_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1027_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_Interact>)(new TG_InteractFormatter()));
				goto IL_006d;
			__obf_state_1027_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_Interact[]>())
					{
						goto __obf_state_1027_2;
					}
					goto IL_0055;
				}
			IL_006d:
				goto __obf_state_1027_1;
			IL_0055:
				goto __obf_state_1027_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_Interact? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.characterNum, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_Interact? value)
		{
			int num = 50;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_081d;
				case 12:
					value = new TG_Interact();
					num = ((!MemoryPackSerializer.release) ? 48 : 56);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_03f9;
				case 56:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0161;
				case 30:
					value.nodeIndex = num3;
					return;
				case 57:
					value._grouptag = grouptag;
					goto IL_0702;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_03f9;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_08d7;
				case 17:
					num = ((value != null) ? 24 : 21);
					break;
				case 45:
					value.nodeIndex = num3;
					return;
				case 42:
					value._name = text;
					goto IL_091a;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0731;
				case 35:
					value._UID = uID;
					goto IL_0161;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_03f9;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_03f9;
				case 22:
					value._ID = iD;
					goto IL_047a;
				case 58:
					b2 = (byte)num4;
					num = ((b != b2) ? 14 : 61);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_03f9;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_Interact)), ((b2)), ((b)));
					return;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_03f9;
				case 9:
					value._grouptag = grouptag;
					goto IL_01cd;
				case 39:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_04b3;
				case 44:
					value.characterNum = num2;
					goto IL_081d;
				case 3:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01cd;
				case 4:
					value._tag = text2;
					goto IL_0932;
				case 38:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_091a;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 15;
						break;
					}
					num4 = (MemoryPackSerializer.release ? 8 : 8);
					num = 58;
					break;
				case 16:
					value._ID = iD;
					goto IL_07b6;
				case 7:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_07b6;
				case 14:
					num = ((b > b2) ? 31 : 17);
					break;
				case 60:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_07aa;
				case 34:
					value._tag = text2;
					goto IL_046e;
				case 0:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_03f9;
				case 1:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0731;
				case 15:
					value = null;
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_03f9;
				case 61:
					num = ((value == null) ? 28 : 51);
					break;
				case 32:
					value._UID = uID;
					goto IL_0a28;
				case 20:
					value._name = text;
					goto IL_07aa;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_03f9;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_03f9;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_03f9;
				case 18:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0702;
				case 25:
					value.characterNum = num2;
					goto IL_035b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_03f9;
				case 48:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0a28;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.characterNum = num2;
					value.nodeIndex = num3;
					return;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_04b3;
				case 53:
					if (value != null)
					{
						goto IL_0725;
					}
					goto IL_08d7;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_03f9;
				case 37:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_03f9;
				case 6:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_047a;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_03f9;
				case 21:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					num3 = 0;
					goto IL_07c2;
				case 19:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_046e;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.characterNum;
					num3 = value.nodeIndex;
					goto IL_07c2;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_03f9;
				case 8:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0932;
				case 29:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_035b;
				case 51:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.characterNum;
						num3 = value.nodeIndex;
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
						goto IL_0725;
					}
					IL_07c2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 47);
						break;
					}
					goto IL_03f9;
					IL_04b3:
					num = 26;
					break;
					IL_01cd:
					num = 19;
					break;
					IL_0702:
					num = 8;
					break;
					IL_0725:
					num = 36;
					break;
					IL_035b:
					num = 0;
					break;
					IL_081d:
					num = 37;
					break;
					IL_047a:
					num = 39;
					break;
					IL_0a28:
					num = 38;
					break;
					IL_0161:
					num = 60;
					break;
					IL_046e:
					num = 7;
					break;
					IL_0731:
					num = 29;
					break;
					IL_07aa:
					num = 3;
					break;
					IL_091a:
					num = 18;
					break;
					IL_07b6:
					num = 1;
					break;
					IL_03f9:
					num = 53;
					break;
					IL_08d7:
					num = 12;
					break;
					IL_0932:
					num = 6;
					break;
				}
			}
		}
	}
}
