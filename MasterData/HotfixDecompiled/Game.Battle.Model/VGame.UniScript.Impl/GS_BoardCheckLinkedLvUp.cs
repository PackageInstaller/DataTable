namespace VGame.UniScript.Impl
{
	[Name("周围存在升级棋子", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/棋盘")]
	[Game.Base.UniScript.CanvasCore.Design.Description("遍历Owner棋子周围连接的棋子，输出是否存在Block标签的棋子(LvUp)以及数量(UpCnt)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_BoardCheckLinkedLvUp : AGlobalScriptBase, IMemoryPackable<GS_BoardCheckLinkedLvUp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_BoardCheckLinkedLvUpFormatter : MemoryPackFormatter<GS_BoardCheckLinkedLvUp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardCheckLinkedLvUp value)
			{
				GS_BoardCheckLinkedLvUp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_BoardCheckLinkedLvUp value)
			{
				GS_BoardCheckLinkedLvUp.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput done;

		[NonSerialized]
		public ValueOutput<bool> lvUp;

		[NonSerialized]
		public ValueOutput<int> upCnt;

		static GS_BoardCheckLinkedLvUp()
		{
			GS_BoardCheckLinkedLvUp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2074_default;
			__obf_state_2074_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardCheckLinkedLvUp>())
				{
					goto __obf_state_2074_2;
				}
				goto IL_0084;
			__obf_state_2074_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardCheckLinkedLvUp[]>)(new ArrayFormatter<GS_BoardCheckLinkedLvUp>()));
				goto IL_00a0;
			__obf_state_2074_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2074_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2074_5;
				}
				return;
			__obf_state_2074_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardCheckLinkedLvUp>)(new GS_BoardCheckLinkedLvUpFormatter()));
				goto IL_0084;
			__obf_state_2074_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardCheckLinkedLvUp[]>())
					{
						goto __obf_state_2074_1;
					}
					goto IL_00a0;
				}
			IL_0084:
				goto __obf_state_2074_0;
			IL_00a0:
				goto __obf_state_2074_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardCheckLinkedLvUp? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_BoardCheckLinkedLvUp? value)
		{
			int num = 2;
			byte b = default;
			int num3 = default;
			byte b2 = default;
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
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 10;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 36;
					break;
				case 18:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_04e4;
				case 51:
					value._grouptag = grouptag;
					goto IL_05cf;
				case 17:
					value._UID = uID;
					goto IL_0107;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_BoardCheckLinkedLvUp)), ((b2)), ((b)));
					return;
				case 15:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 4:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_012b;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_060a;
				case 24:
					value._grouptag = grouptag;
					goto IL_0341;
				case 37:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0173;
				case 8:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0107;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05c3;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_060a;
				case 28:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_091a;
				case 34:
					value._ID = iD;
					goto IL_0294;
				case 48:
					value.nodeIndex = num2;
					return;
				case 38:
					num = ((value == null) ? 23 : 46);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_060a;
				case 39:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 5:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0237;
				case 20:
					num = ((b <= b2) ? 38 : 29);
					break;
				case 50:
					value._UID = uID;
					goto IL_091a;
				case 44:
					value._name = text;
					goto IL_04e4;
				case 22:
					value._name = text;
					goto IL_0237;
				case 7:
					value._tag = text2;
					goto IL_012b;
				case 41:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_041b;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_060a;
				case 35:
					if (value != null)
					{
						goto IL_0587;
					}
					goto IL_05c3;
				case 12:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0805;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_060a;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_060a;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0829;
				case 47:
					value._ID = iD;
					goto IL_0173;
				case 42:
					value = new GS_BoardCheckLinkedLvUp();
					num = ((!MemoryPackSerializer.release) ? 28 : 8);
					break;
				case 31:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0294;
				case 10:
					value = null;
					return;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_041b;
				case 40:
					value.nodeIndex = num2;
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_060a;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_060a;
				case 16:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 46:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0829;
				case 52:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_07dc;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_060a;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_060a;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 19;
						break;
					}
					goto IL_060a;
				case 25:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_05cf;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_060a;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_07dc;
				case 30:
					num = ((value == null) ? 3 : 21);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_060a;
				case 36:
					b2 = (byte)num3;
					num = ((b != b2) ? 20 : 30);
					break;
				case 45:
					value._tag = text2;
					goto IL_0805;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_060a;
				case 21:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0587;
				case 14:
					{
						if (3 <= b)
						{
							num = 24;
							break;
						}
						goto IL_0341;
					}
					IL_0294:
					num = 52;
					break;
					IL_0107:
					num = 18;
					break;
					IL_091a:
					num = 5;
					break;
					IL_07dc:
					num = 16;
					break;
					IL_05c3:
					num = 42;
					break;
					IL_05cf:
					num = 12;
					break;
					IL_0829:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 43);
						break;
					}
					goto IL_060a;
					IL_0173:
					num = 41;
					break;
					IL_0341:
					num = 4;
					break;
					IL_0805:
					num = 31;
					break;
					IL_0587:
					num = 15;
					break;
					IL_060a:
					num = 35;
					break;
					IL_041b:
					num = 39;
					break;
					IL_04e4:
					num = 14;
					break;
					IL_012b:
					num = 37;
					break;
					IL_0237:
					num = 25;
					break;
				}
			}
		}
	}
}
