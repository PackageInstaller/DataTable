namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("角色养成数据节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CharacterCultivationDataNode : AGlobalScriptBase, IMemoryPackable<CharacterCultivationDataNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CharacterCultivationDataNodeFormatter : MemoryPackFormatter<CharacterCultivationDataNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterCultivationDataNode value)
			{
				CharacterCultivationDataNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterCultivationDataNode value)
			{
				CharacterCultivationDataNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("dataType")]
		[Game.Base.UniScript.CanvasCore.Design.Name("数据类型", 0)]
		[MemoryPackOrder(1)]
		public ECultivationDataType DataType = (ECultivationDataType)(1);

		[fsSerializeAs("selectionType1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色1选择方式", 0)]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public ECharacterSelectionType SelectionType1 = (ECharacterSelectionType)ExprUtility.Xor((-2097817526), (-2097817525));

		[fsSerializeAs("position1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色1站位", 0)]
		[MemoryPackOrder(3)]
		[HideInInspector]
		public Position Position1;

		[fsSerializeAs("characterIP1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色1ID", 0)]
		[MemoryPackOrder(4)]
		[HideInInspector]
		public IPCharacterEnum CharacterIP1;

		[fsSerializeAs("selectionType2")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色2选择方式", 0)]
		[MemoryPackOrder(5)]
		[HideInInspector]
		public ECharacterSelectionType SelectionType2 = (ECharacterSelectionType)(1);

		[fsSerializeAs("position2")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色2站位", 0)]
		[MemoryPackOrder(6)]
		[HideInInspector]
		public Position Position2;

		[fsSerializeAs("characterIP2")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色2ID", 0)]
		[MemoryPackOrder(7)]
		[HideInInspector]
		public IPCharacterEnum CharacterIP2;

		static CharacterCultivationDataNode()
		{
			CharacterCultivationDataNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_894_default;
			__obf_state_894_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Position>())
				{
					goto __obf_state_894_7;
				}
				goto IL_0067;
			__obf_state_894_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_894_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterCultivationDataNode[]>)(new ArrayFormatter<CharacterCultivationDataNode>()));
				goto IL_00a7;
			__obf_state_894_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_01b2;
			__obf_state_894_10:
				if (!MemoryPackFormatterProvider.IsRegistered<ECharacterSelectionType>())
				{
					goto __obf_state_894_13;
				}
				goto IL_01bd;
			__obf_state_894_9:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterCultivationDataNode[]>())
				{
					goto __obf_state_894_8;
				}
				goto IL_00a7;
			__obf_state_894_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterCultivationDataNode>)(new CharacterCultivationDataNodeFormatter()));
				goto IL_0167;
			__obf_state_894_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_894_11;
				}
				goto IL_01b2;
			__obf_state_894_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECultivationDataType>)(new UnmanagedFormatter<ECultivationDataType>()));
				goto IL_019c;
			__obf_state_894_6:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_894_3;
				}
				return;
			__obf_state_894_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ECultivationDataType>())
				{
					goto __obf_state_894_12;
				}
				goto IL_019c;
			__obf_state_894_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Position>)(new UnmanagedFormatter<Position>()));
				goto IL_0067;
			__obf_state_894_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECharacterSelectionType>)(new UnmanagedFormatter<ECharacterSelectionType>()));
				goto IL_01bd;
			__obf_state_894_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CharacterCultivationDataNode>())
					{
						goto __obf_state_894_2;
					}
					goto IL_0167;
				}
			IL_01b2:
				goto __obf_state_894_5;
			IL_00a7:
				goto __obf_state_894_1;
			IL_019c:
				goto __obf_state_894_10;
			IL_0167:
				goto __obf_state_894_9;
			IL_0067:
				goto __obf_state_894_6;
			IL_01bd:
				goto __obf_state_894_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterCultivationDataNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (14) : ExprUtility.Add((1343776737), (-1343776723)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.DataType, in value.SelectionType1, in value.Position1, in value.CharacterIP1, in value.SelectionType2, in value.Position2, in value.CharacterIP2, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterCultivationDataNode? value)
		{
			int num = 32;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			ECultivationDataType dataType = default;
			ECharacterSelectionType selectionType2 = default;
			Position position = default;
			IPCharacterEnum characterIP = default;
			ECharacterSelectionType selectionType = default;
			Position position2 = default;
			IPCharacterEnum characterIP2 = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 77:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.DataType = dataType;
					value.SelectionType1 = selectionType2;
					value.Position1 = position;
					value.CharacterIP1 = characterIP;
					value.SelectionType2 = selectionType;
					value.Position2 = position2;
					value.CharacterIP2 = characterIP2;
					value.nodeIndex = num2;
					return;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 14)
					{
					}
					goto IL_0cb9;
				case 27:
					value._UID = uID;
					goto IL_0c9f;
				case 88:
					num = ((value != null) ? 64 : 10);
					break;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 14;
					goto IL_0cb9;
				case 91:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_040a;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0cb9;
				case 37:
					if (11 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0237;
				case 75:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					goto IL_047c;
				case 56:
					num = ((b > b2) ? 13 : 79);
					break;
				case 17:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_09cd;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP2)));
					if (b != 13)
					{
						num = 67;
						break;
					}
					goto IL_0cb9;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 92;
						break;
					}
					goto IL_0cb9;
				case 65:
					value._ID = iD;
					goto IL_0c4b;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterSelectionType>(out *(ECharacterSelectionType*)((UIntPtr)(&selectionType2)));
					if (b != 8)
					{
						num = 78;
						break;
					}
					goto IL_0cb9;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 10)
					{
						num = 94;
						break;
					}
					goto IL_0cb9;
				case 82:
					value._inputPortValues = inputPortValues;
					goto IL_0dd9;
				case 29:
					if (value != null)
					{
						goto IL_09e5;
					}
					goto IL_0bcd;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterSelectionType>(out *(ECharacterSelectionType*)((UIntPtr)(&selectionType2)));
					if (b != 8)
					{
						num = 43;
						break;
					}
					goto IL_0cb9;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dataType = value.DataType;
					selectionType2 = value.SelectionType1;
					position = value.Position1;
					characterIP = value.CharacterIP1;
					selectionType = value.SelectionType2;
					position2 = value.Position2;
					characterIP2 = value.CharacterIP2;
					num2 = value.nodeIndex;
					goto IL_08f5;
				case 9:
					value = new CharacterCultivationDataNode();
					num = (MemoryPackSerializer.release ? 91 : 33);
					break;
				case 64:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dataType = value.DataType;
					selectionType2 = value.SelectionType1;
					position = value.Position1;
					characterIP = value.CharacterIP1;
					selectionType = value.SelectionType2;
					position2 = value.Position2;
					characterIP2 = value.CharacterIP2;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationDataType>(out *(ECultivationDataType*)((UIntPtr)(&dataType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterSelectionType>(out *(ECharacterSelectionType*)((UIntPtr)(&selectionType2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterSelectionType>(out *(ECharacterSelectionType*)((UIntPtr)(&selectionType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_09e5;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP2)));
					if (b != 13)
					{
						num = 53;
						break;
					}
					goto IL_0cb9;
				case 51:
					if ((12) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0f0e;
				case 85:
					value.SelectionType1 = selectionType2;
					goto IL_0b95;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 62;
						break;
					}
					goto IL_0cb9;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterSelectionType>(out *(ECharacterSelectionType*)((UIntPtr)(&selectionType)));
					if (b != 11)
					{
						num = 24;
						break;
					}
					goto IL_0cb9;
				case 96:
					if (13 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0305;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0c9f;
				case 80:
					value._name = text2;
					goto IL_0875;
				case 1:
					value._grouptag = grouptag;
					goto IL_10b6;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 10)
					{
						num = 12;
						break;
					}
					goto IL_0cb9;
				case 62:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 95;
						break;
					}
					goto IL_0cb9;
				case 30:
					value.CharacterIP1 = characterIP;
					goto IL_0f1a;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 97;
						break;
					}
					goto IL_0cb9;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 58;
						break;
					}
					goto IL_0cb9;
				case 89:
					value._tag = text;
					goto IL_0d7f;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationDataType>(out *(ECultivationDataType*)((UIntPtr)(&dataType)));
					if (b != 7)
					{
						num = 71;
						break;
					}
					goto IL_0cb9;
				case 14:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_10b6;
				case 95:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0cb9;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterCultivationDataNode)), ((b2)), ((b)));
					return;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationDataType>(out *(ECultivationDataType*)((UIntPtr)(&dataType)));
					if (b != 7)
					{
						num = 98;
						break;
					}
					goto IL_0cb9;
				case 38:
					value.SelectionType2 = selectionType;
					goto IL_03cc;
				case 3:
					value.DataType = dataType;
					goto IL_047c;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 0;
						break;
					}
					goto IL_0cb9;
				case 55:
					if (10 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0c63;
				case 57:
					value.Position2 = position2;
					goto IL_10d8;
				case 61:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0b0b;
				case 86:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 89;
						break;
					}
					goto IL_0d7f;
				case 81:
					value._ID = iD;
					goto IL_0d53;
				case 60:
					value.CharacterIP1 = characterIP;
					goto IL_0c63;
				case 63:
					if (2 <= b)
					{
						num = 68;
						break;
					}
					goto IL_081a;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationDataType, ECharacterSelectionType, Position, IPCharacterEnum, ECharacterSelectionType, Position, IPCharacterEnum, int>(out *(ECultivationDataType*)((UIntPtr)(&dataType)), out *(ECharacterSelectionType*)((UIntPtr)(&selectionType2)), out *(Position*)((UIntPtr)(&position)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP)), out *(ECharacterSelectionType*)((UIntPtr)(&selectionType)), out *(Position*)((UIntPtr)(&position2)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP2)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0bcd;
				case 58:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0cb9;
				case 90:
					value.CharacterIP2 = characterIP2;
					goto IL_10aa;
				case 28:
					if (14 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 48:
					if (13 <= b)
					{
						num = 90;
						break;
					}
					goto IL_10aa;
				case 52:
					value.Position1 = position;
					goto IL_09c1;
				case 21:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 2 : 41);
					}
					else
					{
						num = 70;
					}
					break;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position2)));
					if (b != (12))
					{
						num = 66;
						break;
					}
					goto IL_0cb9;
				case 70:
					value = null;
					return;
				case 18:
					value.SelectionType2 = selectionType;
					goto IL_0237;
				case 73:
					if (9 <= b)
					{
						num = 52;
						break;
					}
					goto IL_09c1;
				case 76:
					value._tag = text;
					goto IL_01af;
				case 7:
					value.DataType = dataType;
					goto IL_0d1e;
				case 40:
					value.SelectionType1 = selectionType2;
					goto IL_0362;
				case 31:
					value.Position2 = position2;
					goto IL_0f0e;
				case 8:
					value.Position1 = position;
					goto IL_0e67;
				case 93:
					if (10 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0f1a;
				case 11:
					if (6 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0dd9;
				case 39:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0d1e;
				case 50:
					value.CharacterIP2 = characterIP2;
					goto IL_0305;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 5;
						break;
					}
					goto IL_0cb9;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterSelectionType>(out *(ECharacterSelectionType*)((UIntPtr)(&selectionType)));
					if (b != 11)
					{
						num = 59;
						break;
					}
					goto IL_0cb9;
				case 15:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0c4b;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0cb9;
				case 41:
					num4 = 14;
					goto IL_116b;
				case 79:
					num = ((value != null) ? 25 : 99);
					break;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_09cd;
				case 26:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_10d8;
				case 68:
					value._name = text2;
					goto IL_081a;
				case 19:
					if (11 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03cc;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 72;
						break;
					}
					goto IL_0cb9;
				case 35:
					if (5 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0d53;
				case 54:
					if (2 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0875;
				case 83:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 76;
						break;
					}
					goto IL_01af;
				case 99:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					dataType = (ECultivationDataType)(0);
					selectionType2 = (ECharacterSelectionType)(0);
					position = (Position)(0);
					characterIP = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					selectionType = (ECharacterSelectionType)ExprUtility.Multiply((-1691519837), (0));
					position2 = (Position)ExprUtility.Multiply((-1691519837), (0));
					characterIP2 = (IPCharacterEnum)(0);
					num2 = 0;
					goto IL_08f5;
				case 42:
					if (9 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0e67;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 87;
						break;
					}
					goto IL_0cb9;
				case 2:
					num4 = 14;
					goto IL_116b;
				case 84:
					b2 = (byte)num3;
					num = ((b != b2) ? 56 : 88);
					break;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 74;
						break;
					}
					goto IL_0cb9;
				case 16:
					if (8 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0b95;
				case 36:
					if (14 <= b)
					{
						num = 69;
						break;
					}
					return;
				case 69:
					value.nodeIndex = num2;
					return;
				case 47:
					if (8 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0362;
				case 23:
					value._UID = uID;
					goto IL_040a;
				case 44:
					value._grouptag = grouptag;
					goto IL_0b0b;
				case 6:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 34;
							break;
						}
						goto IL_0cb9;
					}
					IL_10b6:
					num = 86;
					break;
					IL_0875:
					num = 61;
					break;
					IL_09cd:
					num = 39;
					break;
					IL_0305:
					num = 36;
					break;
					IL_0b95:
					num = 73;
					break;
					IL_0cb9:
					num = 29;
					break;
					IL_0f0e:
					num = 96;
					break;
					IL_116b:
					num3 = num4;
					num = 84;
					break;
					IL_047c:
					num = 47;
					break;
					IL_0e67:
					num = 55;
					break;
					IL_0362:
					num = 42;
					break;
					IL_0d1e:
					num = 16;
					break;
					IL_01af:
					num = 35;
					break;
					IL_08f5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 45);
						break;
					}
					goto IL_0cb9;
					IL_0237:
					num = 26;
					break;
					IL_09c1:
					num = 93;
					break;
					IL_09e5:
					num = 77;
					break;
					IL_10aa:
					num = 28;
					break;
					IL_0bcd:
					num = 9;
					break;
					IL_081a:
					num = 14;
					break;
					IL_0d53:
					num = 17;
					break;
					IL_0dd9:
					num = 75;
					break;
					IL_0b0b:
					num = 83;
					break;
					IL_10d8:
					num = 48;
					break;
					IL_0c9f:
					num = 63;
					break;
					IL_0c63:
					num = 19;
					break;
					IL_03cc:
					num = 51;
					break;
					IL_0c4b:
					num = 11;
					break;
					IL_0d7f:
					num = 15;
					break;
					IL_0f1a:
					num = 37;
					break;
					IL_040a:
					num = 54;
					break;
				}
			}
		}
	}
}
