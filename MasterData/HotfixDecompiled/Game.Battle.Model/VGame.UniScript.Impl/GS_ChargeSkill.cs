namespace VGame.UniScript.Impl
{
	[Name("技能充能", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给当前被动技能增加充能值；勾选IsOverride时直接把充能值设为Value。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ChargeSkill : AGlobalScriptBase, IMemoryPackable<GS_ChargeSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ChargeSkillFormatter : MemoryPackFormatter<GS_ChargeSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ChargeSkill value)
			{
				GS_ChargeSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ChargeSkill value)
			{
				GS_ChargeSkill.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> Value;

		[NonSerialized]
		public ValueInput<bool> IsOverride;

		[NonSerialized]
		public FlowOutput output;

		static GS_ChargeSkill()
		{
			GS_ChargeSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2079_default;
			__obf_state_2079_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ChargeSkill[]>)(new ArrayFormatter<GS_ChargeSkill>()));
				goto IL_009b;
			__obf_state_2079_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ChargeSkill[]>())
				{
					goto __obf_state_2079_1;
				}
				goto IL_009b;
			__obf_state_2079_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ChargeSkill>())
				{
					goto __obf_state_2079_3;
				}
				goto IL_00a6;
			__obf_state_2079_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2079_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2079_2;
				}
				return;
			__obf_state_2079_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ChargeSkill>)(new GS_ChargeSkillFormatter()));
					goto IL_00a6;
				}
			IL_009b:
				goto __obf_state_2079_4;
			IL_00a6:
				goto __obf_state_2079_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ChargeSkill? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ChargeSkill? value)
		{
			int num = 19;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_03c6;
				case 15:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07f9;
				case 55:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_057d;
				case 37:
					value._name = text;
					goto IL_07f9;
				case 42:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_059f;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_03c6;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_03c6;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_03c6;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_03c6;
				case 16:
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
					goto IL_0711;
				case 32:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_091f;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_03c6;
				case 52:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_015e;
				case 47:
					value = new GS_ChargeSkill();
					num = ((!MemoryPackSerializer.release) ? 18 : 52);
					break;
				case 22:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02d6;
				case 48:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 31:
					num = ((value != null) ? 1 : 43);
					break;
				case 46:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06f0;
				case 50:
					value = null;
					return;
				case 18:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_05dd;
				case 51:
					value._ID = iD;
					goto IL_057d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 50;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 20;
					break;
				case 4:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_071d;
				case 34:
					num = ((value != null) ? 16 : 41);
					break;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_03c6;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ChargeSkill)), ((b2)), ((b)));
					return;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 2:
					num = ((b > b2) ? 35 : 31);
					break;
				case 12:
					value._grouptag = grouptag;
					goto IL_0419;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03c6;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_03c6;
				case 40:
					value.nodeIndex = num2;
					return;
				case 44:
					value.nodeIndex = num2;
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_03c6;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 34 : 2);
					break;
				case 13:
					value._UID = uID;
					goto IL_05dd;
				case 10:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04cf;
				case 14:
					value._tag = text2;
					goto IL_059f;
				case 33:
					value._grouptag = grouptag;
					goto IL_071d;
				case 0:
					value._ID = iD;
					goto IL_04cf;
				case 7:
					value._name = text;
					goto IL_06f0;
				case 49:
					value._tag = text2;
					goto IL_091f;
				case 23:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0419;
				case 30:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 17:
					if (value == null)
					{
						goto IL_0315;
					}
					goto IL_0711;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04db;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_03c6;
				case 3:
					value._UID = uID;
					goto IL_015e;
				case 11:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01f2;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03c6;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_02d6;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_03c6;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_01f2;
				case 43:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_04db;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0315;
				case 38:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 27;
							break;
						}
						goto IL_03c6;
					}
					IL_057d:
					num = 22;
					break;
					IL_06f0:
					num = 4;
					break;
					IL_01f2:
					num = 48;
					break;
					IL_04db:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 26 : 9);
						break;
					}
					goto IL_03c6;
					IL_0315:
					num = 47;
					break;
					IL_03c6:
					num = 17;
					break;
					IL_02d6:
					num = 30;
					break;
					IL_04cf:
					num = 11;
					break;
					IL_07f9:
					num = 23;
					break;
					IL_0419:
					num = 32;
					break;
					IL_059f:
					num = 55;
					break;
					IL_015e:
					num = 46;
					break;
					IL_071d:
					num = 42;
					break;
					IL_091f:
					num = 10;
					break;
					IL_0711:
					num = 53;
					break;
					IL_05dd:
					num = 15;
					break;
				}
			}
		}
	}
}
