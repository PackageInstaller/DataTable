namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("队伍索引切换", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SwitchCharacterSlotNode : TriggerNode, IMemoryPackable<SwitchCharacterSlotNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SwitchCharacterSlotNodeFormatter : MemoryPackFormatter<SwitchCharacterSlotNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchCharacterSlotNode value)
			{
				SwitchCharacterSlotNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchCharacterSlotNode value)
			{
				SwitchCharacterSlotNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("新队伍索引顺序")]
		[Game.Base.UniScript.CanvasCore.Design.Name("新队伍索引顺序", 0)]
		[MemoryPackOrder(1)]
		public List<int> newTeamIndexList = new List<int>
		{
			0,
			1,
			2,
			3
		};

		static SwitchCharacterSlotNode()
		{
			SwitchCharacterSlotNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1023_default;
			__obf_state_1023_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_1023_6;
				}
				return;
			__obf_state_1023_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_1023_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1023_4;
				}
				goto IL_00ea;
			__obf_state_1023_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchCharacterSlotNode>)(new SwitchCharacterSlotNodeFormatter()));
				goto IL_0096;
			__obf_state_1023_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchCharacterSlotNode>())
				{
					goto __obf_state_1023_7;
				}
				goto IL_0096;
			__obf_state_1023_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchCharacterSlotNode[]>())
				{
					goto __obf_state_1023_2;
				}
				goto IL_0080;
			__obf_state_1023_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchCharacterSlotNode[]>)(new ArrayFormatter<SwitchCharacterSlotNode>()));
				goto IL_0080;
			__obf_state_1023_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_00ea;
				}
			IL_00ea:
				goto __obf_state_1023_3;
			IL_0080:
				goto __obf_state_1023_5;
			IL_0096:
				goto __obf_state_1023_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchCharacterSlotNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.newTeamIndexList);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchCharacterSlotNode? value)
		{
			int num = 46;
			byte b = default;
			string grouptag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> list = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string text2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					value._grouptag = grouptag;
					goto IL_0166;
				case 28:
					num = ((value == null) ? 57 : 12);
					break;
				case 58:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_015a;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.newTeamIndexList;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04ae;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 48;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 18;
					break;
				case 39:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_039d;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_03e5;
				case 0:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0172;
				case 20:
					value._ID = iD;
					goto IL_072a;
				case 18:
					b2 = (byte)num3;
					num = ((b != b2) ? 21 : 28);
					break;
				case 10:
					value._ID = iD;
					goto IL_017e;
				case 21:
					num = ((b <= b2) ? 44 : 5);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_03e5;
				case 15:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_072a;
				case 30:
					value._UID = uID;
					goto IL_050e;
				case 55:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0166;
				case 17:
					value.nodeIndex = num2;
					return;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0670;
				case 41:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_02df;
				case 61:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.newTeamIndexList;
					num2 = value.nodeIndex;
					goto IL_076c;
				case 45:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0541;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_03e5;
				case 48:
					value = null;
					return;
				case 1:
					if (8 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_03e5;
				case 14:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_076c;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_03e5;
				case 4:
					value.nodeIndex = num2;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_03e5;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_039d;
				case 42:
					value.newTeamIndexList = list;
					goto IL_08a7;
				case 25:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0606;
				case 7:
					value._name = text;
					goto IL_0172;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_03e5;
				case 60:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_09b8;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_03e5;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_03e5;
				case 43:
					value._tag = text2;
					goto IL_015a;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_03e5;
				case 9:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_050e;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_03e5;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_03e5;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.newTeamIndexList = list;
					value.nodeIndex = num2;
					return;
				case 27:
					value = new SwitchCharacterSlotNode();
					num = (MemoryPackSerializer.release ? 41 : 9);
					break;
				case 53:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_017e;
				case 29:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_08a7;
				case 56:
					value._tag = text2;
					goto IL_0670;
				case 38:
					if (value != null)
					{
						goto IL_04ae;
					}
					goto IL_09fb;
				case 44:
					num = ((value == null) ? 14 : 11);
					break;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchCharacterSlotNode)), ((b2)), ((b)));
					return;
				case 31:
					value._grouptag = grouptag;
					goto IL_0541;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_03e5;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_09fb;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_03e5;
				case 3:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0117;
				case 36:
					value.newTeamIndexList = list;
					goto IL_0117;
				case 59:
					value._inputPortValues = inputPortValues;
					goto IL_0606;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_03e5;
				case 32:
					value._UID = uID;
					goto IL_02df;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_03e5;
				case 26:
					{
						value._name = text;
						goto IL_09b8;
					}
					IL_02df:
					num = 0;
					break;
					IL_0117:
					num = 61;
					break;
					IL_0670:
					num = 53;
					break;
					IL_09fb:
					num = 27;
					break;
					IL_04ae:
					num = 47;
					break;
					IL_050e:
					num = 60;
					break;
					IL_039d:
					num = 29;
					break;
					IL_0166:
					num = 54;
					break;
					IL_09b8:
					num = 45;
					break;
					IL_017e:
					num = 25;
					break;
					IL_0606:
					num = 3;
					break;
					IL_08a7:
					num = 1;
					break;
					IL_072a:
					num = 39;
					break;
					IL_0541:
					num = 58;
					break;
					IL_076c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 24);
						break;
					}
					goto IL_03e5;
					IL_015a:
					num = 15;
					break;
					IL_0172:
					num = 55;
					break;
					IL_03e5:
					num = 38;
					break;
				}
			}
		}
	}
}
