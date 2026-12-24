namespace VGame.UniScript.Impl
{
	[Name("使用Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("消耗Owner身上的Token(仅对VTuber生效)：从指定type类型里扣掉num个。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_UseToken : ATargetScriptBase, IMemoryPackable<TS_UseToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_UseTokenFormatter : MemoryPackFormatter<TS_UseToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_UseToken value)
			{
				TS_UseToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_UseToken value)
			{
				TS_UseToken.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.token.ETokenType> type;

		public ValueInput<int> num;

		[NonSerialized]
		public FlowOutput output;

		static TS_UseToken()
		{
			TS_UseToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2260_default;
			__obf_state_2260_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_UseToken>)(new TS_UseTokenFormatter()));
				goto IL_009e;
			__obf_state_2260_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_UseToken[]>())
				{
					goto __obf_state_2260_3;
				}
				goto IL_0085;
			__obf_state_2260_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2260_0;
				}
				return;
			__obf_state_2260_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2260_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_UseToken[]>)(new ArrayFormatter<TS_UseToken>()));
				goto IL_0085;
			__obf_state_2260_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_UseToken>())
					{
						goto __obf_state_2260_2;
					}
					goto IL_009e;
				}
			IL_0085:
				goto __obf_state_2260_4;
			IL_009e:
				goto __obf_state_2260_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_UseToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_UseToken? value)
		{
			int num = 41;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((b <= b2) ? 11 : 47);
					break;
				case 1:
					b2 = (byte)num2;
					num = ((b == b2) ? 32 : 9);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0168;
				case 23:
					value._UID = uID;
					goto IL_0333;
				case 11:
					num = ((value == null) ? 36 : 7);
					break;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_08c3;
				case 28:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08c3;
				case 40:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_00f3;
				case 7:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_084e;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_0168;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0937;
				case 37:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 25:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01d8;
				case 39:
					value = null;
					return;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0333;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0168;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0168;
				case 0:
					if (7 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 46:
					value = new TS_UseToken();
					num = ((!MemoryPackSerializer.release) ? 14 : 2);
					break;
				case 12:
					value._name = text2;
					goto IL_01e4;
				case 34:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 44:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_092b;
				case 4:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_07ca;
				case 43:
					value._UID = uID;
					goto IL_041f;
				case 36:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_084e;
				case 30:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_010b;
				case 45:
					value.nodeIndex = num3;
					return;
				case 51:
					value._ID = iD;
					goto IL_092b;
				case 42:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_039b;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_UseToken)), ((b2)), ((b)));
					return;
				case 21:
					value.nodeIndex = num3;
					return;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0168;
				case 5:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0842;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0413;
				case 35:
					value._tag = text;
					goto IL_010b;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_041f;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0168;
				case 20:
					value._grouptag = grouptag;
					goto IL_055c;
				case 55:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_01e4;
				case 29:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_055c;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0168;
				case 19:
					if (value != null)
					{
						goto IL_07ca;
					}
					goto IL_0937;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0168;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0168;
				case 33:
					value._ID = iD;
					goto IL_039b;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0168;
				case 18:
					value._grouptag = grouptag;
					goto IL_0842;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_0168;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_0168;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_0168;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0168;
				case 27:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0413;
				case 50:
					value._name = text2;
					goto IL_00f3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 39;
					}
					break;
				case 32:
					num = ((value != null) ? 4 : 52);
					break;
				case 13:
					{
						value._tag = text;
						goto IL_01d8;
					}
					IL_00f3:
					num = 29;
					break;
					IL_08c3:
					num = 37;
					break;
					IL_01d8:
					num = 44;
					break;
					IL_0937:
					num = 46;
					break;
					IL_055c:
					num = 25;
					break;
					IL_0168:
					num = 19;
					break;
					IL_0413:
					num = 0;
					break;
					IL_084e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 15);
						break;
					}
					goto IL_0168;
					IL_0842:
					num = 30;
					break;
					IL_039b:
					num = 27;
					break;
					IL_0333:
					num = 40;
					break;
					IL_010b:
					num = 42;
					break;
					IL_041f:
					num = 55;
					break;
					IL_07ca:
					num = 34;
					break;
					IL_092b:
					num = 28;
					break;
					IL_01e4:
					num = 5;
					break;
				}
			}
		}
	}
}
