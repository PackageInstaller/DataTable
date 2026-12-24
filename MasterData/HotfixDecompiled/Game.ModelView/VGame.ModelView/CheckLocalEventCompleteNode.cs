namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("检查本地事件完成", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CheckLocalEventCompleteNode : TriggerNode, IMemoryPackable<CheckLocalEventCompleteNode>, IMemoryPackFormatterRegister
	{
		public enum ECharacterMatchMode
		{
			Single,
			Any,
			All
		}

		[MemoryPack.Internal.Preserve]
		private sealed class CheckLocalEventCompleteNodeFormatter : MemoryPackFormatter<CheckLocalEventCompleteNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckLocalEventCompleteNode value)
			{
				CheckLocalEventCompleteNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckLocalEventCompleteNode value)
			{
				CheckLocalEventCompleteNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput completeOutput;

		[NonSerialized]
		public FlowOutput incompleteOutput;

		[fsSerializeAs("characterIP")]
		[HideInInspector]
		[MemoryPackOrder(1)]
		public IPCharacterEnum CharacterIP;

		[fsSerializeAs("matchMode")]
		[HideInInspector]
		[MemoryPackOrder(2)]
		public ECharacterMatchMode MatchMode;

		static CheckLocalEventCompleteNode()
		{
			CheckLocalEventCompleteNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_898_default;
			__obf_state_898_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckLocalEventCompleteNode>())
				{
					goto __obf_state_898_4;
				}
				goto IL_003e;
			__obf_state_898_9:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckLocalEventCompleteNode[]>())
				{
					goto __obf_state_898_5;
				}
				goto IL_0036;
			__obf_state_898_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_0097;
			__obf_state_898_3:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_898_6;
				}
				goto IL_0097;
			__obf_state_898_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckLocalEventCompleteNode[]>)(new ArrayFormatter<CheckLocalEventCompleteNode>()));
				goto IL_0036;
			__obf_state_898_8:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckLocalEventCompleteNode.ECharacterMatchMode>())
				{
					goto __obf_state_898_0;
				}
				return;
			__obf_state_898_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_008c;
			__obf_state_898_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckLocalEventCompleteNode>)(new CheckLocalEventCompleteNodeFormatter()));
				goto IL_003e;
			__obf_state_898_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_898_2;
				}
				goto IL_008c;
			__obf_state_898_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckLocalEventCompleteNode.ECharacterMatchMode>)(new UnmanagedFormatter<ECharacterMatchMode>()));
					return;
				}
			IL_003e:
				goto __obf_state_898_9;
			IL_008c:
				goto __obf_state_898_3;
			IL_0036:
				goto __obf_state_898_7;
			IL_0097:
				goto __obf_state_898_8;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckLocalEventCompleteNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.CharacterIP, in value.MatchMode, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckLocalEventCompleteNode? value)
		{
			int num = 9;
			byte b = default;
			ECharacterMatchMode matchMode = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			IPCharacterEnum characterIP = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0611;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckLocalEventCompleteNode.ECharacterMatchMode>(out *(CheckLocalEventCompleteNode.ECharacterMatchMode*)((UIntPtr)(&matchMode)));
					if (b != 8)
					{
						num = 42;
						break;
					}
					goto IL_090e;
				case 10:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_08dc;
				case 40:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0451;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_090e;
				case 5:
					value._ID = iD;
					goto IL_08dc;
				case 67:
					if (8 <= b)
					{
						num = 65;
						break;
					}
					goto IL_05c4;
				case 7:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0968;
				case 39:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					characterIP = value.CharacterIP;
					matchMode = value.MatchMode;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckLocalEventCompleteNode.ECharacterMatchMode>(out *(CheckLocalEventCompleteNode.ECharacterMatchMode*)((UIntPtr)(&matchMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04f9;
				case 14:
					value._tag = text2;
					goto IL_0521;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_090e;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0505;
				case 59:
					num = ((value == null) ? 13 : 39);
					break;
				case 44:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0821;
				case 4:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_091a;
				case 17:
					value = new CheckLocalEventCompleteNode();
					num = (MemoryPackSerializer.release ? 21 : 11);
					break;
				case 24:
					value._ID = iD;
					goto IL_0952;
				case 45:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					characterIP = value.CharacterIP;
					matchMode = value.MatchMode;
					num2 = value.nodeIndex;
					goto IL_0313;
				case 62:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0b5c;
				case 66:
					value = null;
					return;
				case 54:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0952;
				case 22:
					num = ((b <= b2) ? 47 : 53);
					break;
				case 47:
					num = ((value == null) ? 41 : 45);
					break;
				case 12:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0b50;
				case 32:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 55:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0439;
				case 18:
					if (value != null)
					{
						goto IL_04f9;
					}
					goto IL_0543;
				case 50:
					value._UID = uID;
					goto IL_0611;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckLocalEventCompleteNode)), ((b2)), ((b)));
					return;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_091a;
				case 57:
					value.nodeIndex = num2;
					return;
				case 35:
					value.nodeIndex = num2;
					return;
				case 28:
					value._UID = uID;
					goto IL_0505;
				case 37:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0390;
				case 56:
					value._grouptag = grouptag;
					goto IL_0451;
				case 34:
					value.CharacterIP = characterIP;
					goto IL_01e7;
				case 65:
					value.MatchMode = matchMode;
					goto IL_05c4;
				case 19:
					if (9 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 63:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_090e;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 58;
						break;
					}
					goto IL_090e;
				case 3:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CharacterIP = characterIP;
					value.MatchMode = matchMode;
					value.nodeIndex = num2;
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_090e;
				case 0:
					value._grouptag = grouptag;
					goto IL_0b50;
				case 64:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_090e;
				case 26:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01e7;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_090e;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 33;
						break;
					}
					goto IL_090e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 61;
					}
					else
					{
						num = 66;
					}
					break;
				case 49:
					value._name = text;
					goto IL_0439;
				case 61:
					b2 = (byte)num3;
					num = ((b == b2) ? 59 : 22);
					break;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 64;
						break;
					}
					goto IL_090e;
				case 2:
					value._tag = text2;
					goto IL_0b5c;
				case 25:
					value.CharacterIP = characterIP;
					goto IL_0821;
				case 31:
					value.MatchMode = matchMode;
					goto IL_07b4;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0390;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_090e;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_090e;
				case 60:
					value._name = text;
					goto IL_0968;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_090e;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum, CheckLocalEventCompleteNode.ECharacterMatchMode, int>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)), out *(CheckLocalEventCompleteNode.ECharacterMatchMode*)((UIntPtr)(&matchMode)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0543;
				case 20:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0521;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_090e;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_090e;
				case 43:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_07b4;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_090e;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_090e;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					characterIP = (IPCharacterEnum)(0);
					matchMode = (ECharacterMatchMode)(0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0313;
				case 23:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CheckLocalEventCompleteNode.ECharacterMatchMode>(out *(CheckLocalEventCompleteNode.ECharacterMatchMode*)((UIntPtr)(&matchMode)));
						if (b != 8)
						{
							num = 52;
							break;
						}
						goto IL_090e;
					}
					IL_0968:
					num = 12;
					break;
					IL_0b5c:
					num = 54;
					break;
					IL_0313:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 63 : 30);
						break;
					}
					goto IL_090e;
					IL_05c4:
					num = 32;
					break;
					IL_07b4:
					num = 19;
					break;
					IL_0952:
					num = 4;
					break;
					IL_091a:
					num = 26;
					break;
					IL_0611:
					num = 55;
					break;
					IL_0821:
					num = 67;
					break;
					IL_090e:
					num = 18;
					break;
					IL_0451:
					num = 20;
					break;
					IL_01e7:
					num = 43;
					break;
					IL_0505:
					num = 7;
					break;
					IL_0390:
					num = 44;
					break;
					IL_0543:
					num = 17;
					break;
					IL_0439:
					num = 40;
					break;
					IL_0b50:
					num = 62;
					break;
					IL_0521:
					num = 10;
					break;
					IL_04f9:
					num = 3;
					break;
					IL_08dc:
					num = 37;
					break;
				}
			}
		}
	}
}
