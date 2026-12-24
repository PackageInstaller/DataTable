namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_AddSkill : ATargetScriptBase, IMemoryPackable<TS_AddSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_AddSkillFormatter : MemoryPackFormatter<TS_AddSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddSkill value)
			{
				TS_AddSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_AddSkill value)
			{
				TS_AddSkill.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> pskillID;

		public ValueInput<int> level;

		public FlowOutput output;

		static TS_AddSkill()
		{
			TS_AddSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2379_default;
			__obf_state_2379_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddSkill[]>)(new ArrayFormatter<TS_AddSkill>()));
				goto IL_003f;
			__obf_state_2379_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2379_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddSkill>)(new TS_AddSkillFormatter()));
				goto IL_00b1;
			__obf_state_2379_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2379_3;
				}
				return;
			__obf_state_2379_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddSkill[]>())
				{
					goto __obf_state_2379_4;
				}
				goto IL_003f;
			__obf_state_2379_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_AddSkill>())
					{
						goto __obf_state_2379_2;
					}
					goto IL_00b1;
				}
			IL_003f:
				goto __obf_state_2379_5;
			IL_00b1:
				goto __obf_state_2379_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddSkill? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_AddSkill? value)
		{
			int num = 48;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_0408;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0184;
				case 35:
					value._ID = iD;
					goto IL_0297;
				case 47:
					num = ((value == null) ? 12 : 40);
					break;
				case 8:
					value._name = text;
					goto IL_0863;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0408;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0386;
				case 9:
					num = ((b <= b2) ? 19 : 45);
					break;
				case 51:
					value._grouptag = grouptag;
					goto IL_08f1;
				case 19:
					num = ((value == null) ? 29 : 15);
					break;
				case 5:
					value._UID = uID;
					goto IL_0386;
				case 43:
					value.nodeIndex = num2;
					return;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_0408;
				case 39:
					value._ID = iD;
					goto IL_0763;
				case 28:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_025d;
				case 18:
					value = new TS_AddSkill();
					num = ((!MemoryPackSerializer.release) ? 27 : 55);
					break;
				case 44:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0408;
				case 52:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02b0;
				case 21:
					value._tag = text2;
					goto IL_04a7;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0408;
				case 42:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 4:
					value._grouptag = grouptag;
					goto IL_0757;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_0408;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0364;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0408;
				case 40:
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
					goto IL_063a;
				case 22:
					value = null;
					return;
				case 46:
					value.nodeIndex = num2;
					return;
				case 38:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_08f1;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_AddSkill)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 2;
					}
					else
					{
						num = 22;
					}
					break;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_02b0;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 47 : 9);
					break;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0408;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0184;
				case 32:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0763;
				case 13:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0863;
				case 24:
					if (value == null)
					{
						goto IL_0364;
					}
					goto IL_063a;
				case 0:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_00f3;
				case 26:
					value._name = text;
					goto IL_074b;
				case 10:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 36:
					value._UID = uID;
					goto IL_091f;
				case 16:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_074b;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_0408;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0408;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0408;
				case 37:
					value._tag = text2;
					goto IL_025d;
				case 53:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0757;
				case 55:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_091f;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_00f3;
				case 6:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0297;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0408;
				case 31:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_04a7;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0408;
				case 1:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
							num = 7;
							break;
						}
						goto IL_0408;
					}
					IL_02b0:
					num = 44;
					break;
					IL_0184:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 14);
						break;
					}
					goto IL_0408;
					IL_0863:
					num = 38;
					break;
					IL_025d:
					num = 32;
					break;
					IL_091f:
					num = 13;
					break;
					IL_074b:
					num = 53;
					break;
					IL_00f3:
					num = 42;
					break;
					IL_0763:
					num = 52;
					break;
					IL_0408:
					num = 24;
					break;
					IL_08f1:
					num = 31;
					break;
					IL_063a:
					num = 10;
					break;
					IL_0364:
					num = 18;
					break;
					IL_0297:
					num = 0;
					break;
					IL_0757:
					num = 28;
					break;
					IL_04a7:
					num = 6;
					break;
					IL_0386:
					num = 16;
					break;
				}
			}
		}
	}
}
