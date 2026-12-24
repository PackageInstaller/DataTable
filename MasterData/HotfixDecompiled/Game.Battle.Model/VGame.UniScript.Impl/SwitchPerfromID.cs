namespace VGame.UniScript.Impl
{
	[Name("Switch Perfrom ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Perfrom ID", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class SwitchPerfromID : FlowControlNode, IMemoryPackable<SwitchPerfromID>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchPerfromIDFormatter : MemoryPackFormatter<SwitchPerfromID>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchPerfromID value)
			{
				SwitchPerfromID.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchPerfromID value)
			{
				SwitchPerfromID.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<int> comparisonOutputs = new List<int>();

		static SwitchPerfromID()
		{
			SwitchPerfromID.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2199_default;
			__obf_state_2199_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchPerfromID[]>)(new ArrayFormatter<SwitchPerfromID>()));
				goto IL_0103;
			__obf_state_2199_6:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchPerfromID[]>())
				{
					goto __obf_state_2199_7;
				}
				goto IL_0103;
			__obf_state_2199_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2199_2;
				}
				goto IL_00ea;
			__obf_state_2199_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2199_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00ea;
			__obf_state_2199_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchPerfromID>())
				{
					goto __obf_state_2199_4;
				}
				goto IL_004d;
			__obf_state_2199_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchPerfromID>)(new SwitchPerfromIDFormatter()));
				goto IL_004d;
			__obf_state_2199_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						goto __obf_state_2199_3;
					}
					return;
				}
			IL_0103:
				goto __obf_state_2199_5;
			IL_004d:
				goto __obf_state_2199_6;
			IL_00ea:
				goto __obf_state_2199_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchPerfromID? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchPerfromID? value)
		{
			int num = 43;
			int num3 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			List<int> list = default;
			string uID = default;
			string grouptag = default;
			string text2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					value.nodeIndex = num3;
					return;
				case 9:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_060e;
				case 36:
					b2 = (byte)num2;
					num = ((b != b2) ? 2 : 21);
					break;
				case 27:
					value._tag = text2;
					goto IL_0471;
				case 11:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_03c4;
				case 30:
					value._UID = uID;
					goto IL_024e;
				case 7:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_09f2;
				case 54:
					if (value == null)
					{
						goto IL_06b1;
					}
					goto IL_08f7;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_095c;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_095c;
				case 44:
					value._tag = text2;
					goto IL_060e;
				case 39:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_024e;
				case 37:
					value.comparisonOutputs = list;
					goto IL_09f2;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_095c;
				case 60:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_08f7;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_095c;
				case 28:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01e8;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_095c;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_095c;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_095c;
				case 38:
					value.comparisonOutputs = list;
					goto IL_0699;
				case 48:
					if (8 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_095c;
				case 32:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num3;
					return;
				case 17:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0792;
				case 33:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num3 = value.nodeIndex;
					goto IL_0974;
				case 0:
					value._ID = iD;
					goto IL_0792;
				case 41:
					value._ID = iD;
					goto IL_086f;
				case 13:
					value._name = text;
					goto IL_04c2;
				case 21:
					num = ((value != null) ? 60 : 49);
					break;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_095c;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_03c4;
				case 2:
					num = ((b <= b2) ? 6 : 58);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_095c;
				case 16:
					value = new SwitchPerfromID();
					num = ((!MemoryPackSerializer.release) ? 18 : 39);
					break;
				case 29:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_03ff;
				case 50:
					value = null;
					return;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num3 = 0;
					goto IL_0974;
				case 35:
					value._name = text;
					goto IL_03ff;
				case 6:
					num = ((value == null) ? 23 : 33);
					break;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchPerfromID)), ((b2)), ((b)));
					return;
				case 14:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0699;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_095c;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_06b1;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_095c;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_095c;
				case 52:
					value._grouptag = grouptag;
					goto IL_06a5;
				case 3:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0143;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_095c;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_095c;
				case 5:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_06a5;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_0a44;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_01e8;
				case 42:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_086f;
				case 46:
					if (8 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_095c;
				case 31:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_04c2;
				case 47:
					value.nodeIndex = num3;
					return;
				case 34:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0471;
				case 20:
					value._grouptag = grouptag;
					goto IL_0143;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 36;
					}
					else
					{
						num = 50;
					}
					break;
				case 57:
					{
						value._UID = uID;
						goto IL_0a44;
					}
					IL_024e:
					num = 31;
					break;
					IL_0699:
					num = 48;
					break;
					IL_0a44:
					num = 29;
					break;
					IL_03c4:
					num = 7;
					break;
					IL_01e8:
					num = 14;
					break;
					IL_0143:
					num = 34;
					break;
					IL_06a5:
					num = 9;
					break;
					IL_0471:
					num = 42;
					break;
					IL_03ff:
					num = 3;
					break;
					IL_095c:
					num = 54;
					break;
					IL_08f7:
					num = 32;
					break;
					IL_04c2:
					num = 5;
					break;
					IL_086f:
					num = 28;
					break;
					IL_0974:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 40);
						break;
					}
					goto IL_095c;
					IL_06b1:
					num = 16;
					break;
					IL_060e:
					num = 17;
					break;
					IL_09f2:
					num = 46;
					break;
					IL_0792:
					num = 11;
					break;
				}
			}
		}
	}
}
