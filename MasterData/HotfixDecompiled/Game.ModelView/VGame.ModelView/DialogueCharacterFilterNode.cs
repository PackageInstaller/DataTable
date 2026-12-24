namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("角色过滤", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("006400", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DialogueCharacterFilterNode : TriggerNode, IMemoryPackable<DialogueCharacterFilterNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DialogueCharacterFilterNodeFormatter : MemoryPackFormatter<DialogueCharacterFilterNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DialogueCharacterFilterNode value)
			{
				DialogueCharacterFilterNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DialogueCharacterFilterNode value)
			{
				DialogueCharacterFilterNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public List<FlowOutput> outSelectionFlows;

		public Flow cachedFlow;

		[fsSerializeAs("slotID")]
		[MemoryPackOrder(0)]
		[HideInInspector]
		public int slotID = 1;

		[fsSerializeAs("characters")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色分支", 0)]
		public List<IPCharacterEnum> characterBranches = new List<IPCharacterEnum>();

		[fsSerializeAs("slot")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public ECharacterFilterSlot slot = (ECharacterFilterSlot)-3;

		public ECharacterFilterSlot GetEffectiveSlot()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = slotID - (1);
					if (num2 >= 0)
					{
						num = 0;
						break;
					}
					goto IL_0045;
				default:
					num = ((slot == (ECharacterFilterSlot)-3) ? 3 : 2);
					break;
				case 0:
					if (num2 <= 3)
					{
						return (ECharacterFilterSlot)num2;
					}
					goto IL_0045;
				case 2:
					return slot;
				case 1:
					{
						return (ECharacterFilterSlot)(-2);
					}
					IL_0045:
					num = 1;
					break;
				}
			}
		}

		public static bool IsValidRoleBranch(IPCharacterEnum role)
		{
			int num = ((role != IPCharacterEnum.None) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((role == (IPCharacterEnum)-1) ? 2 : 1);
					break;
				case 1:
					return Enum.IsDefined(typeof(IPCharacterEnum), role);
				}
			}
		}

		public static bool IsValidSlot(ECharacterFilterSlot s)
		{
						goto __obf_state_930_default;
			__obf_state_930_default:
				if (s != (ECharacterFilterSlot)-1 && s != ECharacterFilterSlot.Mate0)
				{
					goto __obf_state_930_4;
				}
				goto IL_0022;
			__obf_state_930_4:
				if (s != (ECharacterFilterSlot)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_930_1;
				}
				goto IL_0022;
			__obf_state_930_2:
				return s == (ECharacterFilterSlot)3;
			__obf_state_930_1:
				if (s != (ECharacterFilterSlot)2)
				{
					goto __obf_state_930_2;
				}
				goto IL_0022;
			__obf_state_930_0:
				{
					return (byte)(1) != 0;
				}
			IL_0022:
				goto __obf_state_930_0;


		}

		static DialogueCharacterFilterNode()
		{
			DialogueCharacterFilterNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_931_default;
			__obf_state_931_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DialogueCharacterFilterNode>())
				{
					goto __obf_state_931_5;
				}
				goto IL_0134;
			__obf_state_931_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DialogueCharacterFilterNode[]>)(new ArrayFormatter<DialogueCharacterFilterNode>()));
				goto IL_006a;
			__obf_state_931_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECharacterFilterSlot>)(new UnmanagedFormatter<ECharacterFilterSlot>()));
				return;
			__obf_state_931_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ECharacterFilterSlot>())
				{
					goto __obf_state_931_2;
				}
				return;
			__obf_state_931_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DialogueCharacterFilterNode>)(new DialogueCharacterFilterNodeFormatter()));
				goto IL_0134;
			__obf_state_931_11:
				if (!MemoryPackFormatterProvider.IsRegistered<DialogueCharacterFilterNode[]>())
				{
					goto __obf_state_931_6;
				}
				goto IL_006a;
			__obf_state_931_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_009f;
			__obf_state_931_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_00aa;
			__obf_state_931_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<IPCharacterEnum>>())
				{
					goto __obf_state_931_10;
				}
				goto IL_017a;
			__obf_state_931_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<IPCharacterEnum>>)(new ListFormatter<IPCharacterEnum>()));
				goto IL_017a;
			__obf_state_931_4:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_931_8;
				}
				goto IL_00aa;
			__obf_state_931_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_931_1;
					}
					goto IL_009f;
				}
			IL_006a:
				goto __obf_state_931_0;
			IL_017a:
				goto __obf_state_931_4;
			IL_00aa:
				goto __obf_state_931_7;
			IL_009f:
				goto __obf_state_931_9;
			IL_0134:
				goto __obf_state_931_11;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DialogueCharacterFilterNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.slotID);
			writer.WriteValue(in value.characterBranches);
			writer.WriteUnmanaged(in value.slot, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DialogueCharacterFilterNode? value)
		{
			int num = 4;
			List<IPCharacterEnum> list = default;
			byte b = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			ECharacterFilterSlot eCharacterFilterSlot = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 41:
					value.characterBranches = list;
					goto IL_0831;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_03c0;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 70;
						break;
					}
					goto IL_03c0;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 55;
						break;
					}
					goto IL_03c0;
				case 45:
					value.nodeIndex = num2;
					return;
				case 13:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0430;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 75;
						break;
					}
					goto IL_03c0;
				case 62:
					value._ID = iD;
					goto IL_0194;
				case 18:
					value.nodeIndex = num2;
					return;
				case 74:
					if (value == null)
					{
						goto IL_043c;
					}
					goto IL_05ea;
				case 14:
					value._ID = iD;
					goto IL_05c2;
				case 20:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_05c2;
				case 60:
					num = ((b > b2) ? 72 : 9);
					break;
				case 66:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_03c0;
				case 32:
					if (4 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0188;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<IPCharacterEnum>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 57;
						break;
					}
					goto IL_03c0;
				case 70:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_03c0;
				case 61:
					value._tag = text2;
					goto IL_0188;
				case 12:
					value._name = text;
					goto IL_01e8;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_03c0;
				case 8:
					value._grouptag = grouptag;
					goto IL_0aff;
				case 58:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.slotID = num3;
					value.characterBranches = list;
					value.slot = eCharacterFilterSlot;
					value.nodeIndex = num2;
					return;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0c4e;
				case 6:
					if (5 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0194;
				case 50:
					num = ((value == null) ? 63 : 38);
					break;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_03c0;
				case 43:
					if (10 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 17:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_083d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 73 : 26);
					}
					else
					{
						num = 44;
					}
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterFilterSlot>(out *(ECharacterFilterSlot*)((UIntPtr)(&eCharacterFilterSlot)));
					if (b != 9)
					{
						num = 33;
						break;
					}
					goto IL_03c0;
				case 35:
					value._UID = uID;
					goto IL_0c4e;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 67;
						break;
					}
					goto IL_03c0;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
					}
					goto IL_03c0;
				case 73:
					num5 = 10;
					goto IL_0cda;
				case 5:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0831;
				case 39:
					if (6 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0342;
				case 9:
					num = ((value != null) ? 1 : 28);
					break;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_0b9a;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.slotID;
					list = value.characterBranches;
					eCharacterFilterSlot = value.slot;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<IPCharacterEnum>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterFilterSlot>(out *(ECharacterFilterSlot*)((UIntPtr)(&eCharacterFilterSlot)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05ea;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_03c0;
				case 53:
					value._tag = text2;
					goto IL_0809;
				case 42:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0aff;
				case 31:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0a19;
				case 65:
					value._inputPortValues = inputPortValues;
					goto IL_0342;
				case 15:
					if (9 <= b)
					{
						num = 23;
						break;
					}
					goto IL_05ce;
				case 68:
					value._UID = uID;
					goto IL_0b9a;
				case 26:
					num5 = 10;
					goto IL_0cda;
				case 72:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DialogueCharacterFilterNode)), ((b2)), ((b)));
					return;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterFilterSlot>(out *(ECharacterFilterSlot*)((UIntPtr)(&eCharacterFilterSlot)));
					if (b != 9)
					{
						num = 34;
						break;
					}
					goto IL_03c0;
				case 28:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					list = null;
					eCharacterFilterSlot = (ECharacterFilterSlot)(0);
					num2 = 0;
					goto IL_0b8f;
				case 22:
					if (7 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0242;
				case 44:
					value = null;
					return;
				case 40:
					value = new DialogueCharacterFilterNode();
					num = (MemoryPackSerializer.release ? 21 : 54);
					break;
				case 69:
					value.slotID = num3;
					goto IL_0242;
				case 75:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 66;
						break;
					}
					goto IL_03c0;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_03c0;
				case 63:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<IPCharacterEnum>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterFilterSlot, int>(out *(ECharacterFilterSlot*)((UIntPtr)(&eCharacterFilterSlot)), out *(int*)((UIntPtr)(&num2)));
					goto IL_043c;
				case 16:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0809;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<IPCharacterEnum>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 7;
						break;
					}
					goto IL_03c0;
				case 3:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_01e8;
				case 30:
					value.slotID = num3;
					goto IL_0602;
				case 23:
					value.slot = eCharacterFilterSlot;
					goto IL_05ce;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_03c0;
				case 49:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0c66;
				case 59:
					b2 = (byte)num4;
					num = ((b == b2) ? 50 : 60);
					break;
				case 37:
					value.slot = eCharacterFilterSlot;
					goto IL_0430;
				case 27:
					value._grouptag = grouptag;
					goto IL_083d;
				case 48:
					value.characterBranches = list;
					goto IL_078e;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ExprUtility.Add((-201418147), (201418157));
					goto IL_03c0;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_0a19;
				case 47:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					goto IL_078e;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.slotID;
					list = value.characterBranches;
					eCharacterFilterSlot = value.slot;
					num2 = value.nodeIndex;
					goto IL_0b8f;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_03c0;
				case 36:
					value._name = text;
					goto IL_0c66;
				case 11:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0602;
				case 51:
					{
						if (ExprUtility.Add((-201418147), (201418157)) <= b)
						{
							num = 18;
							break;
						}
						return;
					}
					IL_078e:
					num = 15;
					break;
					IL_0194:
					num = 39;
					break;
					IL_0c66:
					num = 42;
					break;
					IL_0602:
					num = 47;
					break;
					IL_0c4e:
					num = 49;
					break;
					IL_0aff:
					num = 16;
					break;
					IL_0242:
					num = 5;
					break;
					IL_0b8f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 56 : 24);
						break;
					}
					goto IL_03c0;
					IL_01e8:
					num = 17;
					break;
					IL_0831:
					num = 13;
					break;
					IL_05ce:
					num = 43;
					break;
					IL_0430:
					num = 51;
					break;
					IL_0a19:
					num = 22;
					break;
					IL_0809:
					num = 20;
					break;
					IL_0188:
					num = 6;
					break;
					IL_0b9a:
					num = 3;
					break;
					IL_0342:
					num = 11;
					break;
					IL_03c0:
					num = 74;
					break;
					IL_0cda:
					num4 = num5;
					num = 59;
					break;
					IL_05c2:
					num = 31;
					break;
					IL_05ea:
					num = 58;
					break;
					IL_083d:
					num = 32;
					break;
					IL_043c:
					num = 40;
					break;
				}
			}
		}
	}
}
