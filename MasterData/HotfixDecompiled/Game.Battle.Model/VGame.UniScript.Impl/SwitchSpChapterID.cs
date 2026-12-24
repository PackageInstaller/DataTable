namespace VGame.UniScript.Impl
{
	[Name("Switch Sp Chapter ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Sp Chapter ID", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchSpChapterID : FlowControlNode, IMemoryPackable<SwitchSpChapterID>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchSpChapterIDFormatter : MemoryPackFormatter<SwitchSpChapterID>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchSpChapterID value)
			{
				SwitchSpChapterID.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchSpChapterID value)
			{
				SwitchSpChapterID.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<int> comparisonOutputs = new List<int>();

		static SwitchSpChapterID()
		{
			SwitchSpChapterID.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2204_default;
			__obf_state_2204_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchSpChapterID>)(new SwitchSpChapterIDFormatter()));
				goto IL_00b9;
			__obf_state_2204_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2204_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_003f;
			__obf_state_2204_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchSpChapterID[]>)(new ArrayFormatter<SwitchSpChapterID>()));
				goto IL_0047;
			__obf_state_2204_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchSpChapterID>())
				{
					goto __obf_state_2204_5;
				}
				goto IL_00b9;
			__obf_state_2204_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchSpChapterID[]>())
				{
					goto __obf_state_2204_1;
				}
				goto IL_0047;
			__obf_state_2204_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2204_3;
				}
				return;
			__obf_state_2204_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2204_2;
					}
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_2204_4;
			IL_00b9:
				goto __obf_state_2204_0;
			IL_0047:
				goto __obf_state_2204_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchSpChapterID? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.comparisonOutputs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchSpChapterID? value)
		{
			int num = 25;
			byte b = default;
			int iD = default;
			List<int> list = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 20:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_04f3;
				case 5:
					value._ID = iD;
					goto IL_0912;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_065b;
				case 43:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01a6;
				case 19:
					value._tag = text2;
					goto IL_0667;
				case 40:
					num = ((value != null) ? 13 : 30);
					break;
				case 24:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_08fa;
				case 21:
					value._UID = uID;
					goto IL_0332;
				case 7:
					value.comparisonOutputs = list;
					goto IL_0158;
				case 57:
					if (value == null)
					{
						goto IL_07f5;
					}
					goto IL_0928;
				case 3:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0928;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_065b;
				case 2:
					value._ID = iD;
					goto IL_052c;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_065b;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_0879;
				case 30:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_0879;
				case 44:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02f6;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_065b;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_065b;
				case 32:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_065b;
				case 41:
					num = ((value == null) ? 28 : 22);
					break;
				case 37:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 41);
					break;
				case 56:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0667;
				case 60:
					if (6 <= b)
					{
						num = 61;
						break;
					}
					goto IL_05f0;
				case 49:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_04ab;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_065b;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_065b;
				case 46:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0912;
				case 10:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_065b;
				case 61:
					value._inputPortValues = inputPortValues;
					goto IL_05f0;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0332;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_04f3;
				case 6:
					num = ((b <= b2) ? 40 : 53);
					break;
				case 29:
					value._tag = text2;
					goto IL_01a6;
				case 55:
					value._grouptag = grouptag;
					goto IL_0a31;
				case 18:
					value._UID = uID;
					goto IL_04ab;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_065b;
				case 14:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0a31;
				case 47:
					value = new SwitchSpChapterID();
					num = (MemoryPackSerializer.release ? 49 : 9);
					break;
				case 35:
					value._name = text;
					goto IL_0625;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_065b;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_065b;
				case 45:
					value.nodeIndex = num2;
					return;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchSpChapterID)), ((b2)), ((b)));
					return;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_065b;
				case 39:
					value = null;
					return;
				case 12:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_052c;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_065b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 39;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 37;
					break;
				case 11:
					value.comparisonOutputs = list;
					goto IL_04e7;
				case 4:
					value.nodeIndex = num2;
					return;
				case 34:
					value._grouptag = grouptag;
					goto IL_08fa;
				case 42:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0625;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07f5;
				case 23:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04e7;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_065b;
				case 17:
					value._name = text;
					goto IL_02f6;
				case 58:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0158;
				case 0:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 52;
							break;
						}
						goto IL_065b;
					}
					IL_0912:
					num = 60;
					break;
					IL_04e7:
					num = 32;
					break;
					IL_0667:
					num = 46;
					break;
					IL_02f6:
					num = 24;
					break;
					IL_0879:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 15);
						break;
					}
					goto IL_065b;
					IL_01a6:
					num = 12;
					break;
					IL_0625:
					num = 14;
					break;
					IL_052c:
					num = 20;
					break;
					IL_0a31:
					num = 43;
					break;
					IL_04f3:
					num = 23;
					break;
					IL_0928:
					num = 3;
					break;
					IL_07f5:
					num = 47;
					break;
					IL_0158:
					num = 10;
					break;
					IL_04ab:
					num = 44;
					break;
					IL_0332:
					num = 42;
					break;
					IL_05f0:
					num = 58;
					break;
					IL_065b:
					num = 57;
					break;
					IL_08fa:
					num = 56;
					break;
				}
			}
		}
	}
}
