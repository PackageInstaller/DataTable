namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("判断状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CheckCharacterStatusNode : TriggerNode, IMemoryPackable<CheckCharacterStatusNode>, IMemoryPackFormatterRegister
	{
		public enum EPositionSelection
		{
			First,
			Second,
			Third,
			Fourth,
			Any
		}

		[MemoryPack.Internal.Preserve]
		private sealed class CheckCharacterStatusNodeFormatter : MemoryPackFormatter<CheckCharacterStatusNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckCharacterStatusNode value)
			{
				CheckCharacterStatusNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckCharacterStatusNode value)
			{
				CheckCharacterStatusNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput trueOutput;

		[NonSerialized]
		public FlowOutput falseOutput;

		[NonSerialized]
		public FlowOutput elseOutput;

		[fsSerializeAs("position")]
		[HideInInspector]
		[MemoryPackOrder(1)]
		public EPositionSelection Position;

		[fsSerializeAs("characterIP")]
		[HideInInspector]
		[MemoryPackOrder(2)]
		public IPCharacterEnum CharacterIP;

		[fsSerializeAs("statusIds")]
		[HideInInspector]
		[MemoryPackOrder(3)]
		public Dictionary<int, bool> StatusIds = new Dictionary<int, bool>();

		[fsIgnore]
		[HideInInspector]
		public int InputStatusId;

		static CheckCharacterStatusNode()
		{
			CheckCharacterStatusNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_897_default;
			__obf_state_897_10:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckCharacterStatusNode.EPositionSelection>())
				{
					goto __obf_state_897_1;
				}
				goto IL_0118;
			__obf_state_897_11:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_897_0;
				}
				goto IL_00db;
			__obf_state_897_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0102;
			__obf_state_897_8:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckCharacterStatusNode[]>())
				{
					goto __obf_state_897_6;
				}
				goto IL_007b;
			__obf_state_897_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckCharacterStatusNode.EPositionSelection>)(new UnmanagedFormatter<EPositionSelection>()));
				goto IL_0118;
			__obf_state_897_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckCharacterStatusNode[]>)(new ArrayFormatter<CheckCharacterStatusNode>()));
				goto IL_007b;
			__obf_state_897_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, bool>>())
				{
					goto __obf_state_897_4;
				}
				return;
			__obf_state_897_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_897_5;
				}
				goto IL_0102;
			__obf_state_897_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_00db;
			__obf_state_897_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckCharacterStatusNode>())
				{
					goto __obf_state_897_7;
				}
				goto IL_00e6;
			__obf_state_897_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckCharacterStatusNode>)(new CheckCharacterStatusNodeFormatter()));
				goto IL_00e6;
			__obf_state_897_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, bool>>)(new DictionaryFormatter<int, bool>()));
					return;
				}
			IL_00e6:
				goto __obf_state_897_8;
			IL_0118:
				goto __obf_state_897_11;
			IL_00db:
				goto __obf_state_897_2;
			IL_007b:
				goto __obf_state_897_3;
			IL_0102:
				goto __obf_state_897_10;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckCharacterStatusNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.Position, in value.CharacterIP);
			writer.WriteValue(in value.StatusIds);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckCharacterStatusNode? value)
		{
			int num = 38;
			byte b2 = default;
			int iD = default;
			IPCharacterEnum characterIP = default;
			Dictionary<int, bool> statusIds = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string text2 = default;
			EPositionSelection position = default;
			int num3 = default;
			string grouptag = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 47:
					if (8 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_0ad9;
				case 0:
					if (3 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_03f6;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 17;
						break;
					}
					goto IL_0cda;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 70;
						break;
					}
					goto IL_0cda;
				case 9:
					num = ((value == null) ? 3 : 54);
					break;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 6;
						break;
					}
					goto IL_0cda;
				case 52:
					value._ID = iD;
					goto IL_09af;
				case 29:
					num = ((value != null) ? 53 : 12);
					break;
				case 68:
					if (10 <= b2)
					{
						num = 41;
						break;
					}
					return;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 7;
						break;
					}
					goto IL_0cda;
				case 75:
					value.CharacterIP = characterIP;
					goto IL_077c;
				case 71:
					if (9 <= b2)
					{
						num = 74;
						break;
					}
					goto IL_0788;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, bool>?*)((UIntPtr)(&statusIds)));
					if (b2 != 9)
					{
						num = 69;
						break;
					}
					goto IL_0cda;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 50;
						break;
					}
					goto IL_0cda;
				case 18:
					value.CharacterIP = characterIP;
					goto IL_0ad9;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, bool>?*)((UIntPtr)(&statusIds)));
					if (b2 != 9)
					{
						num = 34;
						break;
					}
					goto IL_0cda;
				case 31:
					value.StatusIds = statusIds;
					goto IL_0c3a;
				case 35:
					value._UID = uID;
					goto IL_0383;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 67;
						break;
					}
					goto IL_0cda;
				case 56:
					if (7 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_043f;
				case 63:
					if (6 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_07c8;
				case 51:
					value._name = text;
					goto IL_03ce;
				case 58:
					if (value != null)
					{
						goto IL_07bc;
					}
					goto IL_0bd1;
				case 13:
					value = new CheckCharacterStatusNode();
					num = (MemoryPackSerializer.release ? 60 : 65);
					break;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					position = value.Position;
					characterIP = value.CharacterIP;
					statusIds = value.StatusIds;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckCharacterStatusNode.EPositionSelection>(out *(CheckCharacterStatusNode.EPositionSelection*)((UIntPtr)(&position)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, bool>?*)((UIntPtr)(&statusIds)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_07bc;
				case 15:
					if (5 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0afd;
				case 24:
					value._ID = iD;
					goto IL_0afd;
				case 22:
					value._tag = text2;
					goto IL_05c9;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_055b;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != 10)
					{
					}
					goto IL_0cda;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 62;
						break;
					}
					goto IL_0cda;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 39 : 27);
					}
					else
					{
						num = 42;
					}
					break;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_07c8;
				case 42:
					value = null;
					return;
				case 61:
					value._grouptag = grouptag;
					goto IL_0361;
				case 53:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					position = value.Position;
					characterIP = value.CharacterIP;
					statusIds = value.StatusIds;
					num3 = value.nodeIndex;
					goto IL_0739;
				case 64:
					if (8 <= b2)
					{
						num = 75;
						break;
					}
					goto IL_077c;
				case 44:
					if (10 <= b2)
					{
						num = 21;
						break;
					}
					return;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 37;
						break;
					}
					goto IL_0cda;
				case 62:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 49;
						break;
					}
					goto IL_0cda;
				case 43:
					if (9 <= b2)
					{
						num = 31;
						break;
					}
					goto IL_0c3a;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckCharacterStatusNode.EPositionSelection>(out *(CheckCharacterStatusNode.EPositionSelection*)((UIntPtr)(&position)));
					if (b2 != 7)
					{
						num = 46;
						break;
					}
					goto IL_0cda;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckCharacterStatusNode.EPositionSelection, IPCharacterEnum>(out *(CheckCharacterStatusNode.EPositionSelection*)((UIntPtr)(&position)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					statusIds = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0bd1;
				case 8:
					if (6 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_055b;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 2;
						break;
					}
					goto IL_03da;
				case 73:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Position = position;
					value.CharacterIP = characterIP;
					value.StatusIds = statusIds;
					value.nodeIndex = num3;
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 10;
					goto IL_0cda;
				case 19:
					if (3 <= b2)
					{
						num = 61;
						break;
					}
					goto IL_0361;
				case 72:
					value._name = text;
					goto IL_0945;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 32;
						break;
					}
					goto IL_0cda;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 22;
						break;
					}
					goto IL_05c9;
				case 60:
					if ((1) <= b2)
					{
						num = 35;
						break;
					}
					goto IL_0383;
				case 27:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0ce6;
				case 33:
					if (7 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_023a;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 66;
						break;
					}
					goto IL_0cda;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckCharacterStatusNode)), ((b)), ((b2)));
					return;
				case 2:
					value._tag = text2;
					goto IL_03da;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b2 != 8)
					{
						num = 45;
						break;
					}
					goto IL_0cda;
				case 39:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0ce6;
				case 74:
					value.StatusIds = statusIds;
					goto IL_0788;
				case 70:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 55;
						break;
					}
					goto IL_0cda;
				case 65:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_05ec;
				case 41:
					value.nodeIndex = num3;
					return;
				case 21:
					value.nodeIndex = num3;
					return;
				case 4:
					value._grouptag = grouptag;
					goto IL_03f6;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckCharacterStatusNode.EPositionSelection>(out *(CheckCharacterStatusNode.EPositionSelection*)((UIntPtr)(&position)));
					if (b2 != 7)
					{
						num = 23;
						break;
					}
					goto IL_0cda;
				case 30:
					value.Position = position;
					goto IL_043f;
				case 16:
					num = ((b2 > b) ? 20 : 29);
					break;
				case 40:
					if (2 <= b2)
					{
						num = 72;
						break;
					}
					goto IL_0945;
				case 12:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					position = (EPositionSelection)(0);
					characterIP = (IPCharacterEnum)(0);
					statusIds = null;
					num3 = 0;
					goto IL_0739;
				case 26:
					value.Position = position;
					goto IL_023a;
				case 25:
					if (2 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_03ce;
				case 14:
					value._UID = uID;
					goto IL_05ec;
				case 57:
					if (5 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_09af;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b2 != 8)
					{
						num = 28;
						break;
					}
					goto IL_0cda;
				case 10:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 9 : 16);
						break;
					}
					IL_07bc:
					num = 73;
					break;
					IL_0bd1:
					num = 13;
					break;
					IL_03ce:
					num = 0;
					break;
					IL_07c8:
					num = 56;
					break;
					IL_05ec:
					num = 40;
					break;
					IL_09af:
					num = 63;
					break;
					IL_043f:
					num = 64;
					break;
					IL_023a:
					num = 47;
					break;
					IL_0ce6:
					num2 = num4;
					num = 10;
					break;
					IL_0383:
					num = 25;
					break;
					IL_0945:
					num = 19;
					break;
					IL_0c3a:
					num = 68;
					break;
					IL_03da:
					num = 15;
					break;
					IL_0cda:
					num = 58;
					break;
					IL_0739:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 59);
						break;
					}
					goto IL_0cda;
					IL_0ad9:
					num = 43;
					break;
					IL_0788:
					num = 44;
					break;
					IL_0361:
					num = 1;
					break;
					IL_077c:
					num = 71;
					break;
					IL_03f6:
					num = 36;
					break;
					IL_055b:
					num = 33;
					break;
					IL_05c9:
					num = 57;
					break;
					IL_0afd:
					num = 8;
					break;
				}
			}
		}
	}
}
