namespace VGame.UniScript.Impl
{
	[Name("添加临时输入跳转", 0)]
	[GraphType(EGraphType.Graph)]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner添加一批临时输入按键(vKey)，用于触发相应的输入跳转。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_AddTemporaryInput : ATargetScriptBase, IMemoryPackable<TS_AddTemporaryInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_AddTemporaryInputFormatter : MemoryPackFormatter<TS_AddTemporaryInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddTemporaryInput value)
			{
				TS_AddTemporaryInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_AddTemporaryInput value)
			{
				TS_AddTemporaryInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vKeyTemplates")]
		[MemoryPackOrder(0)]
		public List<int> vKeyTemplates = new List<int>();

		public FlowOutput output;

		static TS_AddTemporaryInput()
		{
			TS_AddTemporaryInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2212_default;
			__obf_state_2212_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2212_7;
				}
				goto IL_0039;
			__obf_state_2212_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddTemporaryInput[]>())
				{
					goto __obf_state_2212_2;
				}
				goto IL_0090;
			__obf_state_2212_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2212_1;
				}
				return;
			__obf_state_2212_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2212_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddTemporaryInput[]>)(new ArrayFormatter<TS_AddTemporaryInput>()));
				goto IL_0090;
			__obf_state_2212_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddTemporaryInput>)(new TS_AddTemporaryInputFormatter()));
				goto IL_00e7;
			__obf_state_2212_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0039;
			__obf_state_2212_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_AddTemporaryInput>())
					{
						goto __obf_state_2212_3;
					}
					goto IL_00e7;
				}
			IL_0090:
				goto __obf_state_2212_6;
			IL_00e7:
				goto __obf_state_2212_4;
			IL_0039:
				goto __obf_state_2212_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddTemporaryInput? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.vKeyTemplates);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_AddTemporaryInput? value)
		{
			int num = 30;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			List<int> list = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_0960;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0960;
				case 42:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_01dc;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_AddTemporaryInput)), ((b2)), ((b)));
					return;
				case 44:
					value._name = text;
					goto IL_0954;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0960;
				case 0:
					value = new TS_AddTemporaryInput();
					num = ((!MemoryPackSerializer.release) ? 37 : 4);
					break;
				case 16:
					value._tag = text2;
					goto IL_024b;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0960;
				case 61:
					value = null;
					return;
				case 6:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_024b;
				case 5:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0954;
				case 11:
					value.nodeIndex = num3;
					return;
				case 50:
					value._UID = uID;
					goto IL_0384;
				case 14:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.vKeyTemplates;
					num3 = value.nodeIndex;
					goto IL_05c2;
				case 48:
					value._grouptag = grouptag;
					goto IL_0463;
				case 20:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_075f;
				case 28:
					value._UID = uID;
					goto IL_0799;
				case 45:
					value._tag = text2;
					goto IL_0613;
				case 10:
					value.vKeyTemplates = list;
					goto IL_04be;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0960;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_03ca;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0960;
				case 60:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num3 = 0;
					goto IL_05c2;
				case 25:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					goto IL_04be;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0960;
				case 37:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0384;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_06e7;
				case 27:
					num = ((b > b2) ? 35 : 7);
					break;
				case 58:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_0960;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 21);
					break;
				case 54:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08da;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 33;
						break;
					}
					goto IL_0960;
				case 23:
					value._grouptag = grouptag;
					goto IL_075f;
				case 22:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_03ee;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0960;
				case 57:
					value._name = text;
					goto IL_01dc;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0960;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_0960;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_03e2;
				case 40:
					value._ID = iD;
					goto IL_0a37;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_0960;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0960;
				case 15:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0613;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0960;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.vKeyTemplates;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0218;
				case 19:
					value.nodeIndex = num3;
					return;
				case 7:
					num = ((value == null) ? 60 : 14);
					break;
				case 18:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0463;
				case 21:
					num = ((value == null) ? 24 : 52);
					break;
				case 29:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.vKeyTemplates = list;
					value.nodeIndex = num3;
					return;
				case 43:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 8:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06e7;
				case 56:
					value.vKeyTemplates = list;
					goto IL_03ee;
				case 55:
					if (8 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 32:
					value._ID = iD;
					goto IL_08da;
				case 53:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_03ca;
				case 34:
					if (value != null)
					{
						goto IL_0218;
					}
					goto IL_03e2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 61;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 2;
					break;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0799;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0960;
				case 59:
					{
						if (5 <= b)
						{
							num = 40;
							break;
						}
						goto IL_0a37;
					}
					IL_0960:
					num = 34;
					break;
					IL_03ca:
					num = 25;
					break;
					IL_04be:
					num = 55;
					break;
					IL_0613:
					num = 54;
					break;
					IL_0799:
					num = 5;
					break;
					IL_075f:
					num = 6;
					break;
					IL_0463:
					num = 15;
					break;
					IL_0218:
					num = 29;
					break;
					IL_05c2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 39);
						break;
					}
					goto IL_0960;
					IL_0954:
					num = 18;
					break;
					IL_0a37:
					num = 8;
					break;
					IL_03e2:
					num = 0;
					break;
					IL_0384:
					num = 42;
					break;
					IL_03ee:
					num = 43;
					break;
					IL_08da:
					num = 53;
					break;
					IL_01dc:
					num = 20;
					break;
					IL_06e7:
					num = 22;
					break;
					IL_024b:
					num = 59;
					break;
				}
			}
		}
	}
}
