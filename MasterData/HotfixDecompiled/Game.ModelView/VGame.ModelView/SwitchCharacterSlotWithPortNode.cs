namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("队伍索引切换(引脚版)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SwitchCharacterSlotWithPortNode : TriggerNode, IMemoryPackable<SwitchCharacterSlotWithPortNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SwitchCharacterSlotWithPortNodeFormatter : MemoryPackFormatter<SwitchCharacterSlotWithPortNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchCharacterSlotWithPortNode value)
			{
				SwitchCharacterSlotWithPortNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchCharacterSlotWithPortNode value)
			{
				SwitchCharacterSlotWithPortNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("teamCount")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("演员数量", 0)]
		public int teamCount = ExprUtility.Add((2018297415), (-2018297411));

		[NonSerialized]
		public List<ValueInput<int>> slotInputLs = new List<ValueInput<int>>();

		static SwitchCharacterSlotWithPortNode()
		{
			SwitchCharacterSlotWithPortNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1024_default;
			__obf_state_1024_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchCharacterSlotWithPortNode[]>())
				{
					goto __obf_state_1024_5;
				}
				goto IL_0069;
			__obf_state_1024_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchCharacterSlotWithPortNode[]>)(new ArrayFormatter<SwitchCharacterSlotWithPortNode>()));
				goto IL_0069;
			__obf_state_1024_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchCharacterSlotWithPortNode>)(new SwitchCharacterSlotWithPortNodeFormatter()));
				goto IL_0029;
			__obf_state_1024_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1024_2;
				}
				return;
			__obf_state_1024_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1024_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchCharacterSlotWithPortNode>())
					{
						goto __obf_state_1024_0;
					}
					goto IL_0029;
				}
			IL_0069:
				goto __obf_state_1024_4;
			IL_0029:
				goto __obf_state_1024_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchCharacterSlotWithPortNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.teamCount, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchCharacterSlotWithPortNode? value)
		{
			int num = 25;
			int iD = default;
			byte b = default;
			int num3 = default;
			string text = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_031d;
				case 11:
					value.nodeIndex = num3;
					return;
				case 34:
					value._tag = text;
					goto IL_04e9;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.teamCount;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_03f4;
				case 23:
					value._grouptag = grouptag;
					goto IL_0a1a;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_031d;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_031d;
				case 57:
					value._UID = uID;
					goto IL_0241;
				case 15:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04e9;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 54;
						break;
					}
					goto IL_031d;
				case 14:
					value._ID = iD;
					goto IL_08df;
				case 33:
					value._grouptag = grouptag;
					goto IL_0305;
				case 10:
					b2 = (byte)num4;
					num = ((b == b2) ? 55 : 3);
					break;
				case 8:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0305;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_031d;
				case 2:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03d0;
				case 58:
					value._inputPortValues = inputPortValues;
					goto IL_0285;
				case 46:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0a1a;
				case 32:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0594;
				case 55:
					num = ((value != null) ? 9 : 13);
					break;
				case 12:
					value._ID = iD;
					goto IL_06ad;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_031d;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_031d;
				case 3:
					num = ((b <= b2) ? 40 : 36);
					break;
				case 5:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0718;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_031d;
				case 42:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_02a9;
				case 49:
					value.teamCount = num2;
					goto IL_0718;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_031d;
				case 16:
					if (6 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0285;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_05f2;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_031d;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_045f;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_031d;
				case 44:
					value._name = text2;
					goto IL_03d0;
				case 4:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_02d7;
				case 31:
					value = null;
					return;
				case 59:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_031d;
				case 17:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_05f2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 8 : 8);
						num = 10;
					}
					else
					{
						num = 31;
					}
					break;
				case 28:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					goto IL_026f;
				case 52:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 20:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_031d;
				case 47:
					value = new SwitchCharacterSlotWithPortNode();
					num = (MemoryPackSerializer.release ? 4 : 37);
					break;
				case 37:
					if ((1) <= b)
					{
						num = 57;
						break;
					}
					goto IL_0241;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_031d;
				case 40:
					num = ((value == null) ? 48 : 30);
					break;
				case 36:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchCharacterSlotWithPortNode)), ((b2)), ((b)));
					return;
				case 30:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.teamCount;
					num3 = value.nodeIndex;
					goto IL_0a26;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_031d;
				case 21:
					value._UID = uID;
					goto IL_02d7;
				case 51:
					value.teamCount = num2;
					goto IL_026f;
				case 0:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_08df;
				case 39:
					value.nodeIndex = num3;
					return;
				case 48:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					num3 = 0;
					goto IL_0a26;
				case 56:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06ad;
				case 26:
					if (value != null)
					{
						goto IL_03f4;
					}
					goto IL_045f;
				case 60:
					value._name = text2;
					goto IL_02a9;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_031d;
				case 43:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.teamCount = num2;
					value.nodeIndex = num3;
					return;
				case 18:
					{
						value._tag = text;
						goto IL_0594;
					}
					IL_0241:
					num = 2;
					break;
					IL_0a26:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 41);
						break;
					}
					goto IL_031d;
					IL_06ad:
					num = 17;
					break;
					IL_031d:
					num = 26;
					break;
					IL_0594:
					num = 56;
					break;
					IL_0285:
					num = 28;
					break;
					IL_0a1a:
					num = 15;
					break;
					IL_026f:
					num = 20;
					break;
					IL_03d0:
					num = 46;
					break;
					IL_03f4:
					num = 43;
					break;
					IL_04e9:
					num = 0;
					break;
					IL_02d7:
					num = 42;
					break;
					IL_045f:
					num = 47;
					break;
					IL_05f2:
					num = 5;
					break;
					IL_0305:
					num = 32;
					break;
					IL_08df:
					num = 16;
					break;
					IL_02a9:
					num = 8;
					break;
					IL_0718:
					num = 52;
					break;
				}
			}
		}
	}
}
