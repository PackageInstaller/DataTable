namespace VGame.UniScript.Impl
{
	[Name("添加Numeric", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给目标Unit的指定数值(numeric)加上amount。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddNumeric : AGlobalScriptBase, IMemoryPackable<GS_AddNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddNumericFormatter : MemoryPackFormatter<GS_AddNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddNumeric value)
			{
				GS_AddNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddNumeric value)
			{
				GS_AddNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.ENumericId> numeric;

		public ValueInput<FP> amount;

		public ValueInput<Unit> target;

		[NonSerialized]
		public FlowOutput output;

		static GS_AddNumeric()
		{
			GS_AddNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2071_default;
			__obf_state_2071_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddNumeric>())
				{
					goto __obf_state_2071_0;
				}
				goto IL_0066;
			__obf_state_2071_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddNumeric[]>)(new ArrayFormatter<GS_AddNumeric>()));
				goto IL_008a;
			__obf_state_2071_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2071_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddNumeric>)(new GS_AddNumericFormatter()));
				goto IL_0066;
			__obf_state_2071_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddNumeric[]>())
				{
					goto __obf_state_2071_5;
				}
				goto IL_008a;
			__obf_state_2071_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2071_1;
					}
					return;
				}
			IL_0066:
				goto __obf_state_2071_2;
			IL_008a:
				goto __obf_state_2071_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddNumeric? value)
		{
			int num = 15;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					value._name = text2;
					goto IL_05fe;
				case 16:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_05fe;
				case 48:
					value._tag = text;
					goto IL_05b7;
				case 2:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0870;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_01a7;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_01a7;
				case 17:
					value.nodeIndex = num2;
					return;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0472;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_01a7;
				case 5:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0548;
				case 30:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0939;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01a7;
				case 40:
					if (value == null)
					{
						goto IL_035d;
					}
					goto IL_065a;
				case 1:
					value._UID = uID;
					goto IL_05e6;
				case 4:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_04c3;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_01a7;
				case 45:
					value._UID = uID;
					goto IL_0623;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_01a7;
				case 42:
					b2 = (byte)num3;
					num = ((b != b2) ? 11 : 29);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 50;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 42;
					break;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_035d;
				case 35:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0472;
				case 41:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 8:
					value = new GS_AddNumeric();
					num = (MemoryPackSerializer.release ? 7 : 13);
					break;
				case 37:
					value._ID = iD;
					goto IL_0548;
				case 20:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_05b7;
				case 11:
					num = ((b > b2) ? 24 : 9);
					break;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_01a7;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_01a7;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0858;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_01a7;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_01a7;
				case 29:
					num = ((value == null) ? 12 : 33);
					break;
				case 27:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 49:
					value._grouptag = grouptag;
					goto IL_0939;
				case 44:
					value._name = text2;
					goto IL_0870;
				case 9:
					num = ((value != null) ? 25 : 35);
					break;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_04dc;
				case 33:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_065a;
				case 10:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0136;
				case 21:
					value._ID = iD;
					goto IL_0888;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddNumeric)), ((b2)), ((b)));
					return;
				case 7:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_05e6;
				case 28:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04dc;
				case 38:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0888;
				case 52:
					value.nodeIndex = num2;
					return;
				case 34:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_01a7;
				case 13:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0623;
				case 50:
					value = null;
					return;
				case 51:
					value._grouptag = grouptag;
					goto IL_0136;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_01a7;
				case 31:
					value._tag = text;
					goto IL_04c3;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_01a7;
				case 53:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0858;
				case 23:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_01a7;
					}
					IL_0623:
					num = 2;
					break;
					IL_05fe:
					num = 30;
					break;
					IL_0888:
					num = 53;
					break;
					IL_04c3:
					num = 38;
					break;
					IL_0136:
					num = 20;
					break;
					IL_04dc:
					num = 27;
					break;
					IL_05e6:
					num = 16;
					break;
					IL_065a:
					num = 41;
					break;
					IL_035d:
					num = 8;
					break;
					IL_0858:
					num = 34;
					break;
					IL_01a7:
					num = 40;
					break;
					IL_0939:
					num = 4;
					break;
					IL_0548:
					num = 28;
					break;
					IL_0472:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 54 : 26);
						break;
					}
					goto IL_01a7;
					IL_05b7:
					num = 5;
					break;
					IL_0870:
					num = 10;
					break;
				}
			}
		}
	}
}
