namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("检查角色在队状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CheckCharacterInTeamStatusNode : TriggerNode, IMemoryPackable<CheckCharacterInTeamStatusNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CheckCharacterInTeamStatusNodeFormatter : MemoryPackFormatter<CheckCharacterInTeamStatusNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckCharacterInTeamStatusNode value)
			{
				CheckCharacterInTeamStatusNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckCharacterInTeamStatusNode value)
			{
				CheckCharacterInTeamStatusNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput normalOutput;

		[NonSerialized]
		public FlowOutput leaveOutput;

		[NonSerialized]
		public FlowOutput substituteOutput;

		[NonSerialized]
		public FlowOutput otherOutput;

		[fsSerializeAs("position")]
		[HideInInspector]
		[MemoryPackOrder(1)]
		public Position Position;

		[fsSerializeAs("characterIP")]
		[HideInInspector]
		[MemoryPackOrder(2)]
		public IPCharacterEnum CharacterIP;

		static CheckCharacterInTeamStatusNode()
		{
			CheckCharacterInTeamStatusNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_896_default;
			__obf_state_896_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_896_9;
				}
				goto IL_00a9;
			__obf_state_896_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckCharacterInTeamStatusNode[]>)(new ArrayFormatter<CheckCharacterInTeamStatusNode>()));
				goto IL_0124;
			__obf_state_896_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00a9;
			__obf_state_896_6:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_896_3;
				}
				return;
			__obf_state_896_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckCharacterInTeamStatusNode>)(new CheckCharacterInTeamStatusNodeFormatter()));
				goto IL_0047;
			__obf_state_896_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckCharacterInTeamStatusNode>())
				{
					goto __obf_state_896_7;
				}
				goto IL_0047;
			__obf_state_896_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_896_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckCharacterInTeamStatusNode[]>())
				{
					goto __obf_state_896_0;
				}
				goto IL_0124;
			__obf_state_896_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Position>)(new UnmanagedFormatter<Position>()));
				goto IL_013a;
			__obf_state_896_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Position>())
					{
						goto __obf_state_896_8;
					}
					goto IL_013a;
				}
			IL_013a:
				goto __obf_state_896_6;
			IL_0124:
				goto __obf_state_896_2;
			IL_0047:
				goto __obf_state_896_4;
			IL_00a9:
				goto __obf_state_896_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckCharacterInTeamStatusNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.Position, in value.CharacterIP, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckCharacterInTeamStatusNode? value)
		{
			int num = 41;
			byte b = default;
			IPCharacterEnum characterIP = default;
			Dictionary<string, object> inputPortValues = default;
			Position position = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_09ff;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_085d;
				case 32:
					value = new CheckCharacterInTeamStatusNode();
					num = ((!MemoryPackSerializer.release) ? 20 : 63);
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 8)
					{
						num = 45;
						break;
					}
					goto IL_085d;
				case 66:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0394;
				case 35:
					value._UID = uID;
					goto IL_06e6;
				case 21:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0417;
				case 5:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_05a3;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_09ff;
				case 0:
					value.Position = position;
					goto IL_05a3;
				case 56:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0444;
				case 11:
					value._grouptag = grouptag;
					goto IL_012f;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_085d;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_085d;
				case 4:
					if (9 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 9:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_063d;
				case 59:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 54);
					break;
				case 43:
					if (value == null)
					{
						goto IL_0212;
					}
					goto IL_03ff;
				case 38:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_06da;
				case 54:
					num = ((b > b2) ? 61 : 18);
					break;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 22;
						break;
					}
					goto IL_085d;
				case 67:
					value._tag = text;
					goto IL_0649;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_085d;
				case 47:
					value = null;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_085d;
				case 19:
					value.Position = position;
					goto IL_0394;
				case 40:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0316;
				case 58:
					value._tag = text;
					goto IL_063d;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_085d;
				case 65:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0821;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_085d;
				case 6:
					value._ID = iD;
					goto IL_053f;
				case 44:
					value._UID = uID;
					goto IL_0123;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_085d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 47;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 59;
					break;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_085d;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_085d;
				case 60:
					value._name = text2;
					goto IL_06da;
				case 16:
					value.CharacterIP = characterIP;
					goto IL_0417;
				case 15:
					value.CharacterIP = characterIP;
					goto IL_036f;
				case 57:
					value._ID = iD;
					goto IL_0316;
				case 2:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Position = position;
					value.CharacterIP = characterIP;
					value.nodeIndex = num2;
					return;
				case 8:
					if (9 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_085d;
				case 18:
					num = ((value == null) ? 64 : 3);
					break;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position, IPCharacterEnum, int>(out *(Position*)((UIntPtr)(&position)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0212;
				case 50:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_012f;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_085d;
				case 26:
					value.nodeIndex = num2;
					return;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_0821;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 8)
					{
						num = 17;
						break;
					}
					goto IL_085d;
				case 13:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_053f;
				case 42:
					value._name = text2;
					goto IL_02b0;
				case 64:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					position = (Position)(0);
					characterIP = (IPCharacterEnum)(0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_069b;
				case 14:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					position = value.Position;
					characterIP = value.CharacterIP;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03ff;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_085d;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_085d;
				case 33:
					value.nodeIndex = num2;
					return;
				case 24:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_02b0;
				case 12:
					num = ((value != null) ? 14 : 29);
					break;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0123;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_085d;
				case 62:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_036f;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					position = value.Position;
					characterIP = value.CharacterIP;
					num2 = value.nodeIndex;
					goto IL_069b;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckCharacterInTeamStatusNode)), ((b2)), ((b)));
					return;
				case 39:
					if (4 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0649;
				case 55:
					value._grouptag = grouptag;
					goto IL_0444;
				case 63:
					{
						if ((1) <= b)
						{
							num = 35;
							break;
						}
						goto IL_06e6;
					}
					IL_0417:
					num = 4;
					break;
					IL_06da:
					num = 50;
					break;
					IL_069b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 36);
						break;
					}
					goto IL_085d;
					IL_03ff:
					num = 2;
					break;
					IL_0212:
					num = 32;
					break;
					IL_02b0:
					num = 56;
					break;
					IL_06e6:
					num = 38;
					break;
					IL_063d:
					num = 13;
					break;
					IL_0394:
					num = 21;
					break;
					IL_036f:
					num = 8;
					break;
					IL_09ff:
					num = 66;
					break;
					IL_012f:
					num = 39;
					break;
					IL_0444:
					num = 9;
					break;
					IL_0123:
					num = 24;
					break;
					IL_053f:
					num = 65;
					break;
					IL_0821:
					num = 5;
					break;
					IL_085d:
					num = 43;
					break;
					IL_0316:
					num = 27;
					break;
					IL_05a3:
					num = 62;
					break;
					IL_0649:
					num = 40;
					break;
				}
			}
		}
	}
}
